using System;                      
using System.Drawing;             
using System.Windows.Forms;        
using OpenTK;                      
using OpenTK.Graphics.OpenGL;      

namespace KompGraficks6
{
    public partial class Form1 : Form
    {
        struct One
        {
            public double angle;   
            public double speed;    
            public float scale;     
            public int axis;        // 0 = X, 1 = Y, 2 = Z
            public bool run;        
        }

        bool loaded = false;        
        bool filling = false;       
        bool regim = false;         // Polygon/LineLoop
        bool hasBase = false;      
        bool sceneRun = false;      
        double spin = 0;            
        Matrix4 baseMatrix;         
        Timer timer = new Timer();  
        One[] fig = new One[11];    

        public Form1()
        {
            InitializeComponent();           
            timer.Interval = 16;            
            timer.Tick += timer_Tick;       
            for (int i = 0; i < fig.Length; i++) 
            {
                fig[i].speed = 30;           
                fig[i].scale = 1;            
               
            }
        }

        // Методичка, п. 9: обработчик загрузки формы.
        private void Form1_Load(object sender, EventArgs e)
        {
            loaded = true;                      
            SetupViewport(glControl1);          
            comboBox1.SelectedIndex = 0;        
            comboFig.SelectedIndex = 0;         
            glControl1.MakeCurrent();           
            MakeBaseMatrix();                   
            glControl1.Invalidate();            
        }

       
        void MakeBaseMatrix()
        {

            Matrix4 look = Matrix4.LookAt(
                new Vector3((float)numericEyeX.Value, (float)numericEyeY.Value, (float)numericEyeZ.Value), // где стоит глаз
                new Vector3(0, 0, 0),            // куда смотрит: в начало координат, центр сцены
                new Vector3(0, 0, 1));           // какой вектор считать «вверх». (0,0,1) — это ось Z
            GL.MatrixMode(MatrixMode.Modelview);  
            GL.LoadMatrix(ref look);               
            float angle = (float)numericStart.Value; 
            GL.Rotate(angle, 0.0f, 0.0f, 1.0f);   
            GL.GetFloat(GetPName.ModelviewMatrix, out baseMatrix); 
            hasBase = true;                        
        }

        // Методичка, п. 9: SetupViewport, перспектива на весь GLControl.
        private void SetupViewport(GLControl glControl)
        {
            float aspectRatio = (float)glControl.Width / (float)glControl.Height;
            GL.Viewport(0, 0, glControl.Width, glControl.Height); 
            GL.MatrixMode(MatrixMode.Projection); 
            GL.LoadIdentity();                   
            Matrix4 perspective = Matrix4.CreatePerspectiveFieldOfView(
                MathHelper.PiOver4,             
                aspectRatio,
                1f,                             
                5000000000f);                   
            GL.MultMatrix(ref perspective);      
            GL.MatrixMode(MatrixMode.Modelview); 
            GL.LoadIdentity();                  
        }

        // Методичка, п. 10: кадр GLControl.
        private void glControl1_Paint(object sender, PaintEventArgs e)
        {
            if (!loaded)                         
            {
                return;
            }
            glControl1.MakeCurrent();           
            GL.ClearColor(1.0f, 1.0f, 1.0f, 1.0f);
            GL.Enable(EnableCap.DepthTest);      
            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit); 

            if (!hasBase)                        
            {
                MakeBaseMatrix();              
            }
            GL.MatrixMode(MatrixMode.Modelview);
            GL.LoadMatrix(ref baseMatrix);      
            switch (comboBox1.Text)              
            {
                case "X": GL.Rotate(spin, 1, 0, 0); break;
                case "Y": GL.Rotate(spin, 0, 1, 0); break; 
                case "Z": GL.Rotate(spin, 0, 0, 1); break;
            }

