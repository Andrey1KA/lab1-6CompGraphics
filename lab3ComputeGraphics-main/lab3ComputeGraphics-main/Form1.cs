using System;
using System.Globalization;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using NCalc;

namespace KompGraficks3
{
    
    public partial class Form1 : Form
    {
        private double a, b, h;

        private double x, y;

        public Form1()
        {
            InitializeComponent();

          
            for (int i = 0; i < chart.Series.Count; i++)
                chart.Series[i].MarkerStyle = MarkerStyle.Circle;

            chart.ChartAreas[0].AxisX.Title = "x";
            chart.ChartAreas[0].AxisY.Title = "y";
        }

        
        private void BuildGraph(object sender, EventArgs e)
        {
        
            if (!AnyChecked())
            {
                MessageBox.Show("Отметьте хотя бы одну формулу");
                return;
            }

           
            DefaultParams();

            try
            {
                
                a = double.Parse(txtFrom.Text.Replace(',', '.'), CultureInfo.InvariantCulture);
                b = double.Parse(txtTo.Text.Replace(',', '.'), CultureInfo.InvariantCulture);
                h = double.Parse(txtStep.Text.Replace(',', '.'), CultureInfo.InvariantCulture);
            }
            catch (Exception)
            {
              
                MessageBox.Show("Неверные параметры");
                return;
            }

            if (h <= 0)
            {
                MessageBox.Show("Шаг должен быть больше нуля");
                return;
            }

          
            if ((b - a) / h > 5000)
            {
                MessageBox.Show("Слишком маленький шаг");
                return;
            }

            ApplyLook();
            AxisScale();

           
            if (checkFirst.Checked && !DrawFormula(0, txtF1.Text))
            {
                ShowPoints();
                return;
            }
            if (checkSecond.Checked && !DrawFormula(1, txtF2.Text))
            {
                ShowPoints();
                return;
            }
            if (checkThird.Checked && !DrawFormula(2, txtF3.Text))
            {
                ShowPoints();
                return;
            }
            if (checkFourth.Checked && !DrawFormula(3, txtF4.Text))
            {
                ShowPoints();
                return;
            }

            ShowPoints();
        }

        private void ClearGraph(object sender, EventArgs e)
        {
            for (int i = 0; i < chart.Series.Count; i++)
                chart.Series[i].Points.Clear();

            ShowPoints();
        }

        private void GraphChanged(object sender, EventArgs e)
        {
            ShowPoints();
        }

     
        private void ShowPoints()
        {
            listPoints.Items.Clear();
            int index = comboGraph.SelectedIndex;
            if (index < 0 || index >= chart.Series.Count)
                return;

            Series series = chart.Series[index];
            foreach (DataPoint point in series.Points)
            {
                if (point.IsEmpty)
                    continue;

                double px = point.XValue;
                double py = point.YValues[0];
                listPoints.Items.Add("x=" + px.ToString("0.##") + "   y=" + py.ToString("0.##"));
            }
        }

    
        private bool AnyChecked()
        {
            return checkFirst.Checked || checkSecond.Checked || checkThird.Checked || checkFourth.Checked;
        }

        
        private void DefaultParams()
        {
            if (txtFrom.Text.Trim() == "")
                txtFrom.Text = "-10";
            if (txtTo.Text.Trim() == "")
                txtTo.Text = "10";
            if (txtStep.Text.Trim() == "")
                txtStep.Text = "0.1";
        }

        
        private void AxisScale()
        {
            if (a >= b)
                return;

            Axis axis = chart.ChartAreas[0].AxisX;
            axis.Minimum = a;
            axis.Maximum = b;
            axis.IsMarginVisible = false;

            double span = b - a;
            double interval = 1;
            if (span >= 20)
                interval = 5;
            else if (span >= 10)
                interval = 2;
            else if (span >= 4)
                interval = 1;
            else if (span >= 1)
                interval = 0.5;
            else
                interval = span / 4;

            axis.Interval = interval;
            axis.LabelStyle.Format = interval >= 1 ? "0" : "0.##";
        }

       
        private void ApplyLook()
        {
            if (txtWidth.Text.Trim() == "")
                txtWidth.Text = "2";
            if (txtMarker.Text.Trim() == "")
                txtMarker.Text = "5";

            int width = WholeNumber(txtWidth.Text, 2);
            int marker = WholeNumber(txtMarker.Text, 6);

            for (int i = 0; i < chart.Series.Count; i++)
            {
  
                chart.Series[i].BorderWidth = width;
                
                chart.Series[i].MarkerSize = marker;
            }
        }

        private int WholeNumber(string text, int ifEmpty)
        {
            int value;
            if (!int.TryParse(text, out value) || value <= 0)
                return ifEmpty;
            return value;
        }

        
        bool DrawFormula(int seriesIndex, string formula)
        {
            if (formula.Trim() == "")
            {
                MessageBox.Show("Введите формулу");
                return false;
            }

            Series series = chart.Series[seriesIndex];
            
            series.Points.Clear();
            series.ChartType = SelectedChartType();
            series.Name = formula;

            Expression expression = new Expression(formula);
            if (expression.HasErrors())
            {
                MessageBox.Show(expression.Error);
                return false;
            }

            // Подключил  tg и ctg
            SchoolFunctions(expression);

            x = a;
            int finite = 0;  // если норм точка(число)
            try
            {
                while (x <= b)
                {
                    expression.Parameters["x"] = x;
                    y = Convert.ToDouble(expression.Evaluate());

                   
                    if (double.IsNaN(y) || double.IsInfinity(y) || Math.Abs(y) > 20)
                    {
                        int index = series.Points.AddXY(x, 0.0);
                        series.Points[index].IsEmpty = true;
                    }
                    else
                    {
                        series.Points.AddXY(x, y);
                        finite++;
                    }
                    x += h;
                }
            }
            catch (Exception)
            {
                series.Points.Clear();
                MessageBox.Show("Ошибка в формуле");
                return false;
            }

            if (finite == 0)
            {
                series.Points.Clear();
                MessageBox.Show("Формула не даёт числовых значений");
                return false;
            }

            return true;
        }

        
        private void SchoolFunctions(Expression expression)
        {
            expression.EvaluateFunction += delegate(string name, FunctionArgs args)
            {
                if (args.Parameters.Length != 1)
                    return;

                double arg = Convert.ToDouble(args.Parameters[0].Evaluate());
                if (string.Equals(name, "tg", StringComparison.OrdinalIgnoreCase))
                    args.Result = Math.Tan(arg);
                if (string.Equals(name, "ctg", StringComparison.OrdinalIgnoreCase))
                    args.Result = 1.0 / Math.Tan(arg);
            };
        }


        SeriesChartType SelectedChartType()
        {
            switch (comboType.SelectedIndex)
            {
                case 1:
                    return SeriesChartType.Spline;  
                case 2:
                    return SeriesChartType.Point;    
                case 3:
                    return SeriesChartType.Column;   
                case 4:
                    return SeriesChartType.Area;     
                default:
                    return SeriesChartType.Line;     
            }
        }
    }
}
