using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using OpenTK;
using OpenTK.Graphics.OpenGL;

namespace KompGraficks4
{
    public partial class Form1 : Form
    {
        const int depth = 7;           
        const float reduction = 0.40f; 

        readonly List<Vector2> points = new List<Vector2>();
        float[] cum = new float[0]; // cum[i] — длина контура от начала до точки i
        float total;                 

        float lineWidth = 2.0f;      
        float red, green, blue;      
        double duration = 5.0;       

        bool ready;                 
        bool finished = true;        
        readonly Stopwatch clock = new Stopwatch();
        Timer timer;

        public Form1()
        {
            InitializeComponent(); 
            timer = new Timer();         
            timer.Interval = 16;         
            timer.Tick += AnimationTick; 
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            timer.Stop();    
            timer.Dispose(); 
            base.OnFormClosed(e);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Escape)
                Close();
        }

        private void Redraw(object sender, EventArgs e)
        {
            if (!ApplyLook())
                return;
            BeginAnimation();
        }

        private void DefaultParams()
        {
            if (txtWidth.Text.Trim() == "")
                txtWidth.Text = "2";
            if (txtColor.Text.Trim() == "")
                txtColor.Text = "Black";
            if (txtTime.Text.Trim() == "")
                txtTime.Text = "5";
        }

        private bool ApplyLook()
        {
            DefaultParams();

            float width;
            float seconds;
            if (!PositiveFloat(txtWidth.Text, out width))
            {
                MessageBox.Show("Толщина должна быть больше нуля");
                return false;
            }
            if (!PositiveFloat(txtTime.Text, out seconds))
            {
                MessageBox.Show("Время должно быть больше нуля");
                return false;
            }

            Color color = Color.FromName(txtColor.Text.Trim());
            if (!color.IsKnownColor)
            {
                MessageBox.Show("Неизвестное имя цвета. Например: Black, Red, Blue");
                return false;
            }

            lineWidth = width;
            duration = seconds;
            red = color.R / 255.0f;
            green = color.G / 255.0f;
            blue = color.B / 255.0f;
            return true;

        }