            Vector3 clr1 = new Vector3(0.75f, 0.55f, 0.0f);
            Vector3 clr2 = new Vector3(0.75f, 0.1f, 0.1f);  
            Vector3 clr3 = new Vector3(0.05f, 0.45f, 0.7f); 
            GL.Begin(BeginMode.Lines);           
            GL.Color3(clr1);                     
            GL.Vertex3(-300.0f, 0.0f, 0.0f);     
            GL.Vertex3(300.0f, 0.0f, 0.0f);      
            GL.End();                            
            GL.Begin(BeginMode.Lines);          
            GL.Color3(clr2);                     
            GL.Vertex3(0.0f, -300.0f, 0.0f);    
            GL.Vertex3(0.0f, 300.0f, 0.0f);      
            GL.End();
            GL.Begin(BeginMode.Lines);
            GL.Color3(clr3);
            GL.Vertex3(0.0f, 0.0f, -300f);       
            GL.Vertex3(0.0f, 0.0f, 300.0f);     
            GL.End();

            BeginMode bm;                        
            if (regim)                           
            {
                bm = BeginMode.LineLoop;         
            }
            else
            {
                bm = BeginMode.Polygon;          
            }
            DrawFigures(bm);                     
            glControl1.SwapBuffers();            
        }

        // Методичка, п. 10: при изменении размера заново вызвать SetupViewport.
        private void glControl1_Resize(object sender, EventArgs e)
        {
            if (!loaded)                         
            {
                return;
            }
            SetupViewport(glControl1);           
        }

       
        private void button1_Click(object sender, EventArgs e)
        {
            sceneRun = !sceneRun;                              
            button1.Text = sceneRun ? "Стоп" : "Запустить";   
            SyncTimer();                                       
        }

        
        private void timer_Tick(object sender, EventArgs e)
        {
            double dt = timer.Interval / 1000.0;               
            if (sceneRun)                                     
            {
                spin += (double)numericUpDown1.Value * dt;     
            }
            for (int i = 0; i < fig.Length; i++)               
            {
                if (fig[i].run)                               
                {
                    fig[i].angle += fig[i].speed * dt;         
                }
            }
            glControl1.Invalidate();                          
        }

        void SyncTimer()
        {
            bool any = sceneRun;                 
            for (int i = 0; i < fig.Length; i++)
            {
                if (fig[i].run)                 
                {
                    any = true;                  
                }
            }
            if (any)                            
            {
                if (!timer.Enabled)              
                {
                    timer.Start();               
                }
            }
            else                                 
            {
                timer.Stop();                    
            }
        }

        // Методичка, п. 12: кнопка «Angle=0», обнулить угол сцены. Взгляд и фигуры не трогает.
        private void button2_Click(object sender, EventArgs e)
        {
            spin = 0;                            
            glControl1.Invalidate();             
        }

        // Изменили «Взгляд» или начальный «Угол»: пересобрать базовую матрицу.
        private void View_ValueChanged(object sender, EventArgs e)
        {
            if (!loaded)                        
            {
                return;
            }
            glControl1.MakeCurrent();            
            MakeBaseMatrix();                    
            glControl1.Invalidate();             
        }

