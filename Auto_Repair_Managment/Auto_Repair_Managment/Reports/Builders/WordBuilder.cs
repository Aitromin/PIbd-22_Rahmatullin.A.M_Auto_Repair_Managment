using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using Wp = DocumentFormat.OpenXml.Wordprocessing;

namespace Auto_Repair_Managment.Reports.Builders;

public sealed class WordBuilder
{
    private const string HeadingFontSize = "32";
    private const string TextFontSize = "22";
    private const uint BorderSize = 4;

    private readonly Wp.Body body = new();

    public void AddHeading(string text)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(text);
        body.Append(CreateParagraph(text, true, HeadingFontSize));
    }

    public void AddParagraph(string text)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(text);
        body.Append(CreateParagraph(text, false, TextFontSize));
    }

    public void AddTable(IReadOnlyList<int> columnWidths, IReadOnlyList<IReadOnlyList<string>> rows)
    {
        ArgumentNullException.ThrowIfNull(columnWidths);
        ArgumentNullException.ThrowIfNull(rows);
        if (columnWidths.Count == 0 || rows.Count == 0)
        {
            throw new ArgumentException("Таблица должна содержать столбцы и строки.");
        }

        if (rows.Any(row => row.Count != columnWidths.Count))
        {
            throw new ArgumentException("Количество ячеек в строке не совпадает с количеством столбцов.");
        }

        Wp.Table table = new();
        table.Append(CreateTableProperties(columnWidths.Sum()));
        table.Append(new Wp.TableGrid(columnWidths.Select(width => new Wp.GridColumn { Width = width.ToString() })));
        table.Append(rows.Select((row, index) => CreateRow(row, columnWidths, index == 0)));
        body.Append(table);
        body.Append(new Wp.Paragraph());
    }

    public void Save(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        using WordprocessingDocument document = WordprocessingDocument.Create(filePath, WordprocessingDocumentType.Document);
        MainDocumentPart mainPart = document.AddMainDocumentPart();
        mainPart.Document = new Wp.Document((Wp.Body)body.CloneNode(true));
        mainPart.Document.Save();
    }

    private static Wp.Paragraph CreateParagraph(string text, bool bold, string fontSize)
    {
        Wp.RunProperties properties = new()
        {
            Bold = bold ? new Wp.Bold() : null,
            FontSize = new Wp.FontSize { Val = fontSize }
        };
        Wp.Run run = new(properties, new Wp.Text(text) { Space = SpaceProcessingModeValues.Preserve });
        return new Wp.Paragraph(run);
    }

    private static Wp.TableProperties CreateTableProperties(int totalWidth)
    {
        return new Wp.TableProperties(
            new Wp.TableWidth { Width = totalWidth.ToString(), Type = Wp.TableWidthUnitValues.Dxa },
            new Wp.TableBorders(
                new Wp.TopBorder { Val = Wp.BorderValues.Single, Size = BorderSize },
                new Wp.LeftBorder { Val = Wp.BorderValues.Single, Size = BorderSize },
                new Wp.BottomBorder { Val = Wp.BorderValues.Single, Size = BorderSize },
                new Wp.RightBorder { Val = Wp.BorderValues.Single, Size = BorderSize },
                new Wp.InsideHorizontalBorder { Val = Wp.BorderValues.Single, Size = BorderSize },
                new Wp.InsideVerticalBorder { Val = Wp.BorderValues.Single, Size = BorderSize }),
            new Wp.TableLayout { Type = Wp.TableLayoutValues.Fixed });
    }

    private static Wp.TableRow CreateRow(IReadOnlyList<string> values, IReadOnlyList<int> columnWidths, bool isHeader)
    {
        Wp.TableRow row = new();
        row.Append(values.Select((value, index) => CreateCell(value, columnWidths[index], isHeader)));
        return row;
    }

    private static Wp.TableCell CreateCell(string value, int width, bool isHeader)
    {
        return new Wp.TableCell(
            new Wp.TableCellProperties(
                new Wp.TableCellWidth { Width = width.ToString(), Type = Wp.TableWidthUnitValues.Dxa }),
            CreateParagraph(value, isHeader, TextFontSize));
    }
}