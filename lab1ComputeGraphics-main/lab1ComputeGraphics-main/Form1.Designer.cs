namespace KompGraficks1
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

        #region Windows Form Designer generated code

        // Кнопки сверху, рисунок слева, группы фигур справа.
        private void InitializeComponent()
        {
            this.groupBoxControl = new System.Windows.Forms.GroupBox();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnSign = new System.Windows.Forms.Button();
            this.btnEnable = new System.Windows.Forms.Button();
            this.groupBoxPicture = new System.Windows.Forms.GroupBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.groupBoxRegular = new System.Windows.Forms.GroupBox();
            this.btnEraseRegular = new System.Windows.Forms.Button();
            this.btnDrawRegular = new System.Windows.Forms.Button();
            this.txtRadius = new System.Windows.Forms.TextBox();
            this.txtSides = new System.Windows.Forms.TextBox();
            this.labelRadius = new System.Windows.Forms.Label();
            this.labelSides = new System.Windows.Forms.Label();
            this.groupBoxLine = new System.Windows.Forms.GroupBox();
            this.btnEraseLine = new System.Windows.Forms.Button();
            this.btnDrawLine = new System.Windows.Forms.Button();
            this.txtEnd = new System.Windows.Forms.TextBox();
            this.txtStart = new System.Windows.Forms.TextBox();
            this.txtStyle = new System.Windows.Forms.TextBox();
            this.txtLineWidth = new System.Windows.Forms.TextBox();
            this.labelEnd = new System.Windows.Forms.Label();
            this.labelStart = new System.Windows.Forms.Label();
            this.labelStyle = new System.Windows.Forms.Label();
            this.labelLineWidth = new System.Windows.Forms.Label();
            this.txtLineY2 = new System.Windows.Forms.TextBox();
            this.txtLineX2 = new System.Windows.Forms.TextBox();
            this.txtLineY1 = new System.Windows.Forms.TextBox();
            this.txtLineX1 = new System.Windows.Forms.TextBox();
            this.labelLineY2 = new System.Windows.Forms.Label();
            this.labelLineX2 = new System.Windows.Forms.Label();
            this.labelLineY1 = new System.Windows.Forms.Label();
            this.labelLineX1 = new System.Windows.Forms.Label();
            this.groupBoxEllipse = new System.Windows.Forms.GroupBox();
            this.btnEraseEllipse = new System.Windows.Forms.Button();
            this.btnDrawEllipse = new System.Windows.Forms.Button();
            this.txtRy = new System.Windows.Forms.TextBox();
            this.txtRx = new System.Windows.Forms.TextBox();
            this.txtEllipseY = new System.Windows.Forms.TextBox();
            this.txtEllipseX = new System.Windows.Forms.TextBox();
            this.labelRy = new System.Windows.Forms.Label();
            this.labelRx = new System.Windows.Forms.Label();
            this.labelEllipseY = new System.Windows.Forms.Label();
            this.labelEllipseX = new System.Windows.Forms.Label();
            this.groupBoxPoints = new System.Windows.Forms.GroupBox();
            this.btnEraseCustom = new System.Windows.Forms.Button();
            this.btnDrawCustom = new System.Windows.Forms.Button();
            this.btnClearVertices = new System.Windows.Forms.Button();
            this.btnAddPoint = new System.Windows.Forms.Button();
            this.txtY = new System.Windows.Forms.TextBox();
            this.txtX = new System.Windows.Forms.TextBox();
            this.labelY = new System.Windows.Forms.Label();
            this.labelX = new System.Windows.Forms.Label();
            this.labelVertices = new System.Windows.Forms.Label();
            this.txtWidth = new System.Windows.Forms.TextBox();
            this.labelWidth = new System.Windows.Forms.Label();
            this.groupBoxControl.SuspendLayout();
            this.groupBoxPicture.SuspendLayout();
            this.groupBoxRegular.SuspendLayout();
            this.groupBoxLine.SuspendLayout();
            this.groupBoxEllipse.SuspendLayout();
            this.groupBoxPoints.SuspendLayout();
            this.SuspendLayout();
            //
            // groupBoxControl
            //
            this.groupBoxControl.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxControl.Controls.Add(this.btnSign);
            this.groupBoxControl.Controls.Add(this.btnClear);
            this.groupBoxControl.Controls.Add(this.btnEnable);
            this.groupBoxControl.Location = new System.Drawing.Point(12, 12);
            this.groupBoxControl.Name = "groupBoxControl";
            this.groupBoxControl.Size = new System.Drawing.Size(1076, 72);
            this.groupBoxControl.TabStop = false;
            this.groupBoxControl.Text = "Действия";
            //
            // btnEnable
            //
            this.btnEnable.Location = new System.Drawing.Point(16, 26);
            this.btnEnable.Name = "btnEnable";
            this.btnEnable.Size = new System.Drawing.Size(160, 30);
            this.btnEnable.Text = "Включить графику";
            this.btnEnable.UseVisualStyleBackColor = true;
            this.btnEnable.Click += new System.EventHandler(this.EnableGraphics);
            //
            // btnClear
            //
            this.btnClear.Location = new System.Drawing.Point(188, 26);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(160, 30);
            this.btnClear.Text = "Очистить все";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.ClearPanel);
            //
            // btnSign
            //
            this.btnSign.Location = new System.Drawing.Point(360, 26);
            this.btnSign.Name = "btnSign";
            this.btnSign.Size = new System.Drawing.Size(160, 30);
            this.btnSign.Text = "Подписать";
            this.btnSign.UseVisualStyleBackColor = true;
            this.btnSign.Click += new System.EventHandler(this.SignAll);
            //
            // groupBoxPicture
            //
            this.groupBoxPicture.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxPicture.Controls.Add(this.panel1);
            this.groupBoxPicture.Location = new System.Drawing.Point(12, 96);
            this.groupBoxPicture.Name = "groupBoxPicture";
            this.groupBoxPicture.Padding = new System.Windows.Forms.Padding(8);
            this.groupBoxPicture.Size = new System.Drawing.Size(640, 708);
            this.groupBoxPicture.TabStop = false;
            this.groupBoxPicture.Text = "Рисунок";
            //
            // panel1
            //
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(8, 22);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(624, 678);
            //
            // groupBoxRegular
            //
            this.groupBoxRegular.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxRegular.Controls.Add(this.btnEraseRegular);
            this.groupBoxRegular.Controls.Add(this.btnDrawRegular);
            this.groupBoxRegular.Controls.Add(this.txtRadius);
            this.groupBoxRegular.Controls.Add(this.txtSides);
            this.groupBoxRegular.Controls.Add(this.labelRadius);
            this.groupBoxRegular.Controls.Add(this.labelSides);
            this.groupBoxRegular.Location = new System.Drawing.Point(664, 96);
            this.groupBoxRegular.Name = "groupBoxRegular";
            this.groupBoxRegular.Size = new System.Drawing.Size(200, 186);
            this.groupBoxRegular.TabStop = false;
            this.groupBoxRegular.Text = "Правильный";
            //
            // labelSides
            //
            this.labelSides.AutoSize = true;
            this.labelSides.Location = new System.Drawing.Point(16, 36);
            this.labelSides.Name = "labelSides";
            this.labelSides.Text = "N";
            //
            // txtSides
            //
            this.txtSides.Location = new System.Drawing.Point(80, 32);
            this.txtSides.Name = "txtSides";
            this.txtSides.Size = new System.Drawing.Size(100, 23);
            this.txtSides.Text = "5";
            //
            // labelRadius
            //
            this.labelRadius.AutoSize = true;
            this.labelRadius.Location = new System.Drawing.Point(16, 72);
            this.labelRadius.Name = "labelRadius";
            this.labelRadius.Text = "R";
            //
            // txtRadius
            //
            this.txtRadius.Location = new System.Drawing.Point(80, 68);
            this.txtRadius.Name = "txtRadius";
            this.txtRadius.Size = new System.Drawing.Size(100, 23);
            this.txtRadius.Text = "60";
            //
            // btnDrawRegular
            //
            this.btnDrawRegular.Location = new System.Drawing.Point(16, 104);
            this.btnDrawRegular.Name = "btnDrawRegular";
            this.btnDrawRegular.Size = new System.Drawing.Size(168, 30);
            this.btnDrawRegular.Text = "Рисовать правильный";
            this.btnDrawRegular.UseVisualStyleBackColor = true;
            this.btnDrawRegular.Click += new System.EventHandler(this.DrawRegularPolygon);
            //
            // btnEraseRegular
            //
            this.btnEraseRegular.Location = new System.Drawing.Point(16, 140);
            this.btnEraseRegular.Name = "btnEraseRegular";
            this.btnEraseRegular.Size = new System.Drawing.Size(168, 30);
            this.btnEraseRegular.Text = "Стереть правильный";
            this.btnEraseRegular.UseVisualStyleBackColor = true;
            this.btnEraseRegular.Click += new System.EventHandler(this.DeleteRegularPolygons);
            //
            // groupBoxLine
            //
            this.groupBoxLine.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxLine.Controls.Add(this.btnEraseLine);
            this.groupBoxLine.Controls.Add(this.btnDrawLine);
            this.groupBoxLine.Controls.Add(this.txtEnd);
            this.groupBoxLine.Controls.Add(this.txtStart);
            this.groupBoxLine.Controls.Add(this.txtStyle);
            this.groupBoxLine.Controls.Add(this.txtLineWidth);
            this.groupBoxLine.Controls.Add(this.labelEnd);
            this.groupBoxLine.Controls.Add(this.labelStart);
            this.groupBoxLine.Controls.Add(this.labelStyle);
            this.groupBoxLine.Controls.Add(this.labelLineWidth);
            this.groupBoxLine.Controls.Add(this.txtLineY2);
            this.groupBoxLine.Controls.Add(this.txtLineX2);
            this.groupBoxLine.Controls.Add(this.txtLineY1);
            this.groupBoxLine.Controls.Add(this.txtLineX1);
            this.groupBoxLine.Controls.Add(this.labelLineY2);
            this.groupBoxLine.Controls.Add(this.labelLineX2);
            this.groupBoxLine.Controls.Add(this.labelLineY1);
            this.groupBoxLine.Controls.Add(this.labelLineX1);
            this.groupBoxLine.Location = new System.Drawing.Point(664, 294);
            this.groupBoxLine.Name = "groupBoxLine";
            this.groupBoxLine.Size = new System.Drawing.Size(200, 294);
            this.groupBoxLine.TabStop = false;
            this.groupBoxLine.Text = "Линия";
            //
            // labelLineX1
            //
            this.labelLineX1.AutoSize = true;
            this.labelLineX1.Location = new System.Drawing.Point(12, 28);
            this.labelLineX1.Name = "labelLineX1";
            this.labelLineX1.Text = "X1";
            //
            // txtLineX1
            //
            this.txtLineX1.Location = new System.Drawing.Point(36, 24);
            this.txtLineX1.Name = "txtLineX1";
            this.txtLineX1.Size = new System.Drawing.Size(48, 23);
            this.txtLineX1.Text = "20";
            //
            // labelLineY1
            //
            this.labelLineY1.AutoSize = true;
            this.labelLineY1.Location = new System.Drawing.Point(96, 28);
            this.labelLineY1.Name = "labelLineY1";
            this.labelLineY1.Text = "Y1";
            //
            // txtLineY1
            //
            this.txtLineY1.Location = new System.Drawing.Point(120, 24);
            this.txtLineY1.Name = "txtLineY1";
            this.txtLineY1.Size = new System.Drawing.Size(48, 23);
            this.txtLineY1.Text = "20";
            //
            // labelLineX2
            //
            this.labelLineX2.AutoSize = true;
            this.labelLineX2.Location = new System.Drawing.Point(12, 60);
            this.labelLineX2.Name = "labelLineX2";
            this.labelLineX2.Text = "X2";
            //
            // txtLineX2
            //
            this.txtLineX2.Location = new System.Drawing.Point(36, 56);
            this.txtLineX2.Name = "txtLineX2";
            this.txtLineX2.Size = new System.Drawing.Size(48, 23);
            this.txtLineX2.Text = "300";
            //
            // labelLineY2
            //
            this.labelLineY2.AutoSize = true;
            this.labelLineY2.Location = new System.Drawing.Point(96, 60);
            this.labelLineY2.Name = "labelLineY2";
            this.labelLineY2.Text = "Y2";
            //
            // txtLineY2
            //
            this.txtLineY2.Location = new System.Drawing.Point(120, 56);
            this.txtLineY2.Name = "txtLineY2";
            this.txtLineY2.Size = new System.Drawing.Size(48, 23);
            this.txtLineY2.Text = "150";
            //
            // labelLineWidth
            //
            this.labelLineWidth.AutoSize = true;
            this.labelLineWidth.Location = new System.Drawing.Point(12, 92);
            this.labelLineWidth.Name = "labelLineWidth";
            this.labelLineWidth.Text = "Ширина";
            //
            // txtLineWidth
            //
            this.txtLineWidth.Location = new System.Drawing.Point(76, 88);
            this.txtLineWidth.Name = "txtLineWidth";
            this.txtLineWidth.Size = new System.Drawing.Size(108, 23);
            this.txtLineWidth.Text = "3";
            //
            // labelStyle
            //
            this.labelStyle.AutoSize = true;
            this.labelStyle.Location = new System.Drawing.Point(12, 124);
            this.labelStyle.Name = "labelStyle";
            this.labelStyle.Text = "Тип";
            //
            // txtStyle
            //
            this.txtStyle.Location = new System.Drawing.Point(76, 120);
            this.txtStyle.Name = "txtStyle";
            this.txtStyle.Size = new System.Drawing.Size(108, 23);
            this.txtStyle.Text = "Dash";
            //
            // labelStart
            //
            this.labelStart.AutoSize = true;
            this.labelStart.Location = new System.Drawing.Point(12, 156);
            this.labelStart.Name = "labelStart";
            this.labelStart.Text = "Начало";
            //
            // txtStart
            //
            this.txtStart.Location = new System.Drawing.Point(76, 152);
            this.txtStart.Name = "txtStart";
            this.txtStart.Size = new System.Drawing.Size(108, 23);
            this.txtStart.Text = "Round";
            //
            // labelEnd
            //
            this.labelEnd.AutoSize = true;
            this.labelEnd.Location = new System.Drawing.Point(12, 188);
            this.labelEnd.Name = "labelEnd";
            this.labelEnd.Text = "Конец";
            //
            // txtEnd
            //
            this.txtEnd.Location = new System.Drawing.Point(76, 184);
            this.txtEnd.Name = "txtEnd";
            this.txtEnd.Size = new System.Drawing.Size(108, 23);
            this.txtEnd.Text = "ArrowAnchor";
            //
            // btnDrawLine
            //
            this.btnDrawLine.Location = new System.Drawing.Point(12, 216);
            this.btnDrawLine.Name = "btnDrawLine";
            this.btnDrawLine.Size = new System.Drawing.Size(168, 30);
            this.btnDrawLine.Text = "Рисовать линию";
            this.btnDrawLine.UseVisualStyleBackColor = true;
            this.btnDrawLine.Click += new System.EventHandler(this.DrawLineShape);
            //
            // btnEraseLine
            //
            this.btnEraseLine.Location = new System.Drawing.Point(12, 252);
            this.btnEraseLine.Name = "btnEraseLine";
            this.btnEraseLine.Size = new System.Drawing.Size(168, 30);
            this.btnEraseLine.Text = "Стереть линию";
            this.btnEraseLine.UseVisualStyleBackColor = true;
            this.btnEraseLine.Click += new System.EventHandler(this.DeleteLines);
            //
            // groupBoxEllipse
            //
            this.groupBoxEllipse.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxEllipse.Controls.Add(this.btnEraseEllipse);
            this.groupBoxEllipse.Controls.Add(this.btnDrawEllipse);
            this.groupBoxEllipse.Controls.Add(this.txtRy);
            this.groupBoxEllipse.Controls.Add(this.txtRx);
            this.groupBoxEllipse.Controls.Add(this.txtEllipseY);
            this.groupBoxEllipse.Controls.Add(this.txtEllipseX);
            this.groupBoxEllipse.Controls.Add(this.labelRy);
            this.groupBoxEllipse.Controls.Add(this.labelRx);
            this.groupBoxEllipse.Controls.Add(this.labelEllipseY);
            this.groupBoxEllipse.Controls.Add(this.labelEllipseX);
            this.groupBoxEllipse.Location = new System.Drawing.Point(664, 600);
            this.groupBoxEllipse.Name = "groupBoxEllipse";
            this.groupBoxEllipse.Size = new System.Drawing.Size(200, 186);
            this.groupBoxEllipse.TabStop = false;
            this.groupBoxEllipse.Text = "Эллипс";
            //
            // labelEllipseX
            //
            this.labelEllipseX.AutoSize = true;
            this.labelEllipseX.Location = new System.Drawing.Point(12, 28);
            this.labelEllipseX.Name = "labelEllipseX";
            this.labelEllipseX.Text = "X";
            //
            // txtEllipseX
            //
            this.txtEllipseX.Location = new System.Drawing.Point(36, 24);
            this.txtEllipseX.Name = "txtEllipseX";
            this.txtEllipseX.Size = new System.Drawing.Size(48, 23);
            this.txtEllipseX.Text = "150";
            //
            // labelEllipseY
            //
            this.labelEllipseY.AutoSize = true;
            this.labelEllipseY.Location = new System.Drawing.Point(96, 28);
            this.labelEllipseY.Name = "labelEllipseY";
            this.labelEllipseY.Text = "Y";
            //
            // txtEllipseY
            //
            this.txtEllipseY.Location = new System.Drawing.Point(120, 24);
            this.txtEllipseY.Name = "txtEllipseY";
            this.txtEllipseY.Size = new System.Drawing.Size(48, 23);
            this.txtEllipseY.Text = "250";
            //
            // labelRx
            //
            this.labelRx.AutoSize = true;
            this.labelRx.Location = new System.Drawing.Point(12, 60);
            this.labelRx.Name = "labelRx";
            this.labelRx.Text = "Rx";
            //
            // txtRx
            //
            this.txtRx.Location = new System.Drawing.Point(36, 56);
            this.txtRx.Name = "txtRx";
            this.txtRx.Size = new System.Drawing.Size(48, 23);
            this.txtRx.Text = "80";
            //
            // labelRy
            //
            this.labelRy.AutoSize = true;
            this.labelRy.Location = new System.Drawing.Point(96, 60);
            this.labelRy.Name = "labelRy";
            this.labelRy.Text = "Ry";
            //
            // txtRy
            //
            this.txtRy.Location = new System.Drawing.Point(120, 56);
            this.txtRy.Name = "txtRy";
            this.txtRy.Size = new System.Drawing.Size(48, 23);
            this.txtRy.Text = "50";
            //
            // btnDrawEllipse
            //
            this.btnDrawEllipse.Location = new System.Drawing.Point(12, 96);
            this.btnDrawEllipse.Name = "btnDrawEllipse";
            this.btnDrawEllipse.Size = new System.Drawing.Size(168, 30);
            this.btnDrawEllipse.Text = "Рисовать эллипс";
            this.btnDrawEllipse.UseVisualStyleBackColor = true;
            this.btnDrawEllipse.Click += new System.EventHandler(this.DrawEllipseShape);
            //
            // btnEraseEllipse
            //
            this.btnEraseEllipse.Location = new System.Drawing.Point(12, 132);
            this.btnEraseEllipse.Name = "btnEraseEllipse";
            this.btnEraseEllipse.Size = new System.Drawing.Size(168, 30);
            this.btnEraseEllipse.Text = "Стереть эллипс";
            this.btnEraseEllipse.UseVisualStyleBackColor = true;
            this.btnEraseEllipse.Click += new System.EventHandler(this.DeleteEllipses);
            //
            // groupBoxPoints
            //
            this.groupBoxPoints.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxPoints.Controls.Add(this.btnEraseCustom);
            this.groupBoxPoints.Controls.Add(this.btnDrawCustom);
            this.groupBoxPoints.Controls.Add(this.btnClearVertices);
            this.groupBoxPoints.Controls.Add(this.btnAddPoint);
            this.groupBoxPoints.Controls.Add(this.txtY);
            this.groupBoxPoints.Controls.Add(this.labelY);
            this.groupBoxPoints.Controls.Add(this.txtX);
            this.groupBoxPoints.Controls.Add(this.labelX);
            this.groupBoxPoints.Controls.Add(this.labelVertices);
            this.groupBoxPoints.Controls.Add(this.txtWidth);
            this.groupBoxPoints.Controls.Add(this.labelWidth);
            this.groupBoxPoints.Location = new System.Drawing.Point(876, 96);
            this.groupBoxPoints.Name = "groupBoxPoints";
            this.groupBoxPoints.Size = new System.Drawing.Size(210, 708);
            this.groupBoxPoints.TabStop = false;
            this.groupBoxPoints.Text = "Вершины";
            //
            // labelWidth
            //
            this.labelWidth.AutoSize = true;
            this.labelWidth.Location = new System.Drawing.Point(16, 28);
            this.labelWidth.Name = "labelWidth";
            this.labelWidth.Text = "Ширина";
            //
            // txtWidth
            //
            this.txtWidth.Location = new System.Drawing.Point(80, 24);
            this.txtWidth.Name = "txtWidth";
            this.txtWidth.Size = new System.Drawing.Size(60, 23);
            this.txtWidth.Text = "3";
            //
            // labelVertices
            //
            this.labelVertices.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.labelVertices.BackColor = System.Drawing.SystemColors.Control;
            this.labelVertices.Location = new System.Drawing.Point(16, 56);
            this.labelVertices.Name = "labelVertices";
            this.labelVertices.Size = new System.Drawing.Size(178, 420);
            this.labelVertices.Text = "";
            //
            // labelX
            //
            this.labelX.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.labelX.AutoSize = true;
            this.labelX.Location = new System.Drawing.Point(16, 496);
            this.labelX.Name = "labelX";
            this.labelX.Text = "X";
            //
            // txtX
            //
            this.txtX.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.txtX.Location = new System.Drawing.Point(36, 492);
            this.txtX.Name = "txtX";
            this.txtX.Size = new System.Drawing.Size(158, 23);
            //
            // labelY
            //
            this.labelY.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.labelY.AutoSize = true;
            this.labelY.Location = new System.Drawing.Point(16, 528);
            this.labelY.Name = "labelY";
            this.labelY.Text = "Y";
            //
            // txtY
            //
            this.txtY.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.txtY.Location = new System.Drawing.Point(36, 524);
            this.txtY.Name = "txtY";
            this.txtY.Size = new System.Drawing.Size(158, 23);
            //
            // btnAddPoint
            //
            this.btnAddPoint.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAddPoint.Location = new System.Drawing.Point(16, 556);
            this.btnAddPoint.Name = "btnAddPoint";
            this.btnAddPoint.Size = new System.Drawing.Size(178, 30);
            this.btnAddPoint.Text = "Добавить точку";
            this.btnAddPoint.UseVisualStyleBackColor = true;
            this.btnAddPoint.Click += new System.EventHandler(this.AddVertex);
            //
            // btnClearVertices
            //
            this.btnClearVertices.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClearVertices.Location = new System.Drawing.Point(16, 592);
            this.btnClearVertices.Name = "btnClearVertices";
            this.btnClearVertices.Size = new System.Drawing.Size(178, 30);
            this.btnClearVertices.Text = "Очистить вершины";
            this.btnClearVertices.UseVisualStyleBackColor = true;
            this.btnClearVertices.Click += new System.EventHandler(this.ClearVertices);
            //
            // btnDrawCustom
            //
            this.btnDrawCustom.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDrawCustom.Location = new System.Drawing.Point(16, 628);
            this.btnDrawCustom.Name = "btnDrawCustom";
            this.btnDrawCustom.Size = new System.Drawing.Size(178, 30);
            this.btnDrawCustom.Text = "Рисовать произвольный";
            this.btnDrawCustom.UseVisualStyleBackColor = true;
            this.btnDrawCustom.Click += new System.EventHandler(this.DrawCustomPolygon);
            //
            // btnEraseCustom
            //
            this.btnEraseCustom.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnEraseCustom.Location = new System.Drawing.Point(16, 664);
            this.btnEraseCustom.Name = "btnEraseCustom";
            this.btnEraseCustom.Size = new System.Drawing.Size(178, 30);
            this.btnEraseCustom.Text = "Стереть произвольный";
            this.btnEraseCustom.UseVisualStyleBackColor = true;
            this.btnEraseCustom.Click += new System.EventHandler(this.DeleteCustomPolygons);
            //
            // Form1
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 820);
            this.Controls.Add(this.groupBoxPoints);
            this.Controls.Add(this.groupBoxEllipse);
            this.Controls.Add(this.groupBoxLine);
            this.Controls.Add(this.groupBoxRegular);
            this.Controls.Add(this.groupBoxPicture);
            this.Controls.Add(this.groupBoxControl);
            this.MinimumSize = new System.Drawing.Size(980, 820);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Простые фигуры";
            this.groupBoxControl.ResumeLayout(false);
            this.groupBoxPicture.ResumeLayout(false);
            this.groupBoxRegular.ResumeLayout(false);
            this.groupBoxRegular.PerformLayout();
            this.groupBoxLine.ResumeLayout(false);
            this.groupBoxLine.PerformLayout();
            this.groupBoxEllipse.ResumeLayout(false);
            this.groupBoxEllipse.PerformLayout();
            this.groupBoxPoints.ResumeLayout(false);
            this.groupBoxPoints.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox groupBoxControl;
        private System.Windows.Forms.Button btnEnable;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnSign;
        private System.Windows.Forms.GroupBox groupBoxPicture;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.GroupBox groupBoxRegular;
        private System.Windows.Forms.Label labelSides;
        private System.Windows.Forms.TextBox txtSides;
        private System.Windows.Forms.Label labelRadius;
        private System.Windows.Forms.TextBox txtRadius;
        private System.Windows.Forms.Button btnDrawRegular;
        private System.Windows.Forms.Button btnEraseRegular;
        private System.Windows.Forms.GroupBox groupBoxLine;
        private System.Windows.Forms.Label labelLineX1;
        private System.Windows.Forms.TextBox txtLineX1;
        private System.Windows.Forms.Label labelLineY1;
        private System.Windows.Forms.TextBox txtLineY1;
        private System.Windows.Forms.Label labelLineX2;
        private System.Windows.Forms.TextBox txtLineX2;
        private System.Windows.Forms.Label labelLineY2;
        private System.Windows.Forms.TextBox txtLineY2;
        private System.Windows.Forms.Label labelLineWidth;
        private System.Windows.Forms.TextBox txtLineWidth;
        private System.Windows.Forms.Label labelStyle;
        private System.Windows.Forms.TextBox txtStyle;
        private System.Windows.Forms.Label labelStart;
        private System.Windows.Forms.TextBox txtStart;
        private System.Windows.Forms.Label labelEnd;
        private System.Windows.Forms.TextBox txtEnd;
        private System.Windows.Forms.Button btnDrawLine;
        private System.Windows.Forms.Button btnEraseLine;
        private System.Windows.Forms.GroupBox groupBoxEllipse;
        private System.Windows.Forms.Label labelEllipseX;
        private System.Windows.Forms.TextBox txtEllipseX;
        private System.Windows.Forms.Label labelEllipseY;
        private System.Windows.Forms.TextBox txtEllipseY;
        private System.Windows.Forms.Label labelRx;
        private System.Windows.Forms.TextBox txtRx;
        private System.Windows.Forms.Label labelRy;
        private System.Windows.Forms.TextBox txtRy;
        private System.Windows.Forms.Button btnDrawEllipse;
        private System.Windows.Forms.Button btnEraseEllipse;
        private System.Windows.Forms.GroupBox groupBoxPoints;
        private System.Windows.Forms.Label labelWidth;
        private System.Windows.Forms.TextBox txtWidth;
        private System.Windows.Forms.Label labelVertices;
        private System.Windows.Forms.Label labelX;
        private System.Windows.Forms.TextBox txtX;
        private System.Windows.Forms.Label labelY;
        private System.Windows.Forms.TextBox txtY;
        private System.Windows.Forms.Button btnAddPoint;
        private System.Windows.Forms.Button btnClearVertices;
        private System.Windows.Forms.Button btnDrawCustom;
        private System.Windows.Forms.Button btnEraseCustom;
    }
}
