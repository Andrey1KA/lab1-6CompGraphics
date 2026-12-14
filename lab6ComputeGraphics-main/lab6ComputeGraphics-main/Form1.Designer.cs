namespace KompGraficks6
{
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.numericEyeX = new System.Windows.Forms.NumericUpDown();
            this.numericEyeY = new System.Windows.Forms.NumericUpDown();
            this.numericEyeZ = new System.Windows.Forms.NumericUpDown();
            this.label5 = new System.Windows.Forms.Label();
            this.numericStart = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.numericUpDown1 = new System.Windows.Forms.NumericUpDown();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.comboFig = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.comboFigAxis = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.numericFig = new System.Windows.Forms.NumericUpDown();
            this.label9 = new System.Windows.Forms.Label();
            this.numericScale = new System.Windows.Forms.NumericUpDown();
            this.buttonFig = new System.Windows.Forms.Button();
            this.buttonFig0 = new System.Windows.Forms.Button();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.glControl1 = new OpenTK.GLControl();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericEyeX)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericEyeY)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericEyeZ)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericStart)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericFig)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericScale)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            //
            // groupBox1
            // Методичка, п. 3: groupBox для управляющих кнопок.
            //
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.numericEyeX);
            this.groupBox1.Controls.Add(this.numericEyeY);
            this.groupBox1.Controls.Add(this.numericEyeZ);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.numericStart);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.comboBox1);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.numericUpDown1);
            this.groupBox1.Controls.Add(this.button1);
            this.groupBox1.Controls.Add(this.button2);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.comboFig);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.comboFigAxis);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.numericFig);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.numericScale);
            this.groupBox1.Controls.Add(this.buttonFig);
            this.groupBox1.Controls.Add(this.buttonFig0);
            this.groupBox1.Controls.Add(this.checkBox1);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBox1.Location = new System.Drawing.Point(0, 0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1100, 100);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Кнопки";
            //
            // label3
            //
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(10, 26);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(40, 13);
            this.label3.TabIndex = 0;
            this.label3.Text = "Сцена";
            //
            // label4
            //
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(58, 26);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(44, 13);
            this.label4.TabIndex = 1;
            this.label4.Text = "Взгляд";
            //
            // numericEyeX
            //
            this.numericEyeX.Location = new System.Drawing.Point(108, 22);
            this.numericEyeX.Maximum = new decimal(new int[] { 2000, 0, 0, 0 });
            this.numericEyeX.Minimum = new decimal(new int[] { 2000, 0, 0, -2147483648 });
            this.numericEyeX.Name = "numericEyeX";
            this.numericEyeX.Size = new System.Drawing.Size(62, 20);
            this.numericEyeX.TabIndex = 2;
            this.numericEyeX.Value = new decimal(new int[] { 300, 0, 0, -2147483648 });
            this.numericEyeX.ValueChanged += new System.EventHandler(this.View_ValueChanged);
            //
            // numericEyeY
            //
            this.numericEyeY.Location = new System.Drawing.Point(174, 22);
            this.numericEyeY.Maximum = new decimal(new int[] { 2000, 0, 0, 0 });
            this.numericEyeY.Minimum = new decimal(new int[] { 2000, 0, 0, -2147483648 });
            this.numericEyeY.Name = "numericEyeY";
            this.numericEyeY.Size = new System.Drawing.Size(62, 20);
            this.numericEyeY.TabIndex = 3;
            this.numericEyeY.Value = new decimal(new int[] { 300, 0, 0, 0 });
            this.numericEyeY.ValueChanged += new System.EventHandler(this.View_ValueChanged);
            //
            // numericEyeZ
            //
            this.numericEyeZ.Location = new System.Drawing.Point(240, 22);
            this.numericEyeZ.Maximum = new decimal(new int[] { 2000, 0, 0, 0 });
            this.numericEyeZ.Minimum = new decimal(new int[] { 2000, 0, 0, -2147483648 });
            this.numericEyeZ.Name = "numericEyeZ";
            this.numericEyeZ.Size = new System.Drawing.Size(62, 20);
            this.numericEyeZ.TabIndex = 4;
            this.numericEyeZ.Value = new decimal(new int[] { 200, 0, 0, 0 });
            this.numericEyeZ.ValueChanged += new System.EventHandler(this.View_ValueChanged);
            //
            // label5
            //
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(310, 26);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(32, 13);
            this.label5.TabIndex = 5;
            this.label5.Text = "Угол";
            //
            // numericStart
            //
            this.numericStart.Location = new System.Drawing.Point(346, 22);
            this.numericStart.Maximum = new decimal(new int[] { 360, 0, 0, 0 });
            this.numericStart.Minimum = new decimal(new int[] { 360, 0, 0, -2147483648 });
            this.numericStart.Name = "numericStart";
            this.numericStart.Size = new System.Drawing.Size(52, 20);
            this.numericStart.TabIndex = 6;
            this.numericStart.ValueChanged += new System.EventHandler(this.View_ValueChanged);
            //
            // label1
            //
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(406, 26);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(25, 13);
            this.label1.TabIndex = 7;
            this.label1.Text = "Ось";
            //
            // comboBox1
            // Методичка, п. 8: список осей X, Y, Z.
            //
            this.comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Items.AddRange(new object[] { "X", "Y", "Z" });
            this.comboBox1.Location = new System.Drawing.Point(434, 22);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(48, 21);
            this.comboBox1.TabIndex = 8;
            this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            //
            // label2
            //
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(490, 26);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(44, 13);
            this.label2.TabIndex = 9;
            this.label2.Text = "Град/с";
            //
            // numericUpDown1
            // Методичка, п. 12: угол поворота. В тексте пример значения 3, здесь это град/с.
            //
            this.numericUpDown1.Location = new System.Drawing.Point(538, 22);
            this.numericUpDown1.Maximum = new decimal(new int[] { 360, 0, 0, 0 });
            this.numericUpDown1.Minimum = new decimal(new int[] { 360, 0, 0, -2147483648 });
            this.numericUpDown1.Name = "numericUpDown1";
            this.numericUpDown1.Size = new System.Drawing.Size(52, 20);
            this.numericUpDown1.TabIndex = 10;
            this.numericUpDown1.Value = new decimal(new int[] { 30, 0, 0, 0 });
            //
            // button1
            // Методичка, п. 12: кнопка вращения. В тексте подпись «Rotate».
            //
            this.button1.Location = new System.Drawing.Point(598, 20);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(96, 25);
            this.button1.TabIndex = 11;
            this.button1.Text = "Запустить";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            //
            // button2
            // Методичка, п. 12: кнопка «Angle=0».
            //
            this.button2.Location = new System.Drawing.Point(700, 20);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(80, 25);
            this.button2.TabIndex = 12;
            this.button2.Text = "Angle=0";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            //
            // label6
            //
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(10, 62);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(48, 13);
            this.label6.TabIndex = 13;
            this.label6.Text = "Фигура";
            //
            // comboFig
            //
            this.comboFig.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboFig.FormattingEnabled = true;
            this.comboFig.Items.AddRange(new object[] {
                "Куб",
                "Параллелепипед",
                "Пирамида",
                "Усеченная пирамида",
                "Тетраэдр",
                "Пирамида N-угольная",
                "Цилиндр",
                "Конус",
                "Сфера",
                "Тор",
                "Спираль"});
            this.comboFig.DropDownWidth = 280;
            this.comboFig.Location = new System.Drawing.Point(64, 58);
            this.comboFig.Name = "comboFig";
            this.comboFig.Size = new System.Drawing.Size(150, 21);
            this.comboFig.TabIndex = 14;
            this.comboFig.SelectedIndexChanged += new System.EventHandler(this.comboFig_SelectedIndexChanged);
            //
            // label7
            //
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(224, 62);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(25, 13);
            this.label7.TabIndex = 15;
            this.label7.Text = "Ось";
            //
            // comboFigAxis
            //
            this.comboFigAxis.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboFigAxis.FormattingEnabled = true;
            this.comboFigAxis.Items.AddRange(new object[] { "X", "Y", "Z" });
            this.comboFigAxis.Location = new System.Drawing.Point(252, 58);
            this.comboFigAxis.Name = "comboFigAxis";
            this.comboFigAxis.Size = new System.Drawing.Size(48, 21);
            this.comboFigAxis.TabIndex = 16;
            this.comboFigAxis.SelectedIndexChanged += new System.EventHandler(this.comboFigAxis_SelectedIndexChanged);
            //
            // label8
            //
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(308, 62);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(44, 13);
            this.label8.TabIndex = 17;
            this.label8.Text = "Град/с";
            //
            // numericFig
            //
            this.numericFig.Location = new System.Drawing.Point(356, 58);
            this.numericFig.Maximum = new decimal(new int[] { 360, 0, 0, 0 });
            this.numericFig.Minimum = new decimal(new int[] { 360, 0, 0, -2147483648 });
            this.numericFig.Name = "numericFig";
            this.numericFig.Size = new System.Drawing.Size(52, 20);
            this.numericFig.TabIndex = 18;
            this.numericFig.Value = new decimal(new int[] { 30, 0, 0, 0 });
            this.numericFig.ValueChanged += new System.EventHandler(this.numericFig_ValueChanged);
            //
            // label9
            //
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(416, 62);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(58, 13);
            this.label9.TabIndex = 22;
            this.label9.Text = "Масштаб";
            //
            // numericScale
            //
            this.numericScale.DecimalPlaces = 1;
            this.numericScale.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
            this.numericScale.Location = new System.Drawing.Point(478, 58);
            this.numericScale.Maximum = new decimal(new int[] { 5, 0, 0, 0 });
            this.numericScale.Minimum = new decimal(new int[] { 1, 0, 0, 65536 });
            this.numericScale.Name = "numericScale";
            this.numericScale.Size = new System.Drawing.Size(52, 20);
            this.numericScale.TabIndex = 23;
            this.numericScale.Value = new decimal(new int[] { 1, 0, 0, 0 });
            this.numericScale.ValueChanged += new System.EventHandler(this.numericScale_ValueChanged);
            //
            // buttonFig
            //
            this.buttonFig.Location = new System.Drawing.Point(538, 56);
            this.buttonFig.Name = "buttonFig";
            this.buttonFig.Size = new System.Drawing.Size(96, 25);
            this.buttonFig.TabIndex = 19;
            this.buttonFig.Text = "Запустить";
            this.buttonFig.UseVisualStyleBackColor = true;
            this.buttonFig.Click += new System.EventHandler(this.buttonFig_Click);
            //
            // buttonFig0
            //
            this.buttonFig0.Location = new System.Drawing.Point(640, 56);
            this.buttonFig0.Name = "buttonFig0";
            this.buttonFig0.Size = new System.Drawing.Size(80, 25);
            this.buttonFig0.TabIndex = 20;
            this.buttonFig0.Text = "Угол=0";
            this.buttonFig0.UseVisualStyleBackColor = true;
            this.buttonFig0.Click += new System.EventHandler(this.buttonFig0_Click);
            //
            // checkBox1
            //
            this.checkBox1.AutoSize = true;
            this.checkBox1.Location = new System.Drawing.Point(730, 60);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(58, 17);
            this.checkBox1.TabIndex = 21;
            this.checkBox1.Text = "Линии";
            this.checkBox1.UseVisualStyleBackColor = true;
            this.checkBox1.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            //
            // groupBox2
            // Методичка, п. 3: groupBox для области рисования.
            //
            this.groupBox2.Controls.Add(this.glControl1);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox2.Location = new System.Drawing.Point(0, 100);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(1100, 600);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Рисование";
            //
            // glControl1
            // Методичка, п. 6: компонент GLControl внутри области рисования. П. 7: цвет фона.
            //
            this.glControl1.BackColor = System.Drawing.Color.White;
            this.glControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.glControl1.Location = new System.Drawing.Point(3, 16);
            this.glControl1.Name = "glControl1";
            this.glControl1.Size = new System.Drawing.Size(1094, 581);
            this.glControl1.TabIndex = 0;
            this.glControl1.Paint += new System.Windows.Forms.PaintEventHandler(this.glControl1_Paint);
            this.glControl1.Resize += new System.EventHandler(this.glControl1_Resize);
            //
            // Form1
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 700);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Лабораторная 6";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericEyeX)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericEyeY)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericEyeZ)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericStart)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericFig)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericScale)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown numericEyeX;
        private System.Windows.Forms.NumericUpDown numericEyeY;
        private System.Windows.Forms.NumericUpDown numericEyeZ;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown numericStart;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown numericUpDown1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox comboFig;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox comboFigAxis;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.NumericUpDown numericFig;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.NumericUpDown numericScale;
        private System.Windows.Forms.Button buttonFig;
        private System.Windows.Forms.Button buttonFig0;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private OpenTK.GLControl glControl1;
    }
}
