using System.Drawing;
using System.Drawing.Drawing2D;

namespace KompGraficks1
{
    public class MyLine
    {
        public PointF Start { get; set; }        
        public PointF End { get; set; }          
        public float Thickness { get; set; }     
        public Color LineColor { get; set; }     
        public Color BackColor { get; set; }     
        public DashStyle DashStyle { get; set; } // тип: Solid, Dash, Dot, DashDot, DashDotDot
        public LineCap StartCap { get; set; }    // LineCap Flat, Square, Round, Triangle
        public LineCap EndCap { get; set; }      // LineCap Flat, Square, Round, Triangle
        public string Label { get; set; }       
        public Font LabelFont { get; set; }      
        public Color LabelColor { get; set; }   

        public MyLine()
        {
            Thickness = 2f;
            LineColor = Color.Red;
            BackColor = Color.White;
            DashStyle = DashStyle.Dash;
            StartCap = LineCap.Round;
            EndCap = LineCap.ArrowAnchor;
            Label = "";
            LabelFont = SystemFonts.DefaultFont;
            LabelColor = Color.Black;
        }

        public void Draw(Graphics g)
        {
            DrawWithColor(g, LineColor);
        }

        public void Delete(Graphics g)
        {
            DrawWithColor(g, BackColor);
            DrawLabel(g, BackColor);
        }

        public void DrawLabel(Graphics g, Color color)
        {
            if (string.IsNullOrEmpty(Label)) return;
            using (SolidBrush brush = new SolidBrush(color))
                g.DrawString(Label, LabelFont, brush, Start.X, Start.Y + 8);
        }

        private void DrawWithColor(Graphics g, Color color)
        {
            using (Pen pen = new Pen(color, Thickness))
            {
                pen.DashStyle = DashStyle;
                pen.StartCap = StartCap;
                pen.EndCap = EndCap;
                g.DrawLine(pen, Start, End);
            }
        }
    }
}
