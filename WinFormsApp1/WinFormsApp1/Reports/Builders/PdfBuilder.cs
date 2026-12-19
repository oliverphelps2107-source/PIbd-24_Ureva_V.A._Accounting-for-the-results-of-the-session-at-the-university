using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using MigraDoc;
using MigraDoc.DocumentObjectModel;
using MigraDoc.Rendering;
using Chart = MigraDoc.DocumentObjectModel.Shapes.Charts.Chart;
using ChartType = MigraDoc.DocumentObjectModel.Shapes.Charts.ChartType;
using DataLabelPosition = MigraDoc.DocumentObjectModel.Shapes.Charts.DataLabelPosition;
using DataLabelType = MigraDoc.DocumentObjectModel.Shapes.Charts.DataLabelType;

namespace WinFormsApp1.Reports.Builders
{
    internal class PdfBuilder
    {
        private readonly string _filePath;
        private readonly Document _document;

        public PdfBuilder(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentNullException(nameof(filePath));
            }

            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }

            _filePath = filePath;
            PredefinedFontsAndChars.ErrorFontName = "Arial";
            _document = new Document();
            DefineStyles();
        }

        public PdfBuilder AddHeader(string header)
        {
            var section = _document.Sections.Count == 0 ? _document.AddSection() : _document.LastSection;
            section.AddParagraph(header, "NormalBold");
            return this;
        }

        public PdfBuilder AddParagraph(string text)
        {
            var section = _document.Sections.Count == 0 ? _document.AddSection() : _document.LastSection;
            section.AddParagraph(text, "Normal");
            return this;
        }

        public PdfBuilder AddPieChart(string title, List<(string Caption, double Value)> data)
        {
            var section = _document.Sections.Count == 0 ? _document.AddSection() : _document.LastSection;
            if (data == null || data.Count == 0)
            {
                section.AddParagraph("Нет данных за выбранную дату", "Normal");
                return this;
            }

            var chart = new Chart(ChartType.Pie2D);//диаграмма
            var series = chart.SeriesCollection.AddSeries();
            series.Add(data.Select(x => x.Value).ToArray());

            var xseries = chart.XValues.AddXSeries();
            xseries.Add(data.Select(x => x.Caption).ToArray());

            chart.DataLabel.Type = DataLabelType.Percent;//проценты
            chart.DataLabel.Position = DataLabelPosition.OutsideEnd;
            chart.Width = Unit.FromCentimeter(16);
            chart.Height = Unit.FromCentimeter(10);

            var titleParagraph = chart.TopArea.AddParagraph(title);
            titleParagraph.Format.Font.Bold = true;
            titleParagraph.Format.Font.Size = 12;

            chart.PlotArea.LineFormat.Width = 1;
            chart.PlotArea.LineFormat.Visible = false;
            var legend = chart.RightArea.AddLegend();
            legend.Format.Font.Size = 9;

            section.Add(chart);
            return this;
        }

        public void Build()
        {
            var renderer = new PdfDocumentRenderer
            {
                Document = _document
            };
            renderer.RenderDocument();
            renderer.PdfDocument.Save(_filePath);
        }

        private void DefineStyles()
        {
            var normalStyle = _document.Styles["Normal"]!;
            normalStyle.Font.Name = "Arial";
            normalStyle.Font.Size = 11;

            var boldStyle = _document.Styles.AddStyle("NormalBold", "Normal");
            boldStyle.Font.Name = "Arial";
            boldStyle.Font.Size = 14;
            boldStyle.Font.Bold = true;
        }
    }
}