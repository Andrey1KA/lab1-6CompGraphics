
using OpenTK;                  
using OpenTK.Graphics.OpenGL; 
using OpenTK.Input;           
using System;                 
using System.Drawing;          
using System.Windows.Forms;    

namespace KompGraficks2
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            PolygonInput input = new PolygonInput(); 
            using (Game game = new Game(input))
            {
                game.X = 40; 
                game.Y = 40; 
                input.Location = new Point(game.X + game.Width + 12, game.Y); 
                input.Show();   
                game.Run(30.0); 
            }
            if (!input.IsDisposed)
                input.Close(); 
        }
    }

    class Game : GameWindow
    {
        Vector3 centre = new Vector3(0f, 0f, 4f); 
        int znak = 1;                             
       
        Vector3 pivotShift = new Vector3(0f, 0f, 0f);

        float angle = 0f;    
        float scale = 1f;    
        int scaleZnak = 1;    
        PolygonInput input;   

        public Game(PolygonInput input)
            : base(800, 600, OpenTK.Graphics.GraphicsMode.Default, "OpenTK Quick Start Sample")
        {
            this.input = input;   
            VSync = VSyncMode.On; 
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            GL.ClearColor(0.1f, 0.2f, 0.5f, 0.0f);
            GL.Enable(EnableCap.DepthTest);        
          
            GL.DepthFunc(DepthFunction.Lequal);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e); 
            GL.Viewport(ClientRectangle.X, ClientRectangle.Y, ClientRectangle.Width, ClientRectangle.Height);

            float aspect = Width / (float)Height; 
            // пример 1: угол 45°, видно только z от 1 до 64
            Matrix4 projection = Matrix4.CreatePerspectiveFieldOfView(
                (float)Math.PI / 4, aspect, 1.0f, 64.0f);
            GL.MatrixMode(MatrixMode.Projection);         
            GL.LoadMatrix(ref projection);               
        }

        protected override void OnUpdateFrame(FrameEventArgs e)
        {
            base.OnUpdateFrame(e);

            if (Keyboard[Key.Escape])
                Exit();              
            if (input != null && !input.IsDisposed)
                Application.DoEvents(); 
        }

      
        protected override void OnRenderFrame(FrameEventArgs e)
        {
            base.OnRenderFrame(e); 

            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

            // пример 1: (0,0,0), взгляд в (0,0,1), верх — ось Y
            Matrix4 modelview = Matrix4.LookAt(Vector3.Zero, Vector3.UnitZ, Vector3.UnitY);
            GL.MatrixMode(MatrixMode.Modelview); 
            GL.LoadMatrix(ref modelview);         

            
            DrawTriangle(1.35f, -1.15f);                
            DrawSquare(0f, -1.15f);                      
            DrawRegular(new Vector3(-1.35f, -1.15f, 4f)); 

        
            float dx = 0.1f;          
            int n = 50;               
            bool ownScale = true;     
            bool ownAngle = true;     
            float drawScale = scale;  
            float drawAngle = angle;  
            float typed;              //  TryScale / TryAngle / TryMove число
            if (input != null && !input.IsDisposed)
            {
                n = input.SideCount();          
                if (input.TryScale(out typed))  
                {
                    drawScale = typed;         
                    ownScale = false;          
                }
                if (input.TryAngle(out typed))  
                {
                    drawAngle = typed;
                    ownAngle = false;           
                }
                if (input.TryMove(out typed))   
                    dx = typed;                 
            }
            if (ownScale)
            {
                scale += 0.01f * scaleZnak;       
                if (scale < 0.6f || scale > 1.4f) 
                    scaleZnak = -scaleZnak;
                drawScale = scale;
            }
            if (ownAngle)
            {
                angle += 2f;          
                if (angle >= 360f)     
                    angle -= 360f;
                drawAngle = angle;
            }

            centre.X += dx * znak;                        // задание: сдвиг центра
            if ((centre.X < -1f) || (centre.X > 1f))      // задание: края −1 и 1. 
                znak = -znak;                             // задание: разворот
            centre.Y = fun(centre.X);                     // задание: высота с кривой
            centre.Z = 4f;                                // та же плоскость, что у квадрата
            float radius = 0.3f;                          
            Color c = Color.Yellow;                      
            Vector3[] clr = new Vector3[1];               
            clr[0] = new Vector3(c.R / 255f, c.G / 255f, c.B / 255f); 

           
            Vector3 pivot = new Vector3(centre.X + pivotShift.X, centre.Y + pivotShift.Y, centre.Z);
            // Запомнить камеру
            GL.PushMatrix();
            GL.Translate(pivot);                                
            GL.Rotate(drawAngle, 0.0f, 0.0f, 1.0f);             
            GL.Translate(-pivot.X, -pivot.Y, -pivot.Z);         
            GL.Translate(centre);                               
            GL.Scale(drawScale, drawScale, 1.0f);               
            GL.Translate(-centre.X, -centre.Y, -centre.Z);      
            draw_polygon(centre, radius, clr, n, BeginMode.Polygon); 
            GL.PopMatrix();

            // Белая точка
            if (pivotShift.X != 0f || pivotShift.Y != 0f)
            {
                Vector3[] pivotClr = new Vector3[1];
                pivotClr[0] = new Vector3(1f, 1f, 1f);
                draw_polygon(pivot, 0.04f, pivotClr, 12, BeginMode.Polygon);
            }

            SwapBuffers(); 
        }

        
        float fun(float x)
        {
            return x * x; 
        }

        void draw_tre(Vector3[] p, Vector3[] clr, int n, BeginMode bm)
        {
            GL.Begin(bm); 
            for (int i = 0; i < n; i++) 
            {
                GL.Color3(clr[i]); 
                GL.Vertex3(p[i]);  
            }
            GL.End(); 
        }

       
        void draw_polygon(Vector3 centre, float radius, Vector3[] clr, int n, BeginMode bm)
        {
            Vector3[] p = new Vector3[n];     
            Vector3[] colors = new Vector3[n]; 
            double step = 2.0 * Math.PI / n;  

            for (int i = 0; i < n; i++)
            {
                double a = step * i + Math.PI / 2.0; 
                p[i] = new Vector3(
                    centre.X + radius * (float)Math.Cos(a), 
                    centre.Y + radius * (float)Math.Sin(a), 
                    centre.Z);                              

                if (clr.Length == 1)
                    colors[i] = clr[0];           
                else
                    colors[i] = clr[i % clr.Length]; 
            }

            draw_tre(p, colors, n, bm); 
        }

       
        void DrawTriangle(float x, float y)
        {
            int n = 3; 
            Vector3[] clr = new Vector3[n];          
            clr[0] = new Vector3(1.0f, 1.0f, 0.0f);
            clr[1] = new Vector3(1.0f, 0.0f, 0.0f); 
            clr[2] = new Vector3(0.2f, 0.9f, 1.0f); 

            Vector3[] p = new Vector3[n];
            float z = 4.0f;             
            float s = 0.28f;              
            p[0] = new Vector3(x - s, y - s, z); 
            p[1] = new Vector3(x + s, y - s, z);
            p[2] = new Vector3(x, y + s, z);     
           
            draw_tre(p, clr, n, BeginMode.Triangles);
        }

        
        void DrawSquare(float x, float y)
        {
            int n = 4; 
            Vector3[] clr = new Vector3[n];
            clr[0] = new Vector3(1.0f, 1.0f, 0.0f); 
            clr[1] = new Vector3(1.0f, 0.0f, 0.0f); 
            clr[2] = new Vector3(0.2f, 0.9f, 1.0f); 
            clr[3] = new Vector3(0.2f, 1.0f, 0.2f); 

            Vector3[] p = new Vector3[n];
            float z = 4.0f;
            float s = 0.28f; 
            p[0] = new Vector3(x - s, y - s, z); 
            p[1] = new Vector3(x + s, y - s, z);
            p[2] = new Vector3(x + s, y + s, z); 
            p[3] = new Vector3(x - s, y + s, z); 
            draw_tre(p, clr, n, BeginMode.LineLoop); 
        }

       
        void DrawRegular(Vector3 centre)
        {
            Vector3[] clr = new Vector3[5];            
            clr[0] = new Vector3(0.2f, 0.9f, 0.2f);      
            clr[1] = new Vector3(0.0f, 0.6f, 0.2f);
            clr[2] = new Vector3(0.5f, 1.0f, 0.5f);
            clr[3] = new Vector3(0.1f, 0.5f, 0.1f);
            clr[4] = new Vector3(0.6f, 0.9f, 0.2f);
            draw_polygon(centre, 0.32f, clr, 5, BeginMode.Polygon); 
        }
    }


    class PolygonInput : Form
    {
        TextBox txtSides = new TextBox();
        TextBox txtScale = new TextBox();
        TextBox txtAngle = new TextBox(); 
        TextBox txtMove = new TextBox(); 

        public PolygonInput()
        {
            Text = "Движущийся многоугольник";             
            FormBorderStyle = FormBorderStyle.FixedToolWindow; 
            ClientSize = new Size(280, 140);              
            StartPosition = FormStartPosition.Manual;      

            AddRow("N", txtSides, "50", 12);         
            AddRow("Масштаб", txtScale, "1", 44);    
            AddRow("Поворот", txtAngle, "0", 76);    
            AddRow("Движение", txtMove, "0,1", 108);
        }

        void AddRow(string caption, TextBox box, string text, int y)
        {
            Label label = new Label();
            label.AutoSize = true;                 
            label.Location = new Point(12, y + 4); 
            label.Text = caption;
            box.Location = new Point(110, y);      
            box.Size = new Size(150, 23);
            box.Text = text;                      
            Controls.Add(label);
            Controls.Add(box);
        }

        public int SideCount()
        {
            int n;
            if (!int.TryParse(txtSides.Text.Trim(), out n) || n < 3)
                return 50;                                           
            if (n > 50)                                              
                return 50;
            return n;
        }

        
        public bool TryScale(out float value)
        {
            return TryFloat(txtScale, out value) && value > 0f;
        }

        public bool TryAngle(out float value)
        {
            return TryFloat(txtAngle, out value);
        }

        public bool TryMove(out float value)
        {
            return TryFloat(txtMove, out value);
        }

        static bool TryFloat(TextBox box, out float value)
        {
            string text = box.Text.Trim().Replace('.', ','); 
            if (float.TryParse(text, out value))
                return true;
            text = box.Text.Trim().Replace(',', '.');        
            return float.TryParse(text, System.Globalization.NumberStyles.Float,
                System.Globalization.CultureInfo.InvariantCulture, out value);
        }
    }
}
