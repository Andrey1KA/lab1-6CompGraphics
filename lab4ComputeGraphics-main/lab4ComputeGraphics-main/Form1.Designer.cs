using System.Drawing;
using System.Windows.Forms;
using OpenTK;

namespace KompGraficks4
{
    // Вторая половина класса Form1. Здесь нет расчёта фрактала.
    // Здесь собрано то, что видно до нажатия «Перерисовать»:
    // подписи, поля и кнопка перерисовки, область OpenGL.
    // Нажатие кнопки связано строкой Click += с методом из Form1.cs.
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.groupBoxParams = new System.Windows.Forms.GroupBox();
            this.labelWidth = new System.Windows.Forms.Label();
            this.txtWidth = new System.Windows.Forms.TextBox();
            this.labelColor = new System.Windows.Forms.Label();
            this.txtColor = new System.Windows.Forms.TextBox();
            this.labelTime = new System.Windows.Forms.Label();
            this.txtTime = new System.Windows.Forms.TextBox();
            this.btnRedraw = new System.Windows.Forms.Button();
            this.gl = new GLControl();
            this.groupBoxParams.SuspendLayout();
            this.SuspendLayout();
            //
            // groupBoxParams
            //
            this.groupBoxParams.Controls.Add(this.btnRedraw);
            this.groupBoxParams.Controls.Add(this.txtTime);
            this.groupBoxParams.Controls.Add(this.labelTime);
            this.groupBoxParams.Controls.Add(this.txtColor);
            this.groupBoxParams.Controls.Add(this.labelColor);
            this.groupBoxParams.Controls.Add(this.txtWidth);
            this.groupBoxParams.Controls.Add(this.labelWidth);
            this.groupBoxParams.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBoxParams.Location = new System.Drawing.Point(0, 0);
            this.groupBoxParams.Name = "groupBoxParams";
            this.groupBoxParams.Size = new System.Drawing.Size(960, 72);
            this.groupBoxParams.TabIndex = 0;
            this.groupBoxParams.Text = "Параметры";
            //
            // labelWidth
            //
            this.labelWidth.AutoSize = true;
            this.labelWidth.Location = new System.Drawing.Point(16, 32);
            this.labelWidth.Name = "labelWidth";
            this.labelWidth.Size = new System.Drawing.Size(53, 13);
            this.labelWidth.Text = "толщина";
            // Поле «толщина». Текст "2" — бывший GL.LineWidth(2), в пикселях.
            //
            // txtWidth
            //
            this.txtWidth.Location = new System.Drawing.Point(80, 28);
            this.txtWidth.Name = "txtWidth";
            this.txtWidth.Size = new System.Drawing.Size(52, 20);
            this.txtWidth.TabIndex = 1;
            this.txtWidth.Text = "2";
            //
            // labelColor
            //
            this.labelColor.AutoSize = true;
            this.labelColor.Location = new System.Drawing.Point(148, 32);
            this.labelColor.Name = "labelColor";
            this.labelColor.Size = new System.Drawing.Size(32, 13);
            this.labelColor.Text = "цвет";
            // Поле «цвет». Текст "Black" — бывший GL.Color3(0, 0, 0).
            // Имя как у Color: Black, Red, Blue, Green.
            //
            // txtColor
            //
            this.txtColor.Location = new System.Drawing.Point(188, 28);
            this.txtColor.Name = "txtColor";
            this.txtColor.Size = new System.Drawing.Size(110, 20);
            this.txtColor.TabIndex = 2;
            this.txtColor.Text = "Black";
            //
            // labelTime
            //
            this.labelTime.AutoSize = true;
            this.labelTime.Location = new System.Drawing.Point(314, 32);
            this.labelTime.Name = "labelTime";
            this.labelTime.Size = new System.Drawing.Size(52, 13);
            this.labelTime.Text = "время, с";
            // Поле «время». Текст "5" — за сколько секунд перо проходит весь контур.
            //
            // txtTime
            //
            this.txtTime.Location = new System.Drawing.Point(378, 28);
            this.txtTime.Name = "txtTime";
            this.txtTime.Size = new System.Drawing.Size(52, 20);
            this.txtTime.TabIndex = 3;
            this.txtTime.Text = "5";
            //
            // btnRedraw
            //
            this.btnRedraw.Location = new System.Drawing.Point(448, 24);
            this.btnRedraw.Name = "btnRedraw";
            this.btnRedraw.Size = new System.Drawing.Size(140, 28);
            this.btnRedraw.TabIndex = 4;
            this.btnRedraw.Text = "Перерисовать";
            this.btnRedraw.UseVisualStyleBackColor = true;
            // Click вызывает Redraw из Form1.cs: читает поля и запускает перо с начала.
            this.btnRedraw.Click += new System.EventHandler(this.Redraw);
            // Область OpenGL. Контур рисуется здесь, поля сверху его не закрывают.
            //
            // gl
            //
            this.gl.BackColor = System.Drawing.Color.White;
            this.gl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gl.Location = new System.Drawing.Point(0, 72);
            this.gl.Name = "gl";
            this.gl.Size = new System.Drawing.Size(960, 648);
            this.gl.TabIndex = 1;
            this.gl.Load += new System.EventHandler(this.GlLoad);
            this.gl.Resize += new System.EventHandler(this.GlResize);
            this.gl.Paint += new System.Windows.Forms.PaintEventHandler(this.GlPaint);
            //
            // Form1
            //
            this.AcceptButton = this.btnRedraw;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(960, 720);
            this.Controls.Add(this.gl);
            this.Controls.Add(this.groupBoxParams);
            this.KeyPreview = true;
            this.MinimumSize = new System.Drawing.Size(760, 520);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Лабораторная 4";
            this.groupBoxParams.ResumeLayout(false);
            this.groupBoxParams.PerformLayout();
            this.ResumeLayout(false);
        }

        private GroupBox groupBoxParams;
        private Label labelWidth;
        private TextBox txtWidth;
        private Label labelColor;
        private TextBox txtColor;
        private Label labelTime;
        private TextBox txtTime;
        private Button btnRedraw;
        private GLControl gl;
    }
}
