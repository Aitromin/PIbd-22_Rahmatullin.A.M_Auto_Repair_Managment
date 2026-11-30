using System.Globalization;
using Auto_Repair_Managment.Entity;
using Auto_Repair_Managment.Reports.Builders;
using Auto_Repair_Managment.Repositories;
using Microsoft.Extensions.Logging;

namespace Auto_Repair_Managment.Reports;

public sealed class WorkTypeRevenuePdfReport
{
    private const string UnknownText = "—";

    private static readonly CultureInfo Culture = CultureInfo.GetCultureInfo("ru-RU");

    private readonly IRepairOrderRepository repairOrderRepository;
    private readonly IWorkTypeRepository workTypeRepository;
    private readonly Func<PdfBuilder> pdfBuilderFactory;
    private readonly ILogger<WorkTypeRevenuePdfReport> logger;

    public WorkTypeRevenuePdfReport(
        IRepairOrderRepository repairOrderRepository,
        IWorkTypeRepository workTypeRepository,
        Func<PdfBuilder> pdfBuilderFactory,
        ILogger<WorkTypeRevenuePdfReport> logger)
    {
        ArgumentNullException.ThrowIfNull(repairOrderRepository);
        ArgumentNullException.ThrowIfNull(workTypeRepository);
        ArgumentNullException.ThrowIfNull(pdfBuilderFactory);
        ArgumentNullException.ThrowIfNull(logger);
        this.repairOrderRepository = repairOrderRepository;
        this.workTypeRepository = workTypeRepository;
        this.pdfBuilderFactory = pdfBuilderFactory;
        this.logger = logger;
    }

    public void Create(DateTime date, string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        logger.LogInformation("Формирование отчета по выручке: дата {Date:d}, файл {FilePath}", date, filePath);
        try
        {
            Dictionary<int, string> workTypeNames = workTypeRepository.GetAll()
                .ToDictionary(workType => workType.Id, workType => workType.Name);
            List<(string Name, decimal Revenue)> revenues = repairOrderRepository.GetAll()
                .Where(order => order.CompletedAt.Date == date.Date)
                .GroupBy(order => order.WorkTypeId)
                .Select(group => (Name: workTypeNames.GetValueOrDefault(group.Key, UnknownText), Revenue: group.Sum(order => order.TotalCost)))
                .Where(revenue => revenue.Revenue > 0)
                .OrderByDescending(revenue => revenue.Revenue)
                .ToList();

            PdfBuilder builder = pdfBuilderFactory();
            builder.AddHeading($"Выручка по видам работ за {date:dd.MM.yyyy}");
            if (revenues.Count == 0)
            {
                builder.AddText("За выбранную дату выручки нет.");
            }
            else
            {
                builder.AddText($"Общая выручка: {revenues.Sum(revenue => revenue.Revenue).ToString("N2", Culture)} руб.");
                builder.AddPieChart(revenues
                    .Select(revenue => new PieChartSlice(
                        $"{revenue.Name} ({revenue.Revenue.ToString("N2", Culture)} руб.)",
                        (double)revenue.Revenue))
                    .ToList());
            }

            builder.Save(filePath);
            logger.LogInformation("Отчет по выручке сохранен: {Count} видов работ, файл {FilePath}", revenues.Count, filePath);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Ошибка формирования отчета по выручке: {FilePath}", filePath);
            throw;
        }
    }
}
