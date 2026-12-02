using DocumentFormat.OpenXml.Packaging;
using Sx = DocumentFormat.OpenXml.Spreadsheet;

namespace Auto_Repair_Managment.Reports.Builders;

public sealed class ExcelBuilder
{
    private const uint DefaultStyle = 0;
    private const uint HeadingStyle = 1;
    private const uint TableHeaderStyle = 2;
    private const uint TextStyle = 3;
    private const uint IntegerStyle = 4;
    private const uint DecimalStyle = 5;
    private const uint TotalTextStyle = 6;
    private const uint TotalIntegerStyle = 7;
    private const uint TotalDecimalStyle = 8;
    private const uint IntegerFormatId = 1;
    private const uint DecimalFormatId = 4;
    private const int MinColumnWidth = 8;
    private const int MaxColumnWidth = 60;
    private const string SheetName = "Отчет";

    private readonly Sx.SheetData sheetData = new();
    private readonly List<int> columnWidths = new();
    private uint nextRowIndex = 1;
    private int tableColumnCount;

    public void AddHeading(string text)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(text);
        AddRow(new object?[] { text }, HeadingStyle, HeadingStyle, HeadingStyle, false);
    }

    public void AddText(string text)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(text);
        AddRow(new object?[] { text }, DefaultStyle, DefaultStyle, DefaultStyle, false);
    }

    public void AddEmptyRow()
    {
        sheetData.Append(new Sx.Row { RowIndex = nextRowIndex });
        nextRowIndex++;
    }

    public void AddTable(IReadOnlyList<string> headers, IReadOnlyList<IReadOnlyList<object?>> rows)
    {
        ArgumentNullException.ThrowIfNull(headers);
        ArgumentNullException.ThrowIfNull(rows);
        if (headers.Count == 0)
        {
            throw new ArgumentException("Таблица должна содержать столбцы.");
        }

        if (rows.Any(row => row.Count != headers.Count))
        {
            throw new ArgumentException("Количество ячеек в строке не совпадает с количеством столбцов.");
        }

        tableColumnCount = headers.Count;
        AddRow(headers.Cast<object?>().ToList(), TableHeaderStyle, TableHeaderStyle, TableHeaderStyle, true);
        foreach (IReadOnlyList<object?> row in rows)
        {
            AddRow(row, TextStyle, IntegerStyle, DecimalStyle, true);
        }
    }

    public void AddTotalRow(IReadOnlyList<object?> values)
    {
        ArgumentNullException.ThrowIfNull(values);
        if (tableColumnCount == 0)
        {
            throw new InvalidOperationException("Строку итогов можно добавить только после таблицы.");
        }

        if (values.Count != tableColumnCount)
        {
            throw new ArgumentException("Количество ячеек в строке итогов не совпадает с количеством столбцов.");
        }

        AddRow(values, TotalTextStyle, TotalIntegerStyle, TotalDecimalStyle, true);
    }

    public void Save(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        using SpreadsheetDocument document = SpreadsheetDocument.Create(filePath, DocumentFormat.OpenXml.SpreadsheetDocumentType.Workbook);
        WorkbookPart workbookPart = document.AddWorkbookPart();
        workbookPart.Workbook = new Sx.Workbook();

        WorkbookStylesPart stylesPart = workbookPart.AddNewPart<WorkbookStylesPart>();
        stylesPart.Stylesheet = CreateStylesheet();
        stylesPart.Stylesheet.Save();

        WorksheetPart worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
        worksheetPart.Worksheet = CreateWorksheet();
        worksheetPart.Worksheet.Save();

        Sx.Sheets sheets = workbookPart.Workbook.AppendChild(new Sx.Sheets());
        sheets.Append(new Sx.Sheet
        {
            Id = workbookPart.GetIdOfPart(worksheetPart),
            SheetId = 1,
            Name = SheetName
        });
        workbookPart.Workbook.Save();
    }

    private static string GetColumnName(int index)
    {
        string name = string.Empty;
        for (int number = index + 1; number > 0; number = (number - 1) / 26)
        {
            name = (char)('A' + ((number - 1) % 26)) + name;
        }

        return name;
    }

    private static Sx.Font CreateFont(bool bold, double size)
    {
        Sx.Font font = new();
        if (bold)
        {
            font.Append(new Sx.Bold());
        }

        font.Append(new Sx.FontSize { Val = size });
        font.Append(new Sx.FontName { Val = "Calibri" });
        return font;
    }

    private static Sx.Border CreateThinBorder()
    {
        return new Sx.Border(
            new Sx.LeftBorder(new Sx.Color { Indexed = 64U }) { Style = Sx.BorderStyleValues.Thin },
            new Sx.RightBorder(new Sx.Color { Indexed = 64U }) { Style = Sx.BorderStyleValues.Thin },
            new Sx.TopBorder(new Sx.Color { Indexed = 64U }) { Style = Sx.BorderStyleValues.Thin },
            new Sx.BottomBorder(new Sx.Color { Indexed = 64U }) { Style = Sx.BorderStyleValues.Thin },
            new Sx.DiagonalBorder());
    }

    private static Sx.CellFormat CreateFormat(
        uint fontId,
        uint borderId,
        uint numberFormatId,
        Sx.HorizontalAlignmentValues? alignment)
    {
        Sx.CellFormat format = new()
        {
            FontId = fontId,
            FillId = 0U,
            BorderId = borderId,
            NumberFormatId = numberFormatId,
            ApplyFont = true,
            ApplyBorder = true,
            ApplyNumberFormat = numberFormatId != 0
        };
        if (alignment.HasValue)
        {
            format.ApplyAlignment = true;
            format.Alignment = new Sx.Alignment { Horizontal = alignment.Value };
        }

        return format;
    }

    private static Sx.Stylesheet CreateStylesheet()
    {
        return new Sx.Stylesheet(
            new Sx.Fonts(CreateFont(false, 11), CreateFont(true, 11), CreateFont(true, 16)),
            new Sx.Fills(
                new Sx.Fill(new Sx.PatternFill { PatternType = Sx.PatternValues.None }),
                new Sx.Fill(new Sx.PatternFill { PatternType = Sx.PatternValues.Gray125 })),
            new Sx.Borders(new Sx.Border(), CreateThinBorder()),
            new Sx.CellFormats(
                new Sx.CellFormat(),
                CreateFormat(2, 0, 0, null),
                CreateFormat(1, 1, 0, Sx.HorizontalAlignmentValues.Center),
                CreateFormat(0, 1, 0, null),
                CreateFormat(0, 1, IntegerFormatId, Sx.HorizontalAlignmentValues.Right),
                CreateFormat(0, 1, DecimalFormatId, Sx.HorizontalAlignmentValues.Right),
                CreateFormat(1, 1, 0, null),
                CreateFormat(1, 1, IntegerFormatId, Sx.HorizontalAlignmentValues.Right),
                CreateFormat(1, 1, DecimalFormatId, Sx.HorizontalAlignmentValues.Right)));
    }

    private Sx.Worksheet CreateWorksheet()
    {
        Sx.Worksheet worksheet = new();
        if (columnWidths.Count > 0)
        {
            worksheet.Append(new Sx.Columns(columnWidths.Select((width, index) => new Sx.Column
            {
                Min = (uint)(index + 1),
                Max = (uint)(index + 1),
                Width = Math.Clamp(width + 2, MinColumnWidth, MaxColumnWidth),
                CustomWidth = true
            })));
        }

        worksheet.Append((Sx.SheetData)sheetData.CloneNode(true));
        return worksheet;
    }

    private void AddRow(
        IReadOnlyList<object?> values,
        uint textStyle,
        uint integerStyle,
        uint decimalStyle,
        bool trackWidth)
    {
        Sx.Row row = new() { RowIndex = nextRowIndex };
        for (int index = 0; index < values.Count; index++)
        {
            object? value = values[index];
            string reference = $"{GetColumnName(index)}{nextRowIndex}";
            row.Append(CreateCell(reference, value, textStyle, integerStyle, decimalStyle));
            if (trackWidth)
            {
                TrackWidth(index, value?.ToString()?.Length ?? 0);
            }
        }

        sheetData.Append(row);
        nextRowIndex++;
    }

    private void TrackWidth(int index, int length)
    {
        while (columnWidths.Count <= index)
        {
            columnWidths.Add(0);
        }

        columnWidths[index] = Math.Max(columnWidths[index], length);
    }

    private static Sx.Cell CreateCell(string reference, object? value, uint textStyle, uint integerStyle, uint decimalStyle)
    {
        return value switch
        {
            int integer => new Sx.Cell
            {
                CellReference = reference,
                DataType = Sx.CellValues.Number,
                StyleIndex = integerStyle,
                CellValue = new Sx.CellValue(integer)
            },
            decimal number => new Sx.Cell
            {
                CellReference = reference,
                DataType = Sx.CellValues.Number,
                StyleIndex = decimalStyle,
                CellValue = new Sx.CellValue(number)
            },
            _ => new Sx.Cell
            {
                CellReference = reference,
                DataType = Sx.CellValues.InlineString,
                StyleIndex = textStyle,
                InlineString = new Sx.InlineString(new Sx.Text(value?.ToString() ?? string.Empty))
            }
        };
    }
}