        private void comboFig_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!loaded || filling || comboFig.SelectedIndex < 0)
            {
                return;                          
            }
            ShowFig();                           
        }

        void ShowFig()
        {
            filling = true;                                          
            int i = comboFig.SelectedIndex;                         
            comboFigAxis.SelectedIndex = fig[i].axis;                
            numericFig.Value = (decimal)fig[i].speed;                
            numericScale.Value = (decimal)fig[i].scale;              
            buttonFig.Text = fig[i].run ? "Стоп" : "Запустить";      
            filling = false;                                         
        }

        private void comboFigAxis_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!loaded || filling || comboFig.SelectedIndex < 0)
            {
                return;
            }
            fig[comboFig.SelectedIndex].axis = comboFigAxis.SelectedIndex; 
            glControl1.Invalidate();             
        }

        private void numericFig_ValueChanged(object sender, EventArgs e)
        {
            if (!loaded || filling || comboFig.SelectedIndex < 0)
            {
                return;
            }
            fig[comboFig.SelectedIndex].speed = (double)numericFig.Value; 
        }

        private void numericScale_ValueChanged(object sender, EventArgs e)
        {
            if (!loaded || filling || comboFig.SelectedIndex < 0)
            {
                return;
            }
            fig[comboFig.SelectedIndex].scale = (float)numericScale.Value;
            glControl1.Invalidate();            
        }

        private void buttonFig_Click(object sender, EventArgs e)
        {
            int i = comboFig.SelectedIndex;      
            if (i < 0)
            {
                return;                          
            }
            fig[i].run = !fig[i].run;            
            fig[i].axis = comboFigAxis.SelectedIndex; 
            fig[i].speed = (double)numericFig.Value;  
            buttonFig.Text = fig[i].run ? "Стоп" : "Запустить";
            SyncTimer();                        
        }

        private void buttonFig0_Click(object sender, EventArgs e)
        {
            int i = comboFig.SelectedIndex;
            if (i < 0)
            {
                return;
            }
            fig[i].angle = 0;                    
            glControl1.Invalidate();            
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            regim = checkBox1.Checked;           
            glControl1.Invalidate();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!loaded)
            {
                return;                          
            }
            glControl1.Invalidate();            
        }

       
       
        void At(int i)
        {
            Figures.turn = fig[i].angle;         
            Figures.turnAxis = fig[i].axis;      
            Figures.scale = fig[i].scale;        
        }

        // Расстановка тел. Ось Z вверх. Числа в вызове — то, что меняют вручную.
        // Параллелепипед: точка (x,y,z), длины lx, ly, lz, начальный угол вокруг Z, цвет, режим.
        // Пирамида и усечённая: вместо lz у пирамиды высота, у усечённой ещё верхние lx2, ly2.
        // Круглые: точка центра основания, радиусы, высота, число сторон, угол, цвет, режим.
        void DrawFigures(BeginMode bm)
        {
            At(0); // куб
            Figures.draw_paral(new Vector3(-150, 20, 0), 45, 45, 45, 20, Color.FromArgb(190, 70, 40), bm);
            At(1); // параллелепипед
            Figures.draw_paral(new Vector3(-80, 25, 0), 60, 35, 32, 0, Color.FromArgb(180, 100, 20), bm);
            At(2); // пирамида
            Figures.draw_pyramid(new Vector3(5, 20, 0), 50, 50, 62, 15, Color.FromArgb(170, 130, 20), bm);
            At(3); // усеченная пирамида
            Figures.draw_trap(new Vector3(80, 18, 0), 55, 55, 24, 24, 48, 0, Color.FromArgb(30, 130, 80), bm);
            At(4); // тетраэдр
            Figures.draw_tetra(new Vector3(-115, -40, 0), 32, 10, Color.FromArgb(20, 110, 175), bm);
            At(5); // пирамида N-угольная
            Figures.draw_pyr_n(new Vector3(-35, -35, 0), 24, 58, 6, 0, Color.FromArgb(190, 85, 65), bm);
            At(6); // цилиндр
            Figures.draw_cyl(new Vector3(45, -35, 0), 22, 11, 56, 24, 0, Color.FromArgb(60, 90, 165), bm);
            At(7); // конус
            Figures.draw_cone(new Vector3(120, -35, 0), 24, 60, 24, 0, Color.FromArgb(120, 65, 155), bm);
            At(8); // сфера
            Figures.draw_sphere(new Vector3(-70, -115, 26), 26, 16, 12, 0, Color.FromArgb(175, 55, 45), bm);
            At(9); // тор
            Figures.draw_tor(new Vector3(25, -115, 11), 28, 10, 20, 12, 18, Color.FromArgb(55, 145, 60), bm);
            At(10); // спираль
            Figures.draw_spiral(new Vector3(120, -120, 0), 18, 5, 2.6f, 3, 36, 8, 0, Color.FromArgb(150, 120, 40), bm);
        }
    }
}
