namespace Auto_Repair_Managment.Forms;

partial class MechanicOperationsReportForm
{
    private System.ComponentModel.IContainer components = null;
    private Label mechanicLabel;
    private ComboBox mechanicComboBox;
    private Label dateFromLabel;
    private DateTimePicker dateFromDateTimePicker;
    private Label dateToLabel;
    private DateTimePicker dateToDateTimePicker;
    private Button generateButton;
    private Button cancelButton;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        mechanicLabel = new Label();
        mechanicComboBox = new ComboBox();
        dateFromLabel = new Label();
        dateFromDateTimePicker = new DateTimePicker();
        dateToLabel = new Label();
        dateToDateTimePicker = new DateTimePicker();
        generateButton = new Button();
        cancelButton = new Button();
        SuspendLayout();
        mechanicLabel.AutoSize = true;
        mechanicLabel.Location = new Point(12, 18);
        mechanicLabel.Text = "Механик:";
        mechanicLabel.Name = "mechanicLabel";
        mechanicLabel.TabIndex = 0;
        mechanicComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        mechanicComboBox.FormattingEnabled = true;
        mechanicComboBox.Location = new Point(150, 15);
        mechanicComboBox.Size = new Size(280, 23);
        mechanicComboBox.Name = "mechanicComboBox";
        mechanicComboBox.TabIndex = 1;
        dateFromLabel.AutoSize = true;
        dateFromLabel.Location = new Point(12, 53);
        dateFromLabel.Text = "Дата с:";
        dateFromLabel.Name = "dateFromLabel";
        dateFromLabel.TabIndex = 2;
        dateFromDateTimePicker.Location = new Point(150, 50);
        dateFromDateTimePicker.Format = DateTimePickerFormat.Short;
        dateFromDateTimePicker.Size = new Size(280, 23);
        dateFromDateTimePicker.Name = "dateFromDateTimePicker";
        dateFromDateTimePicker.TabIndex = 3;
        dateToLabel.AutoSize = true;
        dateToLabel.Location = new Point(12, 88);
        dateToLabel.Text = "Дата по:";
        dateToLabel.Name = "dateToLabel";
        dateToLabel.TabIndex = 4;
        dateToDateTimePicker.Location = new Point(150, 85);
        dateToDateTimePicker.Format = DateTimePickerFormat.Short;
        dateToDateTimePicker.Size = new Size(280, 23);
        dateToDateTimePicker.Name = "dateToDateTimePicker";
        dateToDateTimePicker.TabIndex = 5;
        generateButton.Location = new Point(230, 128);
        generateButton.Name = "generateButton";
        generateButton.Size = new Size(110, 30);
        generateButton.TabIndex = 90;
        generateButton.Text = "Сформировать";
        generateButton.UseVisualStyleBackColor = true;
        generateButton.Click += GenerateButton_Click;
        cancelButton.DialogResult = DialogResult.Cancel;
        cancelButton.Location = new Point(348, 128);
        cancelButton.Name = "cancelButton";
        cancelButton.Size = new Size(90, 30);
        cancelButton.TabIndex = 91;
        cancelButton.Text = "Закрыть";
        cancelButton.UseVisualStyleBackColor = true;
        AcceptButton = generateButton;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = cancelButton;
        ClientSize = new Size(450, 173);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "MechanicOperationsReportForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Операции механиков";
        Controls.Add(mechanicLabel);
        Controls.Add(mechanicComboBox);
        Controls.Add(dateFromLabel);
        Controls.Add(dateFromDateTimePicker);
        Controls.Add(dateToLabel);
        Controls.Add(dateToDateTimePicker);
        Controls.Add(generateButton);
        Controls.Add(cancelButton);
        ResumeLayout(false);
        PerformLayout();
    }
}
