using System;
using System.Windows.Forms;
using WinFormsApp1.Reports;

namespace WinFormsApp1.Forms
{
    public partial class FormRefuelChartReport : Form
    {
        private readonly ChartReport _report;

        public FormRefuelChartReport(ChartReport report)
        {
            InitializeComponent();
            _report = report ?? throw new ArgumentNullException(nameof(report));
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            using var dialog = new SaveFileDialog
            {
                Filter = "PDF (*.pdf)|*.pdf",
                FileName = "Диаграмма.pdf"
            };
            if (dialog.ShowDialog() != DialogResult.OK) return;

            if (_report.CreateChart(dialog.FileName, dateTimePickerDate.Value))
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