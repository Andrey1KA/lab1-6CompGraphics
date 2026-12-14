using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace KompGraficks3
{
    // Вторая половина класса Form1. Здесь нет расчёта формулы.
    // Здесь собрано то, что видно до нажатия «Построить»:
    // подписи, поля, кнопки, цвета линий, стартовый текст формул.
    // Нажатие кнопки связано строкой Click += с методом из Form1.cs.
    // Location — левый верхний угол. Size — ширина и высота.
    // Text — надпись. Color у серии — цвет линии.
    partial class Form1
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
            this.groupBoxParams = new System.Windows.Forms.GroupBox();
            this.btnBuild = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.checkFirst = new System.Windows.Forms.CheckBox();
            this.checkSecond = new System.Windows.Forms.CheckBox();
            this.checkThird = new System.Windows.Forms.CheckBox();
            this.checkFourth = new System.Windows.Forms.CheckBox();
            this.labelY1 = new System.Windows.Forms.Label();
            this.labelY2 = new System.Windows.Forms.Label();
            this.labelY3 = new System.Windows.Forms.Label();
            this.labelY4 = new System.Windows.Forms.Label();
            this.txtF1 = new System.Windows.Forms.TextBox();
            this.txtF2 = new System.Windows.Forms.TextBox();
            this.txtF3 = new System.Windows.Forms.TextBox();
            this.txtF4 = new System.Windows.Forms.TextBox();
            this.labelFrom = new System.Windows.Forms.Label();
            this.labelTo = new System.Windows.Forms.Label();
            this.labelStep = new System.Windows.Forms.Label();
            this.labelWidth = new System.Windows.Forms.Label();
            this.labelMarker = new System.Windows.Forms.Label();
            this.labelType = new System.Windows.Forms.Label();
            this.txtFrom = new System.Windows.Forms.TextBox();
            this.txtTo = new System.Windows.Forms.TextBox();
            this.txtStep = new System.Windows.Forms.TextBox();
            this.txtWidth = new System.Windows.Forms.TextBox();
            this.txtMarker = new System.Windows.Forms.TextBox();
            this.comboType = new System.Windows.Forms.ComboBox();
            this.chart = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.groupBoxPoints = new System.Windows.Forms.GroupBox();
            this.comboGraph = new System.Windows.Forms.ComboBox();
            this.listPoints = new System.Windows.Forms.ListBox();
            this.groupBoxParams.SuspendLayout();
            this.groupBoxPoints.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chart)).BeginInit();
            this.SuspendLayout();
            //
            // groupBoxParams
            //
            this.groupBoxParams.Controls.Add(this.btnClear);
            this.groupBoxParams.Controls.Add(this.btnBuild);
            this.groupBoxParams.Controls.Add(this.comboType);
            this.groupBoxParams.Controls.Add(this.labelType);
            this.groupBoxParams.Controls.Add(this.txtMarker);
            this.groupBoxParams.Controls.Add(this.labelMarker);
            this.groupBoxParams.Controls.Add(this.txtWidth);
            this.groupBoxParams.Controls.Add(this.labelWidth);
            this.groupBoxParams.Controls.Add(this.txtStep);
            this.groupBoxParams.Controls.Add(this.txtTo);
            this.groupBoxParams.Controls.Add(this.txtFrom);
            this.groupBoxParams.Controls.Add(this.labelStep);
            this.groupBoxParams.Controls.Add(this.labelTo);
            this.groupBoxParams.Controls.Add(this.labelFrom);
            this.groupBoxParams.Controls.Add(this.txtF4);
            this.groupBoxParams.Controls.Add(this.txtF3);
            this.groupBoxParams.Controls.Add(this.txtF2);
            this.groupBoxParams.Controls.Add(this.txtF1);
            this.groupBoxParams.Controls.Add(this.labelY4);
            this.groupBoxParams.Controls.Add(this.labelY3);
            this.groupBoxParams.Controls.Add(this.labelY2);
            this.groupBoxParams.Controls.Add(this.labelY1);
            this.groupBoxParams.Controls.Add(this.checkFourth);
            this.groupBoxParams.Controls.Add(this.checkThird);
            this.groupBoxParams.Controls.Add(this.checkSecond);
            this.groupBoxParams.Controls.Add(this.checkFirst);
            this.groupBoxParams.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBoxParams.Location = new System.Drawing.Point(0, 0);
            this.groupBoxParams.Name = "groupBoxParams";
            this.groupBoxParams.Size = new System.Drawing.Size(1000, 184);
            this.groupBoxParams.TabIndex = 0;
            this.groupBoxParams.Text = "Параметры";
            // Флажок первой строки. В Form1.cs это checkFirst, серия 0.
            //
            // checkFirst
            //
            this.checkFirst.AutoSize = true;
            this.checkFirst.Location = new System.Drawing.Point(16, 28);
            this.checkFirst.Name = "checkFirst";
            this.checkFirst.Size = new System.Drawing.Size(66, 17);
            this.checkFirst.TabIndex = 0;
            this.checkFirst.Text = "Первый";
            // Подпись y= перед первой формулой. В расчёт не входит, только текст на форме.
            //
            // labelY1
            //
            this.labelY1.AutoSize = true;
            this.labelY1.Location = new System.Drawing.Point(100, 29);
            this.labelY1.Name = "labelY1";
            this.labelY1.Size = new System.Drawing.Size(22, 13);
            this.labelY1.Text = "y=";
            // Поле формулы первой строки. Стартовый текст Cos(x) можно заменить здесь.
            //
            // txtF1
            //
            this.txtF1.Location = new System.Drawing.Point(126, 26);
            this.txtF1.Name = "txtF1";
            this.txtF1.Size = new System.Drawing.Size(360, 20);
            this.txtF1.TabIndex = 1;
            this.txtF1.Text = "Cos(x)";
            // Флажок второй строки. Серия 1.
            //
            // checkSecond
            //
            this.checkSecond.AutoSize = true;
            this.checkSecond.Location = new System.Drawing.Point(16, 58);
            this.checkSecond.Name = "checkSecond";
            this.checkSecond.Size = new System.Drawing.Size(68, 17);
            this.checkSecond.TabIndex = 2;
            this.checkSecond.Text = "Второй";
            //
            // labelY2
            //
            this.labelY2.AutoSize = true;
            this.labelY2.Location = new System.Drawing.Point(100, 59);
            this.labelY2.Name = "labelY2";
            this.labelY2.Size = new System.Drawing.Size(22, 13);
            this.labelY2.Text = "y=";
            // Поле формулы второй строки. Старт: Sin(x).
            //
            // txtF2
            //
            this.txtF2.Location = new System.Drawing.Point(126, 56);
            this.txtF2.Name = "txtF2";
            this.txtF2.Size = new System.Drawing.Size(360, 20);
            this.txtF2.TabIndex = 3;
            this.txtF2.Text = "Sin(x)";
            // Флажок третьей строки. Серия 2.
            //
            // checkThird
            //
            this.checkThird.AutoSize = true;
            this.checkThird.Location = new System.Drawing.Point(16, 88);
            this.checkThird.Name = "checkThird";
            this.checkThird.Size = new System.Drawing.Size(66, 17);
            this.checkThird.TabIndex = 4;
            this.checkThird.Text = "Третий";
            //
            // labelY3
            //
            this.labelY3.AutoSize = true;
            this.labelY3.Location = new System.Drawing.Point(100, 89);
            this.labelY3.Name = "labelY3";
            this.labelY3.Size = new System.Drawing.Size(22, 13);
            this.labelY3.Text = "y=";
            // Поле формулы третьей строки. Старт: tg(x).
            //
            // txtF3
            //
            this.txtF3.Location = new System.Drawing.Point(126, 86);
            this.txtF3.Name = "txtF3";
            this.txtF3.Size = new System.Drawing.Size(360, 20);
            this.txtF3.TabIndex = 5;
            this.txtF3.Text = "tg(x)";
            // Флажок четвёртой строки. Серия 3.
            //
            // checkFourth
            //
            this.checkFourth.AutoSize = true;
            this.checkFourth.Location = new System.Drawing.Point(16, 116);
            this.checkFourth.Name = "checkFourth";
            this.checkFourth.Size = new System.Drawing.Size(77, 17);
            this.checkFourth.TabIndex = 6;
            this.checkFourth.Text = "Четвертый";
            //
            // labelY4
            //
            this.labelY4.AutoSize = true;
            this.labelY4.Location = new System.Drawing.Point(100, 117);
            this.labelY4.Name = "labelY4";
            this.labelY4.Size = new System.Drawing.Size(22, 13);
            this.labelY4.Text = "y=";
            // Поле формулы четвёртой строки. Старт: ctg(x).
            //
            // txtF4
            //
            this.txtF4.Location = new System.Drawing.Point(126, 114);
            this.txtF4.Name = "txtF4";
            this.txtF4.Size = new System.Drawing.Size(360, 20);
            this.txtF4.TabIndex = 7;
            this.txtF4.Text = "ctg(x)";
            //
            // labelFrom
            //
            this.labelFrom.AutoSize = true;
            this.labelFrom.Location = new System.Drawing.Point(16, 152);
            this.labelFrom.Name = "labelFrom";
            this.labelFrom.Size = new System.Drawing.Size(20, 13);
            this.labelFrom.Text = "от";
            // Поле «от». Пустая строка включает DefaultParams в Form1.cs.
            //
            // txtFrom
            //
            this.txtFrom.Location = new System.Drawing.Point(40, 148);
            this.txtFrom.Name = "txtFrom";
            this.txtFrom.Size = new System.Drawing.Size(52, 20);
            this.txtFrom.TabIndex = 4;
            this.txtFrom.Text = "-10";
            //
            // labelTo
            //
            this.labelTo.AutoSize = true;
            this.labelTo.Location = new System.Drawing.Point(104, 152);
            this.labelTo.Name = "labelTo";
            this.labelTo.Size = new System.Drawing.Size(21, 13);
            this.labelTo.Text = "до";
            // Поле «до».
            //
            // txtTo
            //
            this.txtTo.Location = new System.Drawing.Point(128, 148);
            this.txtTo.Name = "txtTo";
            this.txtTo.Size = new System.Drawing.Size(52, 20);
            this.txtTo.TabIndex = 5;
            this.txtTo.Text = "10";
            //
            // labelStep
            //
            this.labelStep.AutoSize = true;
            this.labelStep.Location = new System.Drawing.Point(192, 152);
            this.labelStep.Name = "labelStep";
            this.labelStep.Size = new System.Drawing.Size(28, 13);
            this.labelStep.Text = "шаг";
            // Поле «шаг».
            //
            // txtStep
            //
            this.txtStep.Location = new System.Drawing.Point(224, 148);
            this.txtStep.Name = "txtStep";
            this.txtStep.Size = new System.Drawing.Size(52, 20);
            this.txtStep.TabIndex = 6;
            this.txtStep.Text = "0.1";
            //
            // labelWidth
            //
            this.labelWidth.AutoSize = true;
            this.labelWidth.Location = new System.Drawing.Point(292, 152);
            this.labelWidth.Name = "labelWidth";
            this.labelWidth.Size = new System.Drawing.Size(53, 13);
            this.labelWidth.Text = "толщина";
            // Поле «толщина». Текст "2" — то, что видно при запуске.
            //
            // txtWidth
            //
            this.txtWidth.Location = new System.Drawing.Point(348, 148);
            this.txtWidth.Name = "txtWidth";
            this.txtWidth.Size = new System.Drawing.Size(40, 20);
            this.txtWidth.TabIndex = 7;
            this.txtWidth.Text = "2";
            //
            // labelMarker
            //
            this.labelMarker.AutoSize = true;
            this.labelMarker.Location = new System.Drawing.Point(404, 152);
            this.labelMarker.Name = "labelMarker";
            this.labelMarker.Size = new System.Drawing.Size(37, 13);
            this.labelMarker.Text = "метка";
            // Поле «метка». Текст "6" — размер значка при запуске.
            //
            // txtMarker
            //
            this.txtMarker.Location = new System.Drawing.Point(444, 148);
            this.txtMarker.Name = "txtMarker";
            this.txtMarker.Size = new System.Drawing.Size(40, 20);
            this.txtMarker.TabIndex = 8;
            this.txtMarker.Text = "6";
            //
            // labelType
            //
            this.labelType.AutoSize = true;
            this.labelType.Location = new System.Drawing.Point(500, 30);
            this.labelType.Name = "labelType";
            this.labelType.Size = new System.Drawing.Size(28, 13);
            this.labelType.Text = "Тип";
            // Список типа. Порядок строк важен: его читает SelectedChartType по номеру.
            // SelectedIndex = 0 значит при запуске выбрана «Линия».
            //
            // comboType
            //
            this.comboType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboType.Items.AddRange(new object[] {
                "Линия",
                "Сплайн",
                "Точки",
                "Столбцы",
                "Область"});
            this.comboType.Location = new System.Drawing.Point(540, 26);
            this.comboType.Name = "comboType";
            this.comboType.Size = new System.Drawing.Size(140, 21);
            this.comboType.TabIndex = 9;
            this.comboType.SelectedIndex = 0;
            //
            // btnBuild
            //
            this.btnBuild.Location = new System.Drawing.Point(500, 58);
            this.btnBuild.Name = "btnBuild";
            this.btnBuild.Size = new System.Drawing.Size(110, 28);
            this.btnBuild.TabIndex = 10;
            this.btnBuild.Text = "Построить";
            this.btnBuild.UseVisualStyleBackColor = true;
            // Click вызывает BuildGraph из Form1.cs.
            this.btnBuild.Click += new System.EventHandler(this.BuildGraph);
            //
            // btnClear
            //
            this.btnClear.Location = new System.Drawing.Point(620, 58);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(110, 28);
            this.btnClear.TabIndex = 11;
            this.btnClear.Text = "Очистить";
            this.btnClear.UseVisualStyleBackColor = true;
            // Click вызывает ClearGraph из Form1.cs.
            this.btnClear.Click += new System.EventHandler(this.ClearGraph);
            // Компонент графика. Серия 0 добавляется первой, поэтому её индекс 0.
            // Color — цвет линии. Поменять Color.DodgerBlue на Color.Red — первый график станет красным.
            // ChartArea и Legend — общее поле и общая легенда для всех серий.
            //
            // chart
            //
            this.chart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chart.Location = new System.Drawing.Point(0, 128);
            this.chart.Name = "chart";
            ChartArea chartArea = new ChartArea();
            chartArea.Name = "ChartArea1";
            chartArea.AxisX.MajorGrid.LineColor = Color.Gainsboro;
            chartArea.AxisY.MajorGrid.LineColor = Color.Gainsboro;
            this.chart.ChartAreas.Add(chartArea);
            Legend legend = new Legend();
            legend.Name = "Legend1";
            this.chart.Legends.Add(legend);
            Series seriesFirst = new Series();
            seriesFirst.Name = "Первый";
            seriesFirst.ChartType = SeriesChartType.Line;
            seriesFirst.Color = Color.DodgerBlue;
            seriesFirst.ChartArea = "ChartArea1";
            seriesFirst.Legend = "Legend1";
            Series seriesSecond = new Series();
            seriesSecond.Name = "Второй";
            seriesSecond.ChartType = SeriesChartType.Line;
            seriesSecond.Color = Color.OrangeRed;
            seriesSecond.ChartArea = "ChartArea1";
            seriesSecond.Legend = "Legend1";
            Series seriesThird = new Series();
            seriesThird.Name = "Третий";
            seriesThird.ChartType = SeriesChartType.Line;
            seriesThird.Color = Color.ForestGreen;
            seriesThird.ChartArea = "ChartArea1";
            seriesThird.Legend = "Legend1";
            Series seriesFourth = new Series();
            seriesFourth.Name = "Четвертый";
            seriesFourth.ChartType = SeriesChartType.Line;
            seriesFourth.Color = Color.MediumPurple;
            seriesFourth.ChartArea = "ChartArea1";
            seriesFourth.Legend = "Legend1";
            this.chart.Series.Add(seriesFirst);
            this.chart.Series.Add(seriesSecond);
            this.chart.Series.Add(seriesThird);
            this.chart.Series.Add(seriesFourth);
            this.chart.Size = new System.Drawing.Size(1000, 512);
            this.chart.TabIndex = 1;
            this.chart.Text = "chart";
            //
            // Form1
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 640);
            this.Controls.Add(this.chart);
            this.Controls.Add(this.groupBoxPoints);
            this.Controls.Add(this.groupBoxParams);
            this.MinimumSize = new System.Drawing.Size(900, 520);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            // Заголовок окна. StartPosition.CenterScreen — окно открывается по центру экрана.
            this.Text = "Лабораторная 3";
            // Список тех же точек, что нарисованы кружками. Заполняет ShowPoints в Form1.cs.
            //
            // groupBoxPoints
            //
            this.groupBoxPoints.Controls.Add(this.listPoints);
            this.groupBoxPoints.Controls.Add(this.comboGraph);
            this.groupBoxPoints.Dock = System.Windows.Forms.DockStyle.Right;
            this.groupBoxPoints.Name = "groupBoxPoints";
            this.groupBoxPoints.Padding = new System.Windows.Forms.Padding(6, 18, 6, 6);
            this.groupBoxPoints.Size = new System.Drawing.Size(250, 400);
            this.groupBoxPoints.TabIndex = 2;
            this.groupBoxPoints.Text = "Точки";
            // Какой график показывать в списке: 0 первый, 1 второй, 2 третий, 3 четвертый.
            //
            // comboGraph
            //
            this.comboGraph.Dock = System.Windows.Forms.DockStyle.Top;
            this.comboGraph.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboGraph.Items.AddRange(new object[] {
                "Первый",
                "Второй",
                "Третий",
                "Четвертый"});
            this.comboGraph.Name = "comboGraph";
            this.comboGraph.TabIndex = 1;
            this.comboGraph.SelectedIndex = 0;
            this.comboGraph.SelectedIndexChanged += new System.EventHandler(this.GraphChanged);
            //
            // listPoints
            //
            this.listPoints.BackColor = System.Drawing.SystemColors.Control;
            this.listPoints.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.listPoints.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listPoints.HorizontalScrollbar = true;
            this.listPoints.IntegralHeight = false;
            this.listPoints.Name = "listPoints";
            this.listPoints.TabIndex = 0;
            this.groupBoxParams.ResumeLayout(false);
            this.groupBoxPoints.ResumeLayout(false);
            this.groupBoxParams.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chart)).EndInit();
            this.ResumeLayout(false);
        }

        private GroupBox groupBoxParams;
        private Button btnBuild;
        private Button btnClear;
        private CheckBox checkFirst;
        private CheckBox checkSecond;
        private CheckBox checkThird;
        private CheckBox checkFourth;
        private Label labelY1;
        private Label labelY2;
        private Label labelY3;
        private Label labelY4;
        private TextBox txtF1;
        private TextBox txtF2;
        private TextBox txtF3;
        private TextBox txtF4;
        private Label labelFrom;
        private Label labelTo;
        private Label labelStep;
        private Label labelWidth;
        private Label labelMarker;
        private Label labelType;
        private TextBox txtFrom;
        private TextBox txtTo;
        private TextBox txtStep;
        private TextBox txtWidth;
        private TextBox txtMarker;
        private ComboBox comboType;
        private Chart chart;
        private GroupBox groupBoxPoints;
        private ComboBox comboGraph;
        private ListBox listPoints;
    }
}
