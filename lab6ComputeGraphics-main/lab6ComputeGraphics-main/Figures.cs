using System;                      
using System.Drawing;              
using OpenTK;                      
using OpenTK.Graphics.OpenGL;      

namespace KompGraficks6
{
    static class Figures
    {
      
        public static void draw_paral(Vector3 start, float lx, float ly, float lz, float angle, Color clr, BeginMode bm)
        {
            GL.PushMatrix();                         // запомнить матрицу, чтобы сдвиг не остался следующей фигуре
            Place(start, angle);                    
            Vector3 p0 = new Vector3(0, 0, 0);     
            Vector3 p1 = new Vector3(lx, 0, 0);    
            Vector3 p2 = new Vector3(lx, ly, 0);   
            Vector3 p3 = new Vector3(0, ly, 0);     
            Vector3 p4 = new Vector3(0, 0, lz);     
            Vector3 p5 = new Vector3(lx, 0, lz);    
            Vector3 p6 = new Vector3(lx, ly, lz);  
            Vector3 p7 = new Vector3(0, ly, lz);   
            Face(bm, clr, 0.55f, p0, p1, p2, p3);  
            Face(bm, clr, 1.00f, p4, p7, p6, p5);   
            Face(bm, clr, 0.75f, p0, p4, p5, p1);   
            Face(bm, clr, 0.90f, p3, p2, p6, p7);   
            Face(bm, clr, 0.65f, p0, p3, p7, p4);  
            Face(bm, clr, 0.80f, p1, p5, p6, p2);  
            GL.PopMatrix();                         // вернуть матрицу как была до этой фигуры
        }

        // Четырехугольная пирамида. Вершина над центром основания.
        public static void draw_pyramid(Vector3 start, float lx, float ly, float height, float angle, Color clr, BeginMode bm)
        {
            GL.PushMatrix();                         
            Place(start, angle);                    
            Vector3 a = new Vector3(0, 0, 0);       
            Vector3 b = new Vector3(lx, 0, 0);      
            Vector3 c = new Vector3(lx, ly, 0);     
            Vector3 d = new Vector3(0, ly, 0);      
            Vector3 top = new Vector3(lx / 2.0f, ly / 2.0f, height); // середина основания, поднятая на height
            Face(bm, clr, 0.55f, a, b, c, d);      
            Face(bm, clr, 1.00f, a, b, top);       
            Face(bm, clr, 0.80f, b, c, top);        
            Face(bm, clr, 0.70f, c, d, top);        
            Face(bm, clr, 0.90f, d, a, top);        
            GL.PopMatrix();                        
        }

        // Трапеция (низ больше верха). Усеченная пирамида: низ lx на ly, верх lx2 на ly2, верх по центру низа.
        public static void draw_trap(Vector3 start, float lx, float ly, float lx2, float ly2, float height, float angle, Color clr, BeginMode bm)
        {
            GL.PushMatrix();
            Place(start, angle);
            Vector3 a = new Vector3(0, 0, 0);       
            Vector3 b = new Vector3(lx, 0, 0);
            Vector3 c = new Vector3(lx, ly, 0);
            Vector3 d = new Vector3(0, ly, 0);
            float ox = (lx - lx2) / 2.0f;          // насколько верх уже низа по X. Делим на 2, чтобы отступ был с обеих сторон
            float oy = (ly - ly2) / 2.0f;          
            Vector3 e = new Vector3(ox, oy, height);                 
            Vector3 f = new Vector3(ox + lx2, oy, height);           
            Vector3 g = new Vector3(ox + lx2, oy + ly2, height);     
            Vector3 h = new Vector3(ox, oy + ly2, height);           
            Face(bm, clr, 0.55f, a, b, c, d);       
            Face(bm, clr, 1.00f, e, h, g, f);       
            Face(bm, clr, 0.85f, a, b, f, e);       
            Face(bm, clr, 0.70f, b, c, g, f);      
            Face(bm, clr, 0.78f, c, d, h, g);       
            Face(bm, clr, 0.92f, d, a, e, h);       
            GL.PopMatrix();
        }

