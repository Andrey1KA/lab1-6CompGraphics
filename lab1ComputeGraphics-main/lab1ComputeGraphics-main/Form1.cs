using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace KompGraficks1
{
    public partial class Form1 : Form
    {
        Graphics g;                                      
        List<MyLine> lines = new List<MyLine>();         
        List<MyEllipse> ellipses = new List<MyEllipse>();
        List<MyPolygon> regulars = new List<MyPolygon>();
        List<MyPolygon> customs = new List<MyPolygon>();
        List<PointF> vertices = new List<PointF>();      

        public Form1()
        {
            InitializeComponent();
        }

        private void EnableGraphics(object sender, EventArgs e)
        {
            if (g != null) return;
            g = panel1.CreateGraphics();
            btnEnable.Enabled = false;
        }

        private float ThicknessFromBox(TextBox box)
        {
            float width;
            if (!float.TryParse(box.Text, out width) || width <= 0)
                return 2f;
            return width;
        }

        private int SideCount()
        {
            int n;
            if (!int.TryParse(txtSides.Text, out n) || n < 3)
                return 5;
            return n;
        }

       
        private float RegularRadius()
        {
            float radius;
            if (!float.TryParse(txtRadius.Text, out radius) || radius <= 0)
                return 60f;
            return radius;
        }

        
        private int NumberFromBox(TextBox box, int ifEmpty)
        {
            int value;
            if (!int.TryParse(box.Text, out value))
                return ifEmpty;
            return value;
        }

        // Пишется имя DashStyle: Solid, Dash, Dot, DashDot, DashDotDot.
        private DashStyle LineStyle()
        {
            DashStyle style;
            if (Enum.TryParse(txtStyle.Text.Trim(), true, out style))
                return style;
            return DashStyle.Dash;
        }

        private LineCap LineEndFromBox(TextBox box, LineCap ifUnknown)
        {
            LineCap cap;
            if (Enum.TryParse(box.Text.Trim(), true, out cap))
                return cap;
            return ifUnknown;
        }

        private void DeleteLines(object sender, EventArgs e)
        {
            if (g == null) return;
            foreach (MyLine item in lines)
                item.Delete(g);
            lines.Clear();
        }

        private void DeleteEllipses(object sender, EventArgs e)
        {
            if (g == null) return;
            foreach (MyEllipse item in ellipses)
                item.Delete(g);
            ellipses.Clear();
        }

        private void DeleteRegularPolygons(object sender, EventArgs e)
        {
            if (g == null) return;
            foreach (MyPolygon item in regulars)
                item.Delete(g);
            regulars.Clear();
        }

        private void DeleteCustomPolygons(object sender, EventArgs e)
        {
            if (g == null) return;
            foreach (MyPolygon item in customs)
                item.Delete(g);
            customs.Clear();
        }

       
        private void SignAll(object sender, EventArgs e)
        {
            if (g == null) return;
            Font font = new Font("Arial", 12);

            foreach (MyLine item in lines)
            {
                item.Label = "Линия";
                item.LabelFont = font;
                item.LabelColor = Color.Black;
                item.DrawLabel(g, item.LabelColor);
            }
            foreach (MyEllipse item in ellipses)
            {
                item.Label = "Эллипс";
                item.LabelFont = font;
                item.LabelColor = Color.Black;
                item.DrawLabel(g, item.LabelColor);
            }
            foreach (MyPolygon item in regulars)
            {
                item.Label = "Правильный";
                item.LabelFont = font;
                item.LabelColor = Color.Black;
                item.DrawLabel(g, item.LabelColor);
            }
            foreach (MyPolygon item in customs)
            {
                item.Label = "Многоугольник";
                item.LabelFont = font;
                item.LabelColor = Color.Black;
                item.DrawLabel(g, item.LabelColor);
            }
        }

        private void DrawLineShape(object sender, EventArgs e)
        {
            if (g == null) return;

            MyLine item = new MyLine
            {
                Start = new PointF(NumberFromBox(txtLineX1, 20), NumberFromBox(txtLineY1, 20)),
                End = new PointF(NumberFromBox(txtLineX2, 300), NumberFromBox(txtLineY2, 150)),
                Thickness = ThicknessFromBox(txtLineWidth),
                LineColor = Color.Red,
                BackColor = panel1.BackColor,
                DashStyle = LineStyle(),
                StartCap = LineEndFromBox(txtStart, LineCap.Round),
                EndCap = LineEndFromBox(txtEnd, LineCap.ArrowAnchor)
            };
            item.Draw(g);
            lines.Add(item);
        }

        private void DrawEllipseShape(object sender, EventArgs e)
        {
            if (g == null) return;

            MyEllipse item = new MyEllipse
            {
                Center = new PointF(NumberFromBox(txtEllipseX, 150), NumberFromBox(txtEllipseY, 250)),
                Rx = NumberFromBox(txtRx, 80),
                Ry = NumberFromBox(txtRy, 50),
                LineColor = Color.Red,
                FillColor = Color.Green,
                BackColor = panel1.BackColor,
                Thickness = ThicknessFromBox(txtWidth)
            };
            item.Draw(g);
            ellipses.Add(item);
        }


        private void ClearPanel(object sender, EventArgs e)
        {
            if (g == null) return;
            using (SolidBrush brush = new SolidBrush(panel1.BackColor))
                g.FillRectangle(brush, 0, 0, panel1.Width, panel1.Height);
            lines.Clear();
            ellipses.Clear();
            regulars.Clear();
            customs.Clear();
        }

        private void AddVertex(object sender, EventArgs e)
        {
            if (txtX.Text == "" || txtY.Text == "") return;
            int x = Convert.ToInt16(txtX.Text);
            int y = Convert.ToInt16(txtY.Text);
            vertices.Add(new PointF(x, y));
            labelVertices.Text += "вершина" + vertices.Count + ": " + x + ", " + y + "\r\n";
        }

  
        private void ClearVertices(object sender, EventArgs e)
        {
            vertices.Clear();
            labelVertices.Text = "";
        }

        private void DrawRegularPolygon(object sender, EventArgs e)
        {
            if (g == null) return;

            MyPolygon item = new MyPolygon
            {
                Center = new PointF(450, 250),
                Sides = SideCount(),
                Radius = RegularRadius(),
                LineColor = Color.Red,
                FillColor = Color.Green,
                BackColor = panel1.BackColor,
                Thickness = ThicknessFromBox(txtWidth)
            };
            item.Draw(g);
            regulars.Add(item);
        }

        private void DrawCustomPolygon(object sender, EventArgs e)
        {
            if (g == null || vertices.Count < 3) return;

            MyPolygon item = new MyPolygon
            {
                Points = vertices.ToArray(),
                LineColor = Color.Red,
                FillColor = Color.Green,
                BackColor = panel1.BackColor,
                Thickness = ThicknessFromBox(txtWidth)
            };
            item.Draw(g);
            customs.Add(item);
        }
    }
}
