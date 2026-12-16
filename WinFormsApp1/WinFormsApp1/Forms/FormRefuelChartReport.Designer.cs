namespace WinFormsApp1.Forms
{
    partial class FormRefuelChartReport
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
            labelDate = new Label();
            dateTimePickerDate = new DateTimePicker();
            buttonSave = new Button();
            buttonCancel = new Button();
            SuspendLayout();

            labelDate.AutoSize = true;
            labelDate.Location = new Point(30, 30);
            labelDate.Text = "Дата";

            dateTimePickerDate.Location = new Point(30, 55);
            dateTimePickerDate.Size = new Size(200, 27);
            dateTimePickerDate.Format = DateTimePickerFormat.Short;

            buttonSave.Location = new Point(30, 100);
            buttonSave.Size = new Size(120, 35);
            buttonSave.Text = "Сохранить";
            buttonSave.Click += buttonSave_Click;

            buttonCancel.Location = new Point(160, 100);
            buttonCancel.Size = new Size(120, 35);
            buttonCancel.Text = "Отмена";
            buttonCancel.Click += buttonCancel_Click;

            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(320, 160);
            Controls.Add(labelDate);
            Controls.Add(dateTimePickerDate);
            Controls.Add(buttonSave);
            Controls.Add(buttonCancel);
            Name = "FormRefuelChartReport";
            Text = "Распределение стипендий";
            StartPosition = FormStartPosition.CenterParent;
            ResumeLayout(false);
            PerformLayout();
        }

        private Label labelDate;
        private DateTimePicker dateTimePickerDate;
        private Button buttonSave;
        private Button buttonCancel;
    }
}