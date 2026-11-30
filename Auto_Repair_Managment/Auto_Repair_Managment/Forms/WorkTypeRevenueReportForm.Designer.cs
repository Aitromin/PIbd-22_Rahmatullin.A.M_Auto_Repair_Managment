namespace Auto_Repair_Managment.Forms;

partial class WorkTypeRevenueReportForm
{
    private System.ComponentModel.IContainer components = null;
    private Label reportDateLabel;
    private DateTimePicker reportDateDateTimePicker;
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
        reportDateLabel = new Label();
        reportDateDateTimePicker = new DateTimePicker();
        generateButton = new Button();
        cancelButton = new Button();
        SuspendLayout();
        reportDateLabel.AutoSize = true;
        reportDateLabel.Location = new Point(12, 18);
        reportDateLabel.Text = "Дата:";
        reportDateLabel.Name = "reportDateLabel";
        reportDateLabel.TabIndex = 0;
        reportDateDateTimePicker.Location = new Point(150, 15);
        reportDateDateTimePicker.Format = DateTimePickerFormat.Short;
        reportDateDateTimePicker.Size = new Size(280, 23);
        reportDateDateTimePicker.Name = "reportDateDateTimePicker";
        reportDateDateTimePicker.TabIndex = 1;
        generateButton.Location = new Point(230, 58);
        generateButton.Name = "generateButton";
        generateButton.Size = new Size(110, 30);
        generateButton.TabIndex = 90;
        generateButton.Text = "Сформировать";
        generateButton.UseVisualStyleBackColor = true;
        generateButton.Click += GenerateButton_Click;
        cancelButton.DialogResult = DialogResult.Cancel;
        cancelButton.Location = new Point(348, 58);
        cancelButton.Name = "cancelButton";
        cancelButton.Size = new Size(90, 30);
        cancelButton.TabIndex = 91;
        cancelButton.Text = "Закрыть";
        cancelButton.UseVisualStyleBackColor = true;
        AcceptButton = generateButton;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = cancelButton;
        ClientSize = new Size(450, 103);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "WorkTypeRevenueReportForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Выручка по видам работ";
        Controls.Add(reportDateLabel);
        Controls.Add(reportDateDateTimePicker);
        Controls.Add(generateButton);
        Controls.Add(cancelButton);
        ResumeLayout(false);
        PerformLayout();
    }
}