        // Правильный треугольный многогранник. size задаёт размер, s — половина ребра в этой расстановке.
        public static void draw_tetra(Vector3 start, float size, float angle, Color clr, BeginMode bm)
        {
            GL.PushMatrix();
            Place(start, angle);
            float s = size / (float)Math.Sqrt(2.0); // общий множитель. При таком s расстояние между любыми двумя вершинами одно
            Vector3 a = new Vector3(s, s, s + s);   // знаки координат чередуются. +s по Z поднимает фигуру, низ оказывается на z = 0
            Vector3 b = new Vector3(s, -s, -s + s); 
            Vector3 c = new Vector3(-s, s, -s + s); 
            Vector3 d = new Vector3(-s, -s, s + s); 
            Face(bm, clr, 1.00f, a, b, c);          
            Face(bm, clr, 0.75f, a, d, b);          
            Face(bm, clr, 0.60f, a, c, d);
            Face(bm, clr, 0.85f, b, d, c);          
            GL.PopMatrix();
        }

        // Пирамида N-угольная. В основании шестиугольник (на сцене).
        public static void draw_pyr_n(Vector3 start, float radius, float height, int n, float angle, Color clr, BeginMode bm)
        {
            GL.PushMatrix();
            Place(start, angle);
            Vector3[] bottom = Ring(radius, 0.0f, n);       // n точек на окружности радиуса radius, высота 0
            Vector3 top = new Vector3(0.0f, 0.0f, height);  // одна вершина над центром кольца
            for (int i = 0; i < n; i++)                     
            {
                int j = (i + 1) % n;                         // % n заворачивает последнюю сторону к точке 0
                float shade = 0.55f + 0.45f * (float)Math.Abs(Math.Cos(2.0 * Math.PI * i / n)); 
                Face(bm, clr, shade, bottom[i], bottom[j], top); 
            }
            Face(bm, clr, 0.50f, bottom);                    
            GL.PopMatrix();
        }

        // Цилиндр, круглый. Радиусы могут отличаться: тогда стенка сужается.
        public static void draw_cyl(Vector3 start, float rBottom, float rTop, float height, int n, float angle, Color clr, BeginMode bm)
        {
            GL.PushMatrix();
            Place(start, angle);
            Vector3[] bottom = Ring(rBottom, 0.0f, n);      
            Vector3[] top = Ring(rTop, height, n);          
            for (int i = 0; i < n; i++)
            {
                int j = (i + 1) % n;                        
                float shade = 0.55f + 0.45f * (float)Math.Abs(Math.Cos(2.0 * Math.PI * i / n));
                Face(bm, clr, shade, bottom[i], bottom[j], top[j], top[i]); 
            }
            Face(bm, clr, 0.50f, bottom);                   
            Face(bm, clr, 1.00f, Reverse(top));            
            GL.PopMatrix();
        }

        // Конус. Верх сходится в одну точку.
        public static void draw_cone(Vector3 start, float radius, float height, int n, float angle, Color clr, BeginMode bm)
        {
            GL.PushMatrix();
            Place(start, angle);
            Vector3[] bottom = Ring(radius, 0.0f, n);       
            Vector3 apex = new Vector3(0.0f, 0.0f, height); // единственная верхняя точка, не кольцо
            for (int i = 0; i < n; i++)
            {
                int j = (i + 1) % n;
                float shade = 0.55f + 0.45f * (float)Math.Abs(Math.Cos(2.0 * Math.PI * i / n));
                Face(bm, clr, shade, bottom[i], bottom[j], apex); 
            }
            Face(bm, clr, 0.50f, bottom);                   
            GL.PopMatrix();
        }

