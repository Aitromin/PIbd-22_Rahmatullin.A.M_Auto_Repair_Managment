using System.Globalization;
using Auto_Repair_Managment.Entity;
using Auto_Repair_Managment.Enums;
using Auto_Repair_Managment.Reports.Builders;
using Auto_Repair_Managment.Repositories;
using Microsoft.Extensions.Logging;

namespace Auto_Repair_Managment.Reports;

public sealed class ReferenceBooksWordReport
{
    private static readonly CultureInfo Culture = CultureInfo.GetCultureInfo("ru-RU");

    private readonly IMechanicRepository mechanicRepository;
    private readonly IWorkTypeRepository workTypeRepository;
    private readonly ISparePartRepository sparePartRepository;
    private readonly Func<WordBuilder> wordBuilderFactory;
    private readonly ILogger<ReferenceBooksWordReport> logger;

    public ReferenceBooksWordReport(
        IMechanicRepository mechanicRepository,
        IWorkTypeRepository workTypeRepository,
        ISparePartRepository sparePartRepository,
        Func<WordBuilder> wordBuilderFactory,
        ILogger<ReferenceBooksWordReport> logger)
    {
        ArgumentNullException.ThrowIfNull(mechanicRepository);
        ArgumentNullException.ThrowIfNull(workTypeRepository);
        ArgumentNullException.ThrowIfNull(sparePartRepository);
        ArgumentNullException.ThrowIfNull(wordBuilderFactory);
        ArgumentNullException.ThrowIfNull(logger);
        this.mechanicRepository = mechanicRepository;
        this.workTypeRepository = workTypeRepository;
        this.sparePartRepository = sparePartRepository;
        this.wordBuilderFactory = wordBuilderFactory;
        this.logger = logger;
    }

    public void Create(ReferenceBookSelection selection, string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        logger.LogInformation(
            "Формирование отчета по справочникам: выбрано {Selection}, файл {FilePath}",
            selection,
            filePath);
        try
        {
            if (selection == ReferenceBookSelection.None)
            {
                throw new ArgumentException("Не выбран ни один справочник.");
            }

            WordBuilder builder = wordBuilderFactory();
            builder.AddHeading("Справочники автосервиса");
            if (selection.HasFlag(ReferenceBookSelection.Mechanics))
            {
                AddMechanics(builder);
            }

            if (selection.HasFlag(ReferenceBookSelection.WorkTypes))
            {
                AddWorkTypes(builder);
            }

            if (selection.HasFlag(ReferenceBookSelection.SpareParts))
            {
                AddSpareParts(builder);
            }

            builder.Save(filePath);
            logger.LogInformation("Отчет по справочникам сохранен: {FilePath}", filePath);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Ошибка формирования отчета по справочникам: {FilePath}", filePath);
            throw;
        }
    }

    private static IReadOnlyList<IReadOnlyList<string>> CreateRows(string[] header, IEnumerable<string[]> body)
    {
        return body.Prepend(header).ToList();
    }

    private static string FormatMoney(decimal value)
    {
        return value.ToString("N2", Culture);
    }

    private void AddMechanics(WordBuilder builder)
    {
        IReadOnlyList<Mechanic> mechanics = mechanicRepository.GetAll();
        builder.AddHeading("Механики");
        if (mechanics.Count == 0)
        {
            builder.AddParagraph("Нет данных.");
            return;
        }

        IEnumerable<string[]> body = mechanics
            .OrderBy(mechanic => mechanic.FullName)
            .Select((mechanic, index) => new[]
            {
                (index + 1).ToString(Culture),
                mechanic.FullName,
                mechanic.Qualification.ToString(),
                mechanic.Specialization.ToString(),
                mechanic.ExperienceYears.ToString(Culture)
            });
        string[] header = { "№", "ФИО", "Квалификация", "Специализация", "Стаж, лет" };
        builder.AddTable(new[] { 600, 3000, 1800, 2400, 1200 }, CreateRows(header, body));
    }

    private void AddWorkTypes(WordBuilder builder)
    {
        IReadOnlyList<WorkType> workTypes = workTypeRepository.GetAll();
        builder.AddHeading("Виды работ");
        if (workTypes.Count == 0)
        {
            builder.AddParagraph("Нет данных.");
            return;
        }

        IEnumerable<string[]> body = workTypes
            .OrderBy(workType => workType.Name)
            .Select((workType, index) => new[]
            {
                (index + 1).ToString(Culture),
                workType.Name,
                workType.NormHours.ToString("N2", Culture),
                FormatMoney(workType.Price)
            });
        string[] header = { "№", "Наименование", "Нормо-часы", "Стоимость, руб." };
        builder.AddTable(new[] { 600, 4800, 1800, 1800 }, CreateRows(header, body));
    }

    private void AddSpareParts(WordBuilder builder)
    {
        IReadOnlyList<SparePart> spareParts = sparePartRepository.GetAll();
        builder.AddHeading("Запчасти");
        if (spareParts.Count == 0)
        {
            builder.AddParagraph("Нет данных.");
            return;
        }

        IEnumerable<string[]> body = spareParts
            .OrderBy(sparePart => sparePart.Article)
            .Select((sparePart, index) => new[]
            {
                (index + 1).ToString(Culture),
                sparePart.Article,
                sparePart.Name,
                FormatMoney(sparePart.Price),
                sparePart.QuantityInStock.ToString(Culture)
            });
        string[] header = { "№", "Артикул", "Наименование", "Цена, руб.", "Остаток" };
        builder.AddTable(new[] { 600, 1800, 3600, 1500, 1500 }, CreateRows(header, body));
    }
}