        private bool PositiveFloat(string text, out float value)
        {
            string normalized = text.Replace(',', '.');
            if (!float.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out value))
                return false;
            return value > 0.0f;
        }

        private void BeginAnimation()
        {
            finished = false;       
            clock.Restart();        
            timer.Start();          
            gl.Invalidate();        // вызывает GlPaint
        }

        private void AnimationTick(object sender, EventArgs e)
            {
                if (IsDisposed || !ready) 
                    return;
                if (clock.Elapsed.TotalSeconds >= duration) 
                    finished = true;
                
                gl.Invalidate();
                if (finished)  
                    timer.Stop();
        }

        private void GlLoad(object sender, EventArgs e)
        {
            gl.MakeCurrent(); 
            ready = true;     
            gl.VSync = true;  
            GL.ClearColor(1.0f, 1.0f, 1.0f, 1.0f); 
            SetupProjection(); 
            BuildContour();    
            ApplyLook();       
            BeginAnimation();  
        }

        private void GlResize(object sender, EventArgs e)
        {
            if (!ready || gl.Width <= 0 || gl.Height <= 0) 
                return;
            gl.MakeCurrent();
            SetupProjection(); 
            gl.Invalidate();   
        }

        private void GlPaint(object sender, PaintEventArgs e)
        {
            if (!ready) return;
            gl.MakeCurrent();
            GL.Clear(ClearBufferMask.ColorBufferBit); 
            DrawProgress();                           
            gl.SwapBuffers();                        

        }

        void SetupProjection()
        {
            GL.Viewport(0, 0, gl.Width, gl.Height); 
            float aspect = gl.Height == 0 ? 1.0f : gl.Width / (float)gl.Height; 
            float half = 1.05f; 
            Matrix4 projection;


            if (aspect >= 1.0f) 
                projection = Matrix4.CreateOrthographicOffCenter(-half * aspect, half * aspect, -half, half, -1.0f, 1.0f);
            else                
                projection = Matrix4.CreateOrthographicOffCenter(-half, half, -half / aspect, half / aspect, -1.0f, 1.0f);

            GL.MatrixMode(MatrixMode.Projection); 
            GL.LoadMatrix(ref projection);       
            GL.MatrixMode(MatrixMode.Modelview);  
            GL.LoadIdentity();
        }

        void DrawProgress()
        {
            int n = points.Count;
            if (n < 2 || total <= 0.0f) return;

            float progress = 1.0f;
            if (!finished && duration > 0.0)
            {
                progress = (float)(clock.Elapsed.TotalSeconds / duration);
                if (progress < 0.0f) progress = 0.0f;
                if (progress > 1.0f) progress = 1.0f;
            }

            GL.LineWidth(lineWidth);
            GL.Color3(red, green, blue);
            GL.Begin(BeginMode.LineStrip);

            if (progress >= 1.0f)
            {
                for (int i = 0; i < n; i++)
                    GL.Vertex2(points[i].X, points[i].Y);
                GL.End();
                return;
            }


            float target = progress * total;  
            int seg = FindSegment(target);    // индекс отрезк

            for (int i = 0; i <= seg; i++)
                GL.Vertex2(points[i].X, points[i].Y);

            float segLen = cum[seg + 1] - cum[seg];
            float frac = segLen <= 0.0f ? 0.0f : (target - cum[seg]) / segLen;
            if (frac < 0.0f) frac = 0.0f;
            if (frac > 1.0f) frac = 1.0f;

            if (frac > 0.0f)
            {
                // формула линейной интерполяции(поиск точки на прямой между двумя точками)
                float x = points[seg].X + (points[seg + 1].X - points[seg].X) * frac;
                float y = points[seg].Y + (points[seg + 1].Y - points[seg].Y) * frac;
                GL.Vertex2(x, y);
            }
            GL.End();
        }

        // бинарный поиск
        int FindSegment(float target)
        {
            int lo = 0;
            int hi = points.Count - 2; 
            while (lo < hi)
            {
                int mid = (lo + hi + 1) / 2;
                if (cum[mid] <= target) 
                    lo = mid;          
                else
                    hi = mid - 1;       
            }
            return lo;
        }

        void BuildContour()
        {
            points.Clear(); 
            DrawIsland();  
            BuildLengths(); 
        }

        void BuildLengths()
        {
            int n = points.Count; 
            cum = new float[n]; // cum[i] — сколько пути пройдено от 0 точки до i-й
            total = 0.0f;       

            for (int i = 1; i < n; i++)
            {
                float dx = points[i].X - points[i - 1].X;
                float dy = points[i].Y - points[i - 1].Y;
                // длина текущего отрезка по теореме Пифагора
                total += (float)Math.Sqrt(dx * dx + dy * dy);   
                cum[i] = total; 
            }
        }

        void AddPoint(float x, float y)
        {
            points.Add(new Vector2(x, y)); 
        }

        float HalfSide()  
        {
            float p = 1.0f;                            // копится f^n
            for (int i = 0; i < depth; i++)           
            {
                p *= reduction;                        
            }
            float sum = reduction * (1.0f - p) / (1.0f - reduction); // сумма высот выступов
            return 0.90f / (1.0f + 2.0f * sum);        // чем глубже рекусрсия, тем меньше исходный квадрат
        }

        void DrawIsland() 
        {
            float half = HalfSide();                   
            float left = -half;                        
            float right = half;                       
            float bottom = -half;                      
            float top = half;                          
            AddPoint(left, bottom);                    
            Side(left, bottom, right, bottom, depth);  
            Side(right, bottom, right, top, depth);    
            Side(right, top, left, top, depth);        
            Side(left, top, left, bottom, depth);      
        }
        // из png.30 код Рис 4.13
        void Side(float xA, float yA, float xB, float yB, int n)
        // отрезок от A до B; n сколько раз ещё ставить квадрат на середину
        {
            if (n <= 0)                 
            {
                AddPoint(xB, yB);       
                return;                 
            }

            float fact = 0.5f * (1.0f - reduction); 
            float fdx = fact * (xB - xA);           // сдвиг по X на долю fact длины AB
            float fdy = fact * (yB - yA);           // тот же сдвиг по Y
            float xP = xA + fdx;                    // P лежит на AB, на доле fact от A
            float yP = yA + fdy;
            float xS = xB - fdx;                    // S лежит на AB, на доле fact от B, то есть ближе к B
            float yS = yB - fdy;
            float xQ = xP + (yS - yP);              // Q = P + поворот вектора PS на 90° по часовой стрелке
            float yQ = yP - (xS - xP);              // (dx, dy) переходит в (dy, -dx), длина та же, угол прямой
            float xR = xQ + (xS - xP);              // R = Q + (S - P), сторона QR параллельна PS и AB
            float yR = yQ + (yS - yP);              // PQ, QR, RS — три стороны наружного квадрата
            AddPoint(xP, yP);                       // прямая AP, как draw(xP, yP) в листинге книги
            Side(xP, yP, xQ, yQ, n - 1);            // рекурсия на сторону PQ
            Side(xQ, yQ, xR, yR, n - 1);            // рекурсия на внешнюю сторону QR
            Side(xR, yR, xS, yS, n - 1);            // рекурсия на сторону RS
            AddPoint(xB, yB);                       // прямая SB в рекурсию не уходят
        }
    }
}