        // Аппроксимация шаром из четырехугольников. nu — дольки по долготе, nv — пояса по широте.
        public static void draw_sphere(Vector3 start, float radius, int nu, int nv, float angle, Color clr, BeginMode bm)
        {
            GL.PushMatrix();
            Place(start, angle);                           // start здесь центр сферы, не угол основания
            for (int i = 0; i < nu; i++)                    // i — номер дольки. Долек nu, полный круг 2π
            {
                float u0 = (float)(2.0 * Math.PI * i / nu); // левый меридиан клетки, радианы
                float u1 = (float)(2.0 * Math.PI * (i + 1) / nu); // правый меридиан, на шаг дальше
                for (int j = 0; j < nv; j++)                // j — номер пояса снизу вверх
                {
                    float v0 = (float)(-Math.PI / 2.0 + Math.PI * j / nv); // −π/2 это южный полюс
                    float v1 = (float)(-Math.PI / 2.0 + Math.PI * (j + 1) / nv); // следующий пояс, у последнего j это северный полюс
                    float shade = 0.45f + 0.55f * (float)((j + 0.5) / nv); 
                    Face(bm, clr, shade,
                        SpherePoint(radius, u0, v0),       
                        SpherePoint(radius, u1, v0),       
                        SpherePoint(radius, u1, v1),      
                        SpherePoint(radius, u0, v1));      
                }
            }
            GL.PopMatrix();
        }

        // Тор (бублик). major — радиус дырки до середины трубки, minor — толщина трубки.
        public static void draw_tor(Vector3 start, float major, float minor, int nu, int nv, float angle, Color clr, BeginMode bm)
        {
            GL.PushMatrix();
            Place(start, angle);
            for (int i = 0; i < nu; i++)                    // шаг по большому кольцу, вокруг дырки
            {
                float u0 = (float)(2.0 * Math.PI * i / nu); // начало сектора большого круга
                float u1 = (float)(2.0 * Math.PI * (i + 1) / nu); // конец сектора. Последний смыкается с первым
                for (int j = 0; j < nv; j++)                // шаг вокруг трубки
                {
                    float v0 = (float)(2.0 * Math.PI * j / nv);
                    float v1 = (float)(2.0 * Math.PI * (j + 1) / nv);
                    float shade = 0.45f + 0.55f * (float)Math.Abs(Math.Cos(v0));
                    Face(bm, clr, shade,
                        TorusPoint(major, minor, u0, v0),  // четыре сочетания двух углов дают одну клетку сетки
                        TorusPoint(major, minor, u1, v0),
                        TorusPoint(major, minor, u1, v1),
                        TorusPoint(major, minor, u0, v1));
                }
            }
            GL.PopMatrix();
        }

        // Спираль (пружина): та же трубка, что у тора, но виток поднимается по Z и не замыкается.
        // pitch — подъём на один радиан, turns — число витков.
        public static void draw_spiral(Vector3 start, float major, float minor, float pitch, float turns, int nu, int nv, float angle, Color clr, BeginMode bm)
        {
            GL.PushMatrix();
            Place(start, angle);
            float length = turns * (float)(2.0 * Math.PI); // один виток = 2π радиан, turns витков дают весь путь угла u
            for (int i = 0; i < nu; i++)                    // nu кусков вдоль витков. Чем больше nu, тем глаже пружина
            {
                float u0 = length * i / nu;                 // угол в начале куска. От 0, не замыкается на круг
                float u1 = length * (i + 1) / nu;           // угол в конце куска
                for (int j = 0; j < nv; j++)                // nv кусков вокруг трубки, как у тора
                {
                    float v0 = (float)(2.0 * Math.PI * j / nv);
                    float v1 = (float)(2.0 * Math.PI * (j + 1) / nv);
                    float shade = 0.45f + 0.55f * (float)Math.Abs(Math.Cos(v0));
                    Face(bm, clr, shade,
                        SpiralPoint(major, minor, pitch, u0, v0), // pitch поднимает этот кусок выше предыдущего
                        SpiralPoint(major, minor, pitch, u1, v0),
                        SpiralPoint(major, minor, pitch, u1, v1),
                        SpiralPoint(major, minor, pitch, u0, v1));
                }
            }
            GL.PopMatrix();
        }

