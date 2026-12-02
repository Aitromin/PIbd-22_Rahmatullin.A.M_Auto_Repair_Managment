using System.Globalization;
using Auto_Repair_Managment.Entity;
using Auto_Repair_Managment.Reports.Builders;
using Auto_Repair_Managment.Repositories;
using Microsoft.Extensions.Logging;

namespace Auto_Repair_Managment.Reports;

public sealed class MechanicOperationsExcelReport
{
    private const string AppointmentOperation = "Запись на обслуживание";
    private const string RepairOrderOperation = "Заказ-наряд";
    private const string UnknownText = "—";

    private static readonly CultureInfo Culture = CultureInfo.GetCultureInfo("ru-RU");

    private readonly IMechanicRepository mechanicRepository;
    private readonly IClientRepository clientRepository;
    private readonly ICarRepository carRepository;
    private readonly IWorkTypeRepository workTypeRepository;
    private readonly IAppointmentRepository appointmentRepository;
    private readonly IRepairOrderRepository repairOrderRepository;
    private readonly Func<ExcelBuilder> excelBuilderFactory;
    private readonly ILogger<MechanicOperationsExcelReport> logger;

    public MechanicOperationsExcelReport(
        IMechanicRepository mechanicRepository,
        IClientRepository clientRepository,
        ICarRepository carRepository,
        IWorkTypeRepository workTypeRepository,
        IAppointmentRepository appointmentRepository,
        IRepairOrderRepository repairOrderRepository,
        Func<ExcelBuilder> excelBuilderFactory,
        ILogger<MechanicOperationsExcelReport> logger)
    {
        ArgumentNullException.ThrowIfNull(mechanicRepository);
        ArgumentNullException.ThrowIfNull(clientRepository);
        ArgumentNullException.ThrowIfNull(carRepository);
        ArgumentNullException.ThrowIfNull(workTypeRepository);
        ArgumentNullException.ThrowIfNull(appointmentRepository);
        ArgumentNullException.ThrowIfNull(repairOrderRepository);
        ArgumentNullException.ThrowIfNull(excelBuilderFactory);
        ArgumentNullException.ThrowIfNull(logger);
        this.mechanicRepository = mechanicRepository;
        this.clientRepository = clientRepository;
        this.carRepository = carRepository;
        this.workTypeRepository = workTypeRepository;
        this.appointmentRepository = appointmentRepository;
        this.repairOrderRepository = repairOrderRepository;
        this.excelBuilderFactory = excelBuilderFactory;
        this.logger = logger;
    }

    public void Create(int? mechanicId, DateTime dateFrom, DateTime dateTo, string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        logger.LogInformation(
            "Формирование отчета по операциям механика: механик {MechanicId}, период {DateFrom:d} - {DateTo:d}, файл {FilePath}",
            mechanicId,
            dateFrom,
            dateTo,
            filePath);
        try
        {
            if (dateFrom.Date > dateTo.Date)
            {
                throw new ArgumentException("Дата начала периода не может быть позже даты окончания.");
            }

            IReadOnlyList<MechanicOperationRow> rows = CollectRows(mechanicId, dateFrom.Date, dateTo.Date.AddDays(1));
            ExcelBuilder builder = excelBuilderFactory();
            AddHeader(builder, mechanicId, dateFrom, dateTo);
            if (rows.Count == 0)
            {
                builder.AddText("За выбранный период операций нет.");
            }
            else
            {
                AddTable(builder, rows);
            }

            builder.Save(filePath);
            logger.LogInformation("Отчет по операциям механика сохранен: {Count} операций, файл {FilePath}", rows.Count, filePath);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Ошибка формирования отчета по операциям механика: {FilePath}", filePath);
            throw;
        }
    }

    private static object?[] ToCells(MechanicOperationRow row)
    {
        return new object?[]
        {
            row.DateText,
            row.Operation,
            row.MechanicName,
            row.ClientName,
            row.CarName,
            row.WorkTypeName,
            row.NormHours,
            row.Cost
        };
    }

    private static object?[] CreateTotalCells(string title, string operation, IEnumerable<MechanicOperationRow> rows)
    {
        return new object?[]
        {
            title,
            operation,
            string.Empty,
            string.Empty,
            string.Empty,
            string.Empty,
            rows.Sum(row => row.NormHours ?? 0m),
            rows.Sum(row => row.Cost ?? 0m)
        };
    }

