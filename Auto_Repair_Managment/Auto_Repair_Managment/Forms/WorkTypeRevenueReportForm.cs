using Auto_Repair_Managment.Reports;

namespace Auto_Repair_Managment.Forms;

public partial class WorkTypeRevenueReportForm : Form
{
    private readonly WorkTypeRevenuePdfReport report;

    public WorkTypeRevenueReportForm(WorkTypeRevenuePdfReport report)
    {
        ArgumentNullException.ThrowIfNull(report);
        InitializeComponent();
        this.report = report;
        reportDateDateTimePicker.Value = DateTime.Today;
    }

    private void GenerateButton_Click(object? sender, EventArgs e)
    {
        using SaveFileDialog dialog = new()
        {
            Filter = "Документ PDF (*.pdf)|*.pdf",
            DefaultExt = "pdf",
            FileName = "Выручка по видам работ"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            report.Create(reportDateDateTimePicker.Value.Date, dialog.FileName);
            MessageBox.Show("Отчет сформирован.", "Отчет", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception exception)
        {
            MessageBox.Show($"Не удалось сформировать отчет: {exception.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
