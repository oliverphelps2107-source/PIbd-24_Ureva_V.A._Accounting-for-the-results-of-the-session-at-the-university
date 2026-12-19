using System;
using System.Linq;
using System.Windows.Forms;
using WinFormsApp1.Reports;
using WinFormsApp1.Repositories;
using WinFormsApp1.Repositories.Implementations;

namespace WinFormsApp1.Forms
{
    public partial class FormCarFuelReport : Form
    {
        private readonly TableReport _report;

        public FormCarFuelReport(TableReport report, IGroupRepository groupRepository)
        {
            InitializeComponent();
            _report = report ?? throw new ArgumentNullException(nameof(report));

            comboBoxGroup.DataSource = groupRepository.ReadGroups().ToList();
            comboBoxGroup.DisplayMember = "Number";
            comboBoxGroup.ValueMember = "Id";

            dateTimePickerFrom.Value = DateTime.Today.AddMonths(-1);
            dateTimePickerTo.Value = DateTime.Today;
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (comboBoxGroup.SelectedIndex < 0)
            {
                MessageBox.Show("Выберите группу!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var dialog = new SaveFileDialog
            {
                Filter = "Excel (*.xlsx)|*.xlsx",
                FileName = "Ведомость.xlsx"
            };
            if (dialog.ShowDialog() != DialogResult.OK) return;

            if (_report.CreateTable(dialog.FileName,
                (int)comboBoxGroup.SelectedValue,
                dateTimePickerFrom.Value,
                dateTimePickerTo.Value))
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