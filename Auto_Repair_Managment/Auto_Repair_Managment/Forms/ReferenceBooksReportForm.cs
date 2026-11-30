using Auto_Repair_Managment.Enums;
using Auto_Repair_Managment.Reports;

namespace Auto_Repair_Managment.Forms;

public partial class ReferenceBooksReportForm : Form
{
    private readonly ReferenceBooksWordReport report;

    public ReferenceBooksReportForm(ReferenceBooksWordReport report)
    {
        ArgumentNullException.ThrowIfNull(report);
        InitializeComponent();
        this.report = report;
    }

    private ReferenceBookSelection GetSelection()
    {
        ReferenceBookSelection selection = ReferenceBookSelection.None;
        if (mechanicsCheckBox.Checked)
        {
            selection |= ReferenceBookSelection.Mechanics;
        }

        if (workTypesCheckBox.Checked)
        {
            selection |= ReferenceBookSelection.WorkTypes;
        }

        if (sparePartsCheckBox.Checked)
        {
            selection |= ReferenceBookSelection.SpareParts;
        }

        return selection;
    }

    private void GenerateButton_Click(object? sender, EventArgs e)
    {
        ReferenceBookSelection selection = GetSelection();
        if (selection == ReferenceBookSelection.None)
        {
            MessageBox.Show("Выберите хотя бы один справочник.", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        using SaveFileDialog dialog = new()
        {
            Filter = "Документ Word (*.docx)|*.docx",
            DefaultExt = "docx",
            FileName = "Справочники"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            report.Create(selection, dialog.FileName);
            MessageBox.Show("Отчет сформирован.", "Отчет", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception exception)
        {
            MessageBox.Show($"Не удалось сформировать отчет: {exception.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
