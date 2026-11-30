namespace Auto_Repair_Managment.Forms;

partial class ReferenceBooksReportForm
{
    private System.ComponentModel.IContainer components = null;
    private Label referenceBooksLabel;
    private CheckBox mechanicsCheckBox;
    private CheckBox workTypesCheckBox;
    private CheckBox sparePartsCheckBox;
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
        referenceBooksLabel = new Label();
        mechanicsCheckBox = new CheckBox();
        workTypesCheckBox = new CheckBox();
        sparePartsCheckBox = new CheckBox();
        generateButton = new Button();
        cancelButton = new Button();
        SuspendLayout();
        referenceBooksLabel.AutoSize = true;
        referenceBooksLabel.Location = new Point(12, 15);
        referenceBooksLabel.Text = "Справочники:";
        referenceBooksLabel.Name = "referenceBooksLabel";
        referenceBooksLabel.TabIndex = 0;
        mechanicsCheckBox.AutoSize = true;
        mechanicsCheckBox.Checked = true;
        mechanicsCheckBox.CheckState = CheckState.Checked;
        mechanicsCheckBox.Location = new Point(150, 14);
        mechanicsCheckBox.Text = "Механики";
        mechanicsCheckBox.UseVisualStyleBackColor = true;
        mechanicsCheckBox.Name = "mechanicsCheckBox";
        mechanicsCheckBox.TabIndex = 1;
        workTypesCheckBox.AutoSize = true;
        workTypesCheckBox.Checked = true;
        workTypesCheckBox.CheckState = CheckState.Checked;
        workTypesCheckBox.Location = new Point(150, 44);
        workTypesCheckBox.Text = "Виды работ";
        workTypesCheckBox.UseVisualStyleBackColor = true;
        workTypesCheckBox.Name = "workTypesCheckBox";
        workTypesCheckBox.TabIndex = 2;
        sparePartsCheckBox.AutoSize = true;
        sparePartsCheckBox.Checked = true;
        sparePartsCheckBox.CheckState = CheckState.Checked;
        sparePartsCheckBox.Location = new Point(150, 74);
        sparePartsCheckBox.Text = "Запчасти";
        sparePartsCheckBox.UseVisualStyleBackColor = true;
        sparePartsCheckBox.Name = "sparePartsCheckBox";
        sparePartsCheckBox.TabIndex = 3;
        generateButton.Location = new Point(230, 118);
        generateButton.Name = "generateButton";
        generateButton.Size = new Size(110, 30);
        generateButton.TabIndex = 90;
        generateButton.Text = "Сформировать";
        generateButton.UseVisualStyleBackColor = true;
        generateButton.Click += GenerateButton_Click;
        cancelButton.DialogResult = DialogResult.Cancel;
        cancelButton.Location = new Point(348, 118);
        cancelButton.Name = "cancelButton";
        cancelButton.Size = new Size(90, 30);
        cancelButton.TabIndex = 91;
        cancelButton.Text = "Закрыть";
        cancelButton.UseVisualStyleBackColor = true;
        AcceptButton = generateButton;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = cancelButton;
        ClientSize = new Size(450, 163);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "ReferenceBooksReportForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Отчет по справочникам";
        Controls.Add(referenceBooksLabel);
        Controls.Add(mechanicsCheckBox);
        Controls.Add(workTypesCheckBox);
        Controls.Add(sparePartsCheckBox);
        Controls.Add(generateButton);
        Controls.Add(cancelButton);
        ResumeLayout(false);
        PerformLayout();
    }
}
