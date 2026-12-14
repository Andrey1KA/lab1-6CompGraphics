using System;
using System.Drawing;

namespace KompGraficks1
{
    public class MyPolygon
    {
        public PointF Center { get; set; }    
        public int Sides { get; set; }        
        public float Radius { get; set; }     
        public PointF[] Points { get; set; }  
        public Color LineColor { get; set; }  
        public Color FillColor { get; set; }  
        public Color BackColor { get; set; }  
        public float Thickness { get; set; }
        public string Label { get; set; }     
        public Font LabelFont { get; set; }   
        public Color LabelColor { get; set; } 

        public MyPolygon()
        {
            Sides = 5;
            Radius = 60f;
            Thickness = 2f;
            LineColor = Color.Red;
            FillColor = Color.Green;
            BackColor = Color.White;
            Label = "";
            LabelFont = SystemFonts.DefaultFont;
            LabelColor = Color.Black;
        }

        public void Draw(Graphics g)
        {
            DrawWithColor(g, LineColor, FillColor);
        }

        public void Delete(Graphics g)
        {
            DrawWithColor(g, BackColor, BackColor);
            DrawLabel(g, BackColor);
        }

        public void DrawLabel(Graphics g, Color color)
        {
            if (string.IsNullOrEmpty(Label)) return;
            PointF at = CaptionPoint(PolygonPoints());
            using (SolidBrush brush = new SolidBrush(color))
                g.DrawString(Label, LabelFont, brush, at.X, at.Y);
        }

        private PointF CaptionPoint(PointF[] pts)
        {
            if (Points == null) return Center;

            float x = 0;
            float y = 0;
            for (int i = 0; i < pts.Length; i++)
            {
                x += pts[i].X;
                y += pts[i].Y;
            }
            return new PointF(x / pts.Length, y / pts.Length);
        }

        private void DrawWithColor(Graphics g, Color line, Color fill)
        {
            PointF[] pts = PolygonPoints();

            using (SolidBrush brush = new SolidBrush(fill))
                g.FillPolygon(brush, pts);

            using (Pen pen = new Pen(line, Thickness))
                g.DrawPolygon(pen, pts);
        }

        private PointF[] PolygonPoints()
        {
            if (Points != null) return Points;

            PointF[] pts = new PointF[Sides];
            double step = 2 * Math.PI / Sides;
            for (int i = 0; i < Sides; i++)
            {
                double angle = step * i - Math.PI / 2;
                pts[i] = new PointF(
                    Center.X + (float)(Radius * Math.Cos(angle)),
                    Center.Y + (float)(Radius * Math.Sin(angle)));
            }
            return pts;
        }
    }
}
