using System;
using System.Windows.Forms;
using WinFormsApp1.Reports;

namespace WinFormsApp1.Forms
{
    public partial class FormDirectoryReport : Form
    {
        private readonly DocReport _report;

        public FormDirectoryReport(DocReport report)
        {
            InitializeComponent();
            _report = report ?? throw new ArgumentNullException(nameof(report));
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            using var dialog = new SaveFileDialog
            {
                Filter = "Word (*.docx)|*.docx",
                FileName = "Справочники.docx"
            };
            if (dialog.ShowDialog() != DialogResult.OK) return;

            if (_report.CreateDoc(dialog.FileName,
                checkBoxFaculties.Checked,
                checkBoxDepartments.Checked,
                checkBoxGroups.Checked,
                checkBoxDisciplines.Checked))
            {
                MessageBox.Show("Отчет сформирован!", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Ошибка формирования отчета. Подробности в логе.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonCancel_Click(object sender, EventArgs e) => Close();
    }
}