        public static double turn;               
        public static int turnAxis;              // 0 = X, 1 = Y, 2 = Z
        public static float scale = 1.0f;        

        static void Place(Vector3 start, float angle)
        {
            GL.Translate(start);                 // сдвинуть начало координат в точку фигуры
            GL.Rotate(angle, 0.0f, 0.0f, 1.0f);
            if (turnAxis == 0)
            {
                GL.Rotate(turn, 1.0f, 0.0f, 0.0f);
            }
            else if (turnAxis == 1)
            {
                GL.Rotate(turn, 0.0f, 1.0f, 0.0f);
            }
            else
            {
                GL.Rotate(turn, 0.0f, 0.0f, 1.0f);
            }
            GL.Scale(scale, scale, scale);       
        }

        static void Face(BeginMode bm, Color clr, float shade, params Vector3[] p)
        {
            if (bm == BeginMode.LineLoop)        
            {
                GL.Color3(clr.R / 255.0f, clr.G / 255.0f, clr.B / 255.0f); 
            }
            else                                
            {
                GL.Color3(
                    Math.Min(1.0f, clr.R / 255.0f * shade), 
                    Math.Min(1.0f, clr.G / 255.0f * shade),
                    Math.Min(1.0f, clr.B / 255.0f * shade));
            }
            GL.Begin(bm);                        
            for (int i = 0; i < p.Length; i++)   
            {
                GL.Vertex3(p[i]);                
            }
            GL.End();                           
        }

        // Правильный n-угольник в плоскости z = const. Это замена окружности.
        static Vector3[] Ring(float radius, float z, int n)
        {
            Vector3[] p = new Vector3[n];        
            for (int i = 0; i < n; i++)
            {
                double a = 2.0 * Math.PI * i / n; // равномерный шаг по кругу. При i = 0 угол 0, при i = n был бы полный оборот
                p[i] = new Vector3(radius * (float)Math.Cos(a), radius * (float)Math.Sin(a), z); 
            }
            return p;                            
        }

        // Обратный порядок вершин. для крышки цилиндра.
        static Vector3[] Reverse(Vector3[] p)
        {
            Vector3[] r = new Vector3[p.Length]; 
            for (int i = 0; i < p.Length; i++)
            {
                r[i] = p[p.Length - 1 - i];      
            }
            return r;
        }

        // Точка сферы. u — долгота, v — широта.
        static Vector3 SpherePoint(float radius, float u, float v)
        {
            float c = (float)Math.Cos(v);        // радиус параллели на этой широте
            return new Vector3(
                radius * (float)Math.Cos(u) * c,
                radius * (float)Math.Sin(u) * c,
                radius * (float)Math.Sin(v));    
        }

        // Точка тора. u по большому кругу, v по трубке.
        static Vector3 TorusPoint(float major, float minor, float u, float v)
        {
            float ring = major + minor * (float)Math.Cos(v); // major до середины трубки, cos(v) выносит точку к наружному или внутреннему краю
            return new Vector3(
                ring * (float)Math.Cos(u),       
                ring * (float)Math.Sin(u),      
                minor * (float)Math.Sin(v));    
        }

        // Точка пружины. От тора отличается только z: виток поднимается на pitch * u.
        static Vector3 SpiralPoint(float major, float minor, float pitch, float u, float v)
        {
            float ring = major + minor * (float)Math.Cos(v); // сечение трубки такое же, как у тора
            return new Vector3(
                ring * (float)Math.Cos(u),       
                ring * (float)Math.Sin(u),
                pitch * u + minor * (float)Math.Sin(v)); 
        }
    }
}
