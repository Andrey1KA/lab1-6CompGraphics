using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace KompGraficks5
{
    public partial class Form1 : Form
    {
        string fname;

        string startupFile;

        Bitmap source;

        public Form1()
        {
            InitializeComponent();
        }

        public void SetStartupFile(string path)
        {
            startupFile = path;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
           
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() != DialogResult.OK)
            {
                return;
            }
            fname = openFileDialog1.FileName;
            label1.Text = fname;
            OpenImage(fname);
        }

        
        void OpenImage(string path)
        {
            try
            {
                pictureBox1.Load(path);
                source = new Bitmap(pictureBox1.Image);
                fname = path;
                label1.Text = fname;
                
                textBox_x1.Text = "0";
                textBox_y1.Text = "0";
               
                textBox_x2.Text = Math.Min(19, source.Width - 1).ToString(CultureInfo.InvariantCulture);
                textBox_y2.Text = Math.Min(19, source.Height - 1).ToString(CultureInfo.InvariantCulture);
                textBox_px.Text = "0";
                textBox_py.Text = "0";
                labelPixel.Text = "";
                dataGridView1.Columns.Clear();
                dataGridView1.Rows.Clear();
                listBox1.Items.Clear();
                ApplyEffect();
            }
            catch (Exception)
            {
                MessageBox.Show("Не удалось открыть изображение", "Внимание!");
            }
        }

        private void buttonShow_Click(object sender, EventArgs e)
        {
            ShowRange();
        }

       
        private void buttonPixel_Click(object sender, EventArgs e)
        {
            if (source == null)
            {
                MessageBox.Show("Сначала откройте файл", "Внимание!");
                return;
            }
            
            int x;
            int y;
            if (!ReadInt(textBox_px.Text, out x) || !ReadInt(textBox_py.Text, out y))
            {
                MessageBox.Show("Неверные координаты пиксела", "Внимание!");
                return;
            }

            if (x < 0 || y < 0 || x >= source.Width || y >= source.Height)
            {
                MessageBox.Show("Координаты вне изображения", "Внимание!");
                return;
            }
            Color color = source.GetPixel(x, y);
            labelPixel.Text = x.ToString(CultureInfo.InvariantCulture) + ", " + y.ToString(CultureInfo.InvariantCulture) + ": " + ColorText(color);
           
            listBox1.Items.Add(x.ToString(CultureInfo.InvariantCulture) + " " + y.ToString(CultureInfo.InvariantCulture) + ": " + ColorText(color));
        }

        private void buttonApply_Click(object sender, EventArgs e)
        {
            ApplyEffect();
        }

        private void comboEffect_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowAlgoText();
        }

        private void numericSepia_ValueChanged(object sender, EventArgs e)
        {
            ShowAlgoText();
        }

        void ShowRange()
        {
            if (source == null)
            {
                MessageBox.Show("Сначала откройте файл", "Внимание!");
                return;
            }
            int x1;
            int x2;
            int y1;
            int y2;
            if (!ReadInt(textBox_x1.Text, out x1) || !ReadInt(textBox_x2.Text, out x2) || !ReadInt(textBox_y1.Text, out y1) || !ReadInt(textBox_y2.Text, out y2))
            {
                MessageBox.Show("Неверный диапазон", "Внимание!");
                return;
            }
            
            
            if (x1 < 0 || y1 < 0 || x2 >= source.Width || y2 >= source.Height)
            {
                MessageBox.Show("Координаты вне изображения", "Внимание!");
                return;
            }

            if ((x2 - x1 + 1) > 30 || (y2 - y1 + 1) > 30)
            {
                MessageBox.Show("Диапазон слишком большой. Не больше 30 пикселей по каждой оси", "Внимание!");
                return;
            }
            dataGridView1.Columns.Clear();
            dataGridView1.Rows.Clear();
            // Столбец таблицы - X
            for (int x = x1; x <= x2; x++)
            {
                int col = dataGridView1.Columns.Add("c" + x.ToString(CultureInfo.InvariantCulture), x.ToString(CultureInfo.InvariantCulture));
              
                dataGridView1.Columns[col].Width = 120;
            }
            for (int y = y1; y <= y2; y++)
            {
                int row = dataGridView1.Rows.Add();
                dataGridView1.Rows[row].HeaderCell.Value = y.ToString(CultureInfo.InvariantCulture);
                for (int x = x1; x <= x2; x++)
                {
                    // цвет пикселя
                    Color color = source.GetPixel(x, y);
                    int bright = Brightness(color); // яркость
                    dataGridView1.Rows[row].Cells[x - x1].Value = color.R.ToString(CultureInfo.InvariantCulture) + "," + color.G.ToString(CultureInfo.InvariantCulture) + "," + color.B.ToString(CultureInfo.InvariantCulture) + " (" + bright.ToString(CultureInfo.InvariantCulture) + ")";
                }
            }
        }


        void ApplyEffect()
        {
            if (source == null)
            {
                MessageBox.Show("Сначала откройте файл", "Внимание!");
                return;
            }
            //  Копия, чтобы SetPixel не портил левое поле и source.
            Bitmap b = new Bitmap(pictureBox1.Image);
            for (int y = 0; y < b.Height; y++)
            {
                for (int x = 0; x < b.Width; x++)
                {
                    Color color = b.GetPixel(x, y);
                    b.SetPixel(x, y, EffectColor(color));
                }
            }
           Image previous = pictureBox2.Image;
            pictureBox2.Image = b;
            if (previous != null)
            {
                previous.Dispose();
            }
            ShowAlgoText();
        }

       
        Color EffectColor(Color oldColor)
        {
            // Негатив: вычитаем канал из 255. Белое становится чёрным.
            // Красный (255, 0, 0) становится голубым (0, 255, 255).
            if (comboEffect.Text == "Негатив")
            {
                int r = 255 - oldColor.R;
                int g = 255 - oldColor.G;
                int b = 255 - oldColor.B;
                Color newColor = Color.FromArgb(r, g, b);
                return newColor;
            }
            // Красный оттенок, но не заливка одним цветом.
            
            if (comboEffect.Text == "Красный")
            {
                int r = Math.Min(255, oldColor.R + (255 - oldColor.R) / 3);
                int g = oldColor.G * 2 / 3;
                int b = oldColor.B / 2;
                Color newColor = Color.FromArgb(r, g, b);
                return newColor;
            }
            
            if (comboEffect.Text == "Синий")
            {
                int r = oldColor.R / 2;
                int g = oldColor.G * 2 / 3;
                int b = Math.Min(255, oldColor.B + (255 - oldColor.B) / 3);
                Color newColor = Color.FromArgb(r, g, b);
                return newColor;
            }
            // Чёрно-белый. Сначала яркость, потом контраст вокруг середины 128
            if (comboEffect.Text == "Старое ч/б")
            {
                int v = Brightness(oldColor);
                v = (int)((v - 128) * 1.4 + 128);
                if (v < 0)
                {
                    v = 0;
                }
                if (v > 255)
                {
                    v = 255;
                }
                v = (int)(v * 0.82 + 22);
                Color newColor = Color.FromArgb(v, v, v);
                return newColor;
            }
            // Сепия: три суммы с разными весами, картинка уходит в коричнево-жёлтый.
            // Веса зелёного самые большие. Math.Min обрезает канал, если сумма вышла за 255.
            // Дальше смешивание с исходным пикселем. mix = 100 — формула целиком.
            // mix = 0 — пиксель как был. mix = 60 — 60% сепии и 40% старого цвета,
            // поэтому это не одна коричневая заливка.
            if (comboEffect.Text == "Сепия")
            {
                int r = (int)(0.393 * oldColor.R + 0.769 * oldColor.G + 0.189 * oldColor.B);
                int g = (int)(0.349 * oldColor.R + 0.686 * oldColor.G + 0.168 * oldColor.B);
                int b = (int)(0.272 * oldColor.R + 0.534 * oldColor.G + 0.131 * oldColor.B);
                r = Math.Min(255, r);
                g = Math.Min(255, g);
                b = Math.Min(255, b);
                int mix = (int)numericSepia.Value;
                r = (r * mix + oldColor.R * (100 - mix)) / 100;
                g = (g * mix + oldColor.G * (100 - mix)) / 100;
                b = (b * mix + oldColor.B * (100 - mix)) / 100;
                Color newColor = Color.FromArgb(r, g, b);
                return newColor;
            }
            return oldColor;
        }

        
        void ShowAlgoText()
        {
            bool sepia = comboEffect.Text == "Сепия";
            labelSepia.Enabled = sepia;
            numericSepia.Enabled = sepia;
            labelSepiaHint.Enabled = sepia;
            if (comboEffect.Text == "Негатив")
            {
                labelAlgo.Text = "255 - R, 255 - G, 255 - B";
            }
            else if (comboEffect.Text == "Старое ч/б")
            {
                labelAlgo.Text = "ч/б, контраст и выцветание";
            }
            else if (sepia)
            {
                labelAlgo.Text = "сепия " + numericSepia.Value.ToString() + "%";
            }
            else if (comboEffect.Text == "Синий")
            {
                labelAlgo.Text = "B сильнее, R и G слабее";
            }
            else
            {
                labelAlgo.Text = "R сильнее, G и B слабее";
            }
        }

        
        // при одном и том же числе зелёный кажется светлее
        static int Brightness(Color color)
        {
            return (int)(0.299 * color.R + 0.587 * color.G + 0.114 * color.B);
        }

    
        static string ColorText(Color color)
        {
            return color.ToString() + " яркость=" + Brightness(color).ToString(CultureInfo.InvariantCulture);
        }

        static bool ReadInt(string text, out int value)
        {
            return int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
        }
    }
}
