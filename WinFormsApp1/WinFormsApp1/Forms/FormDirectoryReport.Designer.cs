namespace WinFormsApp1.Forms
{
    partial class FormDirectoryReport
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
            checkBoxFaculties = new CheckBox();
            checkBoxDepartments = new CheckBox();
            checkBoxGroups = new CheckBox();
            checkBoxDisciplines = new CheckBox();
            buttonSave = new Button();
            buttonCancel = new Button();
            SuspendLayout();
            // 
            // checkBoxFaculties
            // 
            checkBoxFaculties.AutoSize = true;
            checkBoxFaculties.Location = new Point(30, 30);
            checkBoxFaculties.Name = "checkBoxFaculties";
            checkBoxFaculties.Size = new Size(111, 24);
            checkBoxFaculties.TabIndex = 0;
            checkBoxFaculties.Text = "Факультеты";
            // 
            // checkBoxDepartments
            // 
            checkBoxDepartments.AutoSize = true;
            checkBoxDepartments.Location = new Point(30, 60);
            checkBoxDepartments.Name = "checkBoxDepartments";
            checkBoxDepartments.Size = new Size(94, 24);
            checkBoxDepartments.TabIndex = 1;
            checkBoxDepartments.Text = "Кафедры";
            // 
            // checkBoxGroups
            // 
            checkBoxGroups.AutoSize = true;
            checkBoxGroups.Location = new Point(30, 90);
            checkBoxGroups.Name = "checkBoxGroups";
            checkBoxGroups.Size = new Size(83, 24);
            checkBoxGroups.TabIndex = 2;
            checkBoxGroups.Text = "Группы";
            // 
            // checkBoxDisciplines
            // 
            checkBoxDisciplines.AutoSize = true;
            checkBoxDisciplines.Location = new Point(30, 120);
            checkBoxDisciplines.Name = "checkBoxDisciplines";
            checkBoxDisciplines.Size = new Size(121, 24);
            checkBoxDisciplines.TabIndex = 3;
            checkBoxDisciplines.Text = "Дисциплины";
            // 
            // buttonSave
            // 
            buttonSave.Location = new Point(30, 170);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(120, 35);
            buttonSave.TabIndex = 4;
            buttonSave.Text = "Сохранить";
            buttonSave.Click += buttonSave_Click;
            // 
            // buttonCancel
            // 
            buttonCancel.Location = new Point(160, 170);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(120, 35);
            buttonCancel.TabIndex = 5;
            buttonCancel.Text = "Отмена";
            buttonCancel.Click += buttonCancel_Click;
            // 
            // FormDirectoryReport
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(320, 230);
            Controls.Add(checkBoxFaculties);
            Controls.Add(checkBoxDepartments);
            Controls.Add(checkBoxGroups);
            Controls.Add(checkBoxDisciplines);
            Controls.Add(buttonSave);
            Controls.Add(buttonCancel);
            Name = "FormDirectoryReport";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Отчет со справочниками word";
            ResumeLayout(false);
            PerformLayout();
        }

        private CheckBox checkBoxFaculties;
        private CheckBox checkBoxDepartments;
        private CheckBox checkBoxGroups;
        private CheckBox checkBoxDisciplines;
        private Button buttonSave;
        private Button buttonCancel;
    }
}