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
            comboBoxGroup = new ComboBox();
            labelFrom = new Label();
            dateTimePickerFrom = new DateTimePicker();
            labelTo = new Label();
            dateTimePickerTo = new DateTimePicker();
            buttonSave = new Button();
            buttonCancel = new Button();
            SuspendLayout();
            // 
            // labelGroup
            // 
            labelGroup.AutoSize = true;
            labelGroup.Location = new Point(30, 30);
            labelGroup.Name = "labelGroup";
            labelGroup.Size = new Size(58, 20);
            labelGroup.TabIndex = 0;
            labelGroup.Text = "Группа";
            // 
            // comboBoxGroup
            // 
            comboBoxGroup.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxGroup.Location = new Point(30, 55);
            comboBoxGroup.Name = "comboBoxGroup";
            comboBoxGroup.Size = new Size(200, 28);
            comboBoxGroup.TabIndex = 1;
            // 
            // labelFrom
            // 
            labelFrom.AutoSize = true;
            labelFrom.Location = new Point(30, 95);
            labelFrom.Name = "labelFrom";
            labelFrom.Size = new Size(55, 20);
            labelFrom.TabIndex = 2;
            labelFrom.Text = "С даты";
            // 
            // dateTimePickerFrom
            // 
            dateTimePickerFrom.Format = DateTimePickerFormat.Short;
            dateTimePickerFrom.Location = new Point(30, 120);
            dateTimePickerFrom.Name = "dateTimePickerFrom";
            dateTimePickerFrom.Size = new Size(200, 27);
            dateTimePickerFrom.TabIndex = 3;
            // 
            // labelTo
            // 
            labelTo.AutoSize = true;
            labelTo.Location = new Point(30, 160);
            labelTo.Name = "labelTo";
            labelTo.Size = new Size(62, 20);
            labelTo.TabIndex = 4;
            labelTo.Text = "По дату";
            // 
            // dateTimePickerTo
            // 
            dateTimePickerTo.Format = DateTimePickerFormat.Short;
            dateTimePickerTo.Location = new Point(30, 185);
            dateTimePickerTo.Name = "dateTimePickerTo";
            dateTimePickerTo.Size = new Size(200, 27);
            dateTimePickerTo.TabIndex = 5;
            // 
            // buttonSave
            // 
            buttonSave.Location = new Point(30, 230);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(120, 35);
            buttonSave.TabIndex = 6;
            buttonSave.Text = "Сохранить";
            buttonSave.Click += buttonSave_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.Location = new Point(160, 230);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(120, 35);
            buttonCancel.TabIndex = 7;
            buttonCancel.Text = "Отмена";
            buttonCancel.Click += buttonCancel_Click;
            // 
            // FormCarFuelReport
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(320, 300);
            Controls.Add(labelGroup);
            Controls.Add(comboBoxGroup);
            Controls.Add(labelFrom);
            Controls.Add(dateTimePickerFrom);
            Controls.Add(labelTo);
            Controls.Add(dateTimePickerTo);
            Controls.Add(buttonSave);
            Controls.Add(buttonCancel);
            Name = "FormCarFuelReport";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Ведомость по экзаменам exel";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label labelGroup;
        private ComboBox comboBoxGroup;
        private Label labelFrom;
        private DateTimePicker dateTimePickerFrom;
        private Label labelTo;
        private DateTimePicker dateTimePickerTo;
        private Button buttonSave;
        private Button buttonCancel;
    }
}