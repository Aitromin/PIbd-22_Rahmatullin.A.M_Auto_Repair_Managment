using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Shapes.Charts;
using MigraDoc.Rendering;

namespace Auto_Repair_Managment.Reports.Builders;

public sealed class PdfBuilder
{
    private const string FontName = "Arial";
    private const double NormalFontSize = 11;
    private const double HeadingFontSize = 16;
    private const double ChartWidthCentimeters = 16;
    private const double ChartHeightCentimeters = 10;
    private const double SpaceAfterCentimeters = 0.5;

    private readonly Document document = new();
    private readonly Section section;

    public PdfBuilder()
    {
        Style normalStyle = document.Styles[StyleNames.Normal]!;
        normalStyle.Font.Name = FontName;
        normalStyle.Font.Size = NormalFontSize;
        section = document.AddSection();
    }

    public void AddHeading(string text)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(text);
        Paragraph paragraph = section.AddParagraph(text);
        paragraph.Format.Font.Size = HeadingFontSize;
        paragraph.Format.Font.Bold = true;
        paragraph.Format.SpaceAfter = Unit.FromCentimeter(SpaceAfterCentimeters);
    }

    public void AddText(string text)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(text);
        Paragraph paragraph = section.AddParagraph(text);
        paragraph.Format.SpaceAfter = Unit.FromCentimeter(SpaceAfterCentimeters);
    }

    public void AddPieChart(IReadOnlyList<PieChartSlice> slices)
    {
        ArgumentNullException.ThrowIfNull(slices);
        if (slices.Count == 0)
        {
            throw new ArgumentException("Для диаграммы нужен хотя бы один сектор.");
        }

        Chart chart = section.AddChart(ChartType.Pie2D);
        chart.Width = Unit.FromCentimeter(ChartWidthCentimeters);
        chart.Height = Unit.FromCentimeter(ChartHeightCentimeters);

        Series series = chart.SeriesCollection.AddSeries();
        series.Add(slices.Select(slice => slice.Value).ToArray());
        series.HasDataLabel = true;

        XSeries labels = chart.XValues.AddXSeries();
        labels.Add(slices.Select(slice => slice.Label).ToArray());

        chart.DataLabel.Type = DataLabelType.Percent;
        chart.DataLabel.Position = DataLabelPosition.OutsideEnd;
        chart.DataLabel.Font.Name = FontName;
        chart.RightArea.AddLegend();
    }

    public void Save(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        PdfDocumentRenderer renderer = new() { Document = document };
        renderer.RenderDocument();
        renderer.PdfDocument.Save(filePath);
    }
}
