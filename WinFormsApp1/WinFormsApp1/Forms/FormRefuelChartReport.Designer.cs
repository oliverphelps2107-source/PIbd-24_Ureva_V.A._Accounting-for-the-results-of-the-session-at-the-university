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
            // 
            // labelDate
            // 
            labelDate.AutoSize = true;
            labelDate.Location = new Point(30, 30);
            labelDate.Name = "labelDate";
            labelDate.Size = new Size(41, 20);
            labelDate.TabIndex = 0;
            labelDate.Text = "Дата";
            // 
            // dateTimePickerDate
            // 
            dateTimePickerDate.Format = DateTimePickerFormat.Short;
            dateTimePickerDate.Location = new Point(30, 55);
            dateTimePickerDate.Name = "dateTimePickerDate";
            dateTimePickerDate.Size = new Size(200, 27);
            dateTimePickerDate.TabIndex = 1;
            // 
            // buttonSave
            // 
            buttonSave.Location = new Point(30, 100);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(120, 35);
            buttonSave.TabIndex = 2;
            buttonSave.Text = "Сохранить";
            buttonSave.Click += buttonSave_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.Location = new Point(160, 100);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(120, 35);
            buttonCancel.TabIndex = 3;
            buttonCancel.Text = "Отмена";
            buttonCancel.Click += buttonCancel_Click;
            // 
            // FormRefuelChartReport
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(320, 160);
            Controls.Add(labelDate);
            Controls.Add(dateTimePickerDate);
            Controls.Add(buttonSave);
            Controls.Add(buttonCancel);
            Name = "FormRefuelChartReport";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Распределение стипендий pdf";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label labelDate;
        private DateTimePicker dateTimePickerDate;
        private Button buttonSave;
        private Button buttonCancel;
    }
}