    private IReadOnlyList<MechanicOperationRow> CollectRows(int? mechanicId, DateTime periodStart, DateTime periodEnd)
    {
        Dictionary<int, string> mechanicNames = mechanicRepository.GetAll().ToDictionary(mechanic => mechanic.Id, mechanic => mechanic.FullName);
        Dictionary<int, string> clientNames = clientRepository.GetAll().ToDictionary(client => client.Id, client => client.FullName);
        Dictionary<int, string> carNames = carRepository.GetAll().ToDictionary(car => car.Id, car => $"{car.Brand} {car.Model}");
        Dictionary<int, WorkType> workTypes = workTypeRepository.GetAll().ToDictionary(workType => workType.Id);
        IReadOnlyList<Appointment> appointments = appointmentRepository.GetAll();

        IEnumerable<MechanicOperationRow> appointmentRows = appointments
            .Where(appointment => appointment.ScheduledAt >= periodStart && appointment.ScheduledAt < periodEnd)
            .Where(appointment => mechanicId == null || appointment.MechanicId == mechanicId)
            .Select(appointment => new MechanicOperationRow(
                appointment.ScheduledAt,
                appointment.ScheduledAt.ToString("dd.MM.yyyy HH:mm", Culture),
                AppointmentOperation,
                mechanicNames.GetValueOrDefault(appointment.MechanicId, UnknownText),
                clientNames.GetValueOrDefault(appointment.ClientId, UnknownText),
                carNames.GetValueOrDefault(appointment.CarId, UnknownText),
                string.Empty,
                null,
                null));

        IEnumerable<MechanicOperationRow> repairOrderRows = repairOrderRepository.GetAll()
            .Where(order => order.CompletedAt >= periodStart && order.CompletedAt < periodEnd)
            .Join(appointments, order => order.AppointmentId, appointment => appointment.Id, (order, appointment) => (order, appointment))
            .Where(pair => mechanicId == null || pair.appointment.MechanicId == mechanicId)
            .Select(pair => new MechanicOperationRow(
                pair.order.CompletedAt,
                pair.order.CompletedAt.ToString("dd.MM.yyyy", Culture),
                RepairOrderOperation,
                mechanicNames.GetValueOrDefault(pair.appointment.MechanicId, UnknownText),
                clientNames.GetValueOrDefault(pair.appointment.ClientId, UnknownText),
                carNames.GetValueOrDefault(pair.appointment.CarId, UnknownText),
                workTypes.GetValueOrDefault(pair.order.WorkTypeId)?.Name ?? UnknownText,
                workTypes.GetValueOrDefault(pair.order.WorkTypeId)?.NormHours,
                pair.order.TotalCost));

        return appointmentRows
            .Concat(repairOrderRows)
            .OrderBy(row => row.Date)
            .ThenBy(row => row.Operation)
            .ToList();
    }

    private void AddHeader(ExcelBuilder builder, int? mechanicId, DateTime dateFrom, DateTime dateTo)
    {
        string mechanicName = mechanicId == null
            ? "все механики"
            : mechanicRepository.GetById(mechanicId.Value)?.FullName ?? UnknownText;
        builder.AddHeading("Операции механиков");
        builder.AddText($"Механик: {mechanicName}");
        builder.AddText($"Период: {dateFrom:dd.MM.yyyy} - {dateTo:dd.MM.yyyy}");
        builder.AddEmptyRow();
    }

    private static void AddTable(ExcelBuilder builder, IReadOnlyList<MechanicOperationRow> rows)
    {
        string[] headers =
        {
            "Дата",
            "Операция",
            "Механик",
            "Клиент",
            "Автомобиль",
            "Вид работы",
            "Нормо-часы",
            "Стоимость, руб."
        };
        builder.AddTable(headers, rows.Select(ToCells).ToList());
        foreach (IGrouping<string, MechanicOperationRow> group in rows.GroupBy(row => row.Operation))
        {
            builder.AddTotalRow(CreateTotalCells(string.Empty, $"{group.Key}: {group.Count()}", group));
        }

        builder.AddTotalRow(CreateTotalCells("Итого", $"Операций: {rows.Count}", rows));
    }
}
