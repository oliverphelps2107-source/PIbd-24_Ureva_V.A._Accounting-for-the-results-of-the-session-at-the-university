namespace WinFormsApp1.Forms
{
    partial class FormCarFuelReport
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            labelGroup = new Label();
            numericUpDownGroupId = new NumericUpDown();
            labelFrom = new Label();
            dateTimePickerFrom = new DateTimePicker();
            labelTo = new Label();
            dateTimePickerTo = new DateTimePicker();
            buttonSave = new Button();
            buttonCancel = new Button();

            ((System.ComponentModel.ISupportInitialize)numericUpDownGroupId).BeginInit();
            SuspendLayout();

            labelGroup.AutoSize = true;
            labelGroup.Location = new Point(30, 30);
            labelGroup.Text = "ID группы";

            numericUpDownGroupId.Location = new Point(30, 55);
            numericUpDownGroupId.Minimum = 1;
            numericUpDownGroupId.Maximum = 10000;
            numericUpDownGroupId.Value = 1;
            numericUpDownGroupId.Size = new Size(120, 27);

            labelFrom.AutoSize = true;
            labelFrom.Location = new Point(30, 95);
            labelFrom.Text = "С даты";

            dateTimePickerFrom.Location = new Point(30, 120);
            dateTimePickerFrom.Size = new Size(200, 27);
            dateTimePickerFrom.Format = DateTimePickerFormat.Short;

            labelTo.AutoSize = true;
            labelTo.Location = new Point(30, 160);
            labelTo.Text = "По дату";

            dateTimePickerTo.Location = new Point(30, 185);
            dateTimePickerTo.Size = new Size(200, 27);
            dateTimePickerTo.Format = DateTimePickerFormat.Short;

            buttonSave.Location = new Point(30, 230);
            buttonSave.Size = new Size(120, 35);
            buttonSave.Text = "Сохранить";
            buttonSave.Click += buttonSave_Click;

            buttonCancel.Location = new Point(160, 230);
            buttonCancel.Size = new Size(120, 35);
            buttonCancel.Text = "Отмена";
            buttonCancel.Click += buttonCancel_Click;

            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(320, 300);
            Controls.Add(labelGroup);
            Controls.Add(numericUpDownGroupId);
            Controls.Add(labelFrom);
            Controls.Add(dateTimePickerFrom);
            Controls.Add(labelTo);
            Controls.Add(dateTimePickerTo);
            Controls.Add(buttonSave);
            Controls.Add(buttonCancel);
            Name = "FormCarFuelReport";
            Text = "Ведомость по экзаменам";
            StartPosition = FormStartPosition.CenterParent;

            ((System.ComponentModel.ISupportInitialize)numericUpDownGroupId).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label labelGroup;
        private NumericUpDown numericUpDownGroupId;
        private Label labelFrom;
        private DateTimePicker dateTimePickerFrom;
        private Label labelTo;
        private DateTimePicker dateTimePickerTo;
        private Button buttonSave;
        private Button buttonCancel;
    }
}