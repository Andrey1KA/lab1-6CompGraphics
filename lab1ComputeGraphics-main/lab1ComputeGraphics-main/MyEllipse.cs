using System.Drawing;

namespace KompGraficks1
{

    public class MyEllipse
    {
        public PointF Center { get; set; }    
        public float Rx { get; set; }         
        public float Ry { get; set; }         
        public Color LineColor { get; set; }  
        public Color FillColor { get; set; }  
        public Color BackColor { get; set; }  
        public float Thickness { get; set; }  
        public string Label { get; set; }     
        public Font LabelFont { get; set; }   
        public Color LabelColor { get; set; }

        public MyEllipse()
        {
            Thickness = 2f;
            LineColor = Color.Red;
            FillColor = Color.Green;
            BackColor = Color.White;
            Label = "Эллипс";
            LabelFont = new Font("Arial", 12);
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
            using (SolidBrush brush = new SolidBrush(color))
                g.DrawString(Label, LabelFont, brush, Center.X, Center.Y);
        }

        private void DrawWithColor(Graphics g, Color line, Color fill)
        {
            float x = Center.X - Rx;
            float y = Center.Y - Ry;
            float w = 2f * Rx;
            float h = 2f * Ry;

            using (SolidBrush brush = new SolidBrush(fill))
                g.FillEllipse(brush, x, y, w, h);

            using (Pen pen = new Pen(line, Thickness))
                g.DrawEllipse(pen, x, y, w, h);
        }
    }
}
