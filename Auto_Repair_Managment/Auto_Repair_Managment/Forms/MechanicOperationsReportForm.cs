using Auto_Repair_Managment.Entity;
using Auto_Repair_Managment.Reports;
using Auto_Repair_Managment.Repositories;

namespace Auto_Repair_Managment.Forms;

public partial class MechanicOperationsReportForm : Form
{
    private readonly MechanicOperationsExcelReport report;

    public MechanicOperationsReportForm(IMechanicRepository mechanicRepository, MechanicOperationsExcelReport report)
    {
        ArgumentNullException.ThrowIfNull(mechanicRepository);
        ArgumentNullException.ThrowIfNull(report);
        InitializeComponent();
        this.report = report;
        FillMechanicItems(mechanicRepository);
        dateFromDateTimePicker.Value = DateTime.Today.AddMonths(-1);
        dateToDateTimePicker.Value = DateTime.Today;
    }

    private void FillMechanicItems(IMechanicRepository mechanicRepository)
    {
        mechanicComboBox.Items.Add(new LookupItem<int>("Все механики", 0));
        foreach (Mechanic mechanic in mechanicRepository.GetAll().OrderBy(mechanic => mechanic.FullName))
        {
            mechanicComboBox.Items.Add(new LookupItem<int>(mechanic.FullName, mechanic.Id));
        }

        mechanicComboBox.SelectedIndex = 0;
    }

    private void GenerateButton_Click(object? sender, EventArgs e)
    {
        DateTime dateFrom = dateFromDateTimePicker.Value.Date;
        DateTime dateTo = dateToDateTimePicker.Value.Date;
        if (dateFrom > dateTo)
        {
            MessageBox.Show("Дата начала периода не может быть позже даты окончания.", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        int selectedId = (mechanicComboBox.SelectedItem as LookupItem<int>)?.Value ?? 0;
        int? mechanicId = selectedId == 0 ? null : selectedId;

        using SaveFileDialog dialog = new()
        {
            Filter = "Книга Excel (*.xlsx)|*.xlsx",
            DefaultExt = "xlsx",
            FileName = "Операции механиков"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            report.Create(mechanicId, dateFrom, dateTo, dialog.FileName);
            MessageBox.Show("Отчет сформирован.", "Отчет", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception exception)
        {
            MessageBox.Show($"Не удалось сформировать отчет: {exception.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
