namespace MBTI_Search_Engine.Forms.Stage_1
{
    partial class LoadingForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoadingForm));
            this.panel1 = new System.Windows.Forms.Panel();
            this.LoadingForm_ProgressBar = new System.Windows.Forms.ProgressBar();
            this.LoadingForm_PictureBox_Minimize = new System.Windows.Forms.PictureBox();
            this.LoadingForm_PictureBox_Close = new System.Windows.Forms.PictureBox();
            this.LoadingForm_Label_PercentageValue = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.LoadingForm_Label_Title_004 = new System.Windows.Forms.Label();
            this.LoadingForm_Label_Title_003 = new System.Windows.Forms.Label();
            this.LoadingForm_Label_Title_002 = new System.Windows.Forms.Label();
            this.LoadingForm_Label_Title_001 = new System.Windows.Forms.Label();
            this.LoadingForm_Timer = new System.Windows.Forms.Timer(this.components);
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.LoadingForm_PictureBox_Minimize)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.LoadingForm_PictureBox_Close)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.LightGray;
            this.panel1.Controls.Add(this.LoadingForm_ProgressBar);
            this.panel1.Controls.Add(this.LoadingForm_PictureBox_Minimize);
            this.panel1.Controls.Add(this.LoadingForm_PictureBox_Close);
            this.panel1.Controls.Add(this.LoadingForm_Label_PercentageValue);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.LoadingForm_Label_Title_004);
            this.panel1.Controls.Add(this.LoadingForm_Label_Title_003);
            this.panel1.Controls.Add(this.LoadingForm_Label_Title_002);
            this.panel1.Controls.Add(this.LoadingForm_Label_Title_001);
            this.panel1.Location = new System.Drawing.Point(12, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(536, 376);
            this.panel1.TabIndex = 1;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            this.panel1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.OnMouseDown);
            // 
            // LoadingForm_ProgressBar
            // 
            this.LoadingForm_ProgressBar.Location = new System.Drawing.Point(46, 278);
            this.LoadingForm_ProgressBar.Name = "LoadingForm_ProgressBar";
            this.LoadingForm_ProgressBar.Size = new System.Drawing.Size(376, 52);
            this.LoadingForm_ProgressBar.TabIndex = 21;
            // 
            // LoadingForm_PictureBox_Minimize
            // 
            this.LoadingForm_PictureBox_Minimize.BackColor = System.Drawing.Color.LightGray;
            this.LoadingForm_PictureBox_Minimize.Cursor = System.Windows.Forms.Cursors.Hand;
            this.LoadingForm_PictureBox_Minimize.Image = ((System.Drawing.Image)(resources.GetObject("LoadingForm_PictureBox_Minimize.Image")));
            this.LoadingForm_PictureBox_Minimize.Location = new System.Drawing.Point(460, 8);
            this.LoadingForm_PictureBox_Minimize.Name = "LoadingForm_PictureBox_Minimize";
            this.LoadingForm_PictureBox_Minimize.Size = new System.Drawing.Size(32, 35);
            this.LoadingForm_PictureBox_Minimize.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.LoadingForm_PictureBox_Minimize.TabIndex = 20;
            this.LoadingForm_PictureBox_Minimize.TabStop = false;
            this.LoadingForm_PictureBox_Minimize.Click += new System.EventHandler(this.LoadingForm_PictureBox_Minimize_Click);
            this.LoadingForm_PictureBox_Minimize.MouseLeave += new System.EventHandler(this.LoadingForm_PictureBox_Minimize_MouseLeave);
            this.LoadingForm_PictureBox_Minimize.MouseHover += new System.EventHandler(this.LoadingForm_PictureBox_Minimize_MouseHover);
            // 
            // LoadingForm_PictureBox_Close
            // 
            this.LoadingForm_PictureBox_Close.BackColor = System.Drawing.Color.LightGray;
            this.LoadingForm_PictureBox_Close.Cursor = System.Windows.Forms.Cursors.Hand;
            this.LoadingForm_PictureBox_Close.Image = ((System.Drawing.Image)(resources.GetObject("LoadingForm_PictureBox_Close.Image")));
            this.LoadingForm_PictureBox_Close.Location = new System.Drawing.Point(498, 8);
            this.LoadingForm_PictureBox_Close.Name = "LoadingForm_PictureBox_Close";
            this.LoadingForm_PictureBox_Close.Size = new System.Drawing.Size(32, 35);
            this.LoadingForm_PictureBox_Close.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.LoadingForm_PictureBox_Close.TabIndex = 19;
            this.LoadingForm_PictureBox_Close.TabStop = false;
            this.LoadingForm_PictureBox_Close.Click += new System.EventHandler(this.LoadingForm_PictureBox_Close_Click);
            this.LoadingForm_PictureBox_Close.MouseLeave += new System.EventHandler(this.LoadingForm_PictureBox_Close_MouseLeave);
            this.LoadingForm_PictureBox_Close.MouseHover += new System.EventHandler(this.LoadingForm_PictureBox_Close_MouseHover);
            // 
            // LoadingForm_Label_PercentageValue
            // 
            this.LoadingForm_Label_PercentageValue.BackColor = System.Drawing.Color.LightGray;
            this.LoadingForm_Label_PercentageValue.Font = new System.Drawing.Font("El Messiri", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.LoadingForm_Label_PercentageValue.ForeColor = System.Drawing.Color.LightSlateGray;
            this.LoadingForm_Label_PercentageValue.Location = new System.Drawing.Point(428, 278);
            this.LoadingForm_Label_PercentageValue.Name = "LoadingForm_Label_PercentageValue";
            this.LoadingForm_Label_PercentageValue.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.LoadingForm_Label_PercentageValue.Size = new System.Drawing.Size(102, 52);
            this.LoadingForm_Label_PercentageValue.TabIndex = 16;
            this.LoadingForm_Label_PercentageValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.LightGray;
            this.label5.Font = new System.Drawing.Font("El Messiri", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label5.ForeColor = System.Drawing.Color.LightSlateGray;
            this.label5.Location = new System.Drawing.Point(183, 56);
            this.label5.Name = "label5";
            this.label5.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.label5.Size = new System.Drawing.Size(239, 76);
            this.label5.TabIndex = 15;
            this.label5.Text = "محرك بحث";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // LoadingForm_Label_Title_004
            // 
            this.LoadingForm_Label_Title_004.BackColor = System.Drawing.Color.Goldenrod;
            this.LoadingForm_Label_Title_004.Font = new System.Drawing.Font("El Messiri", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.LoadingForm_Label_Title_004.ForeColor = System.Drawing.Color.White;
            this.LoadingForm_Label_Title_004.Location = new System.Drawing.Point(253, 132);
            this.LoadingForm_Label_Title_004.Name = "LoadingForm_Label_Title_004";
            this.LoadingForm_Label_Title_004.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.LoadingForm_Label_Title_004.Size = new System.Drawing.Size(83, 79);
            this.LoadingForm_Label_Title_004.TabIndex = 14;
            this.LoadingForm_Label_Title_004.Text = "I";
            this.LoadingForm_Label_Title_004.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // LoadingForm_Label_Title_003
            // 
            this.LoadingForm_Label_Title_003.BackColor = System.Drawing.Color.MediumAquamarine;
            this.LoadingForm_Label_Title_003.Font = new System.Drawing.Font("El Messiri", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.LoadingForm_Label_Title_003.ForeColor = System.Drawing.Color.White;
            this.LoadingForm_Label_Title_003.Location = new System.Drawing.Point(183, 132);
            this.LoadingForm_Label_Title_003.Name = "LoadingForm_Label_Title_003";
            this.LoadingForm_Label_Title_003.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.LoadingForm_Label_Title_003.Size = new System.Drawing.Size(83, 79);
            this.LoadingForm_Label_Title_003.TabIndex = 13;
            this.LoadingForm_Label_Title_003.Text = "T";
            this.LoadingForm_Label_Title_003.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // LoadingForm_Label_Title_002
            // 
            this.LoadingForm_Label_Title_002.BackColor = System.Drawing.Color.IndianRed;
            this.LoadingForm_Label_Title_002.Font = new System.Drawing.Font("El Messiri", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.LoadingForm_Label_Title_002.ForeColor = System.Drawing.Color.White;
            this.LoadingForm_Label_Title_002.Location = new System.Drawing.Point(113, 132);
            this.LoadingForm_Label_Title_002.Name = "LoadingForm_Label_Title_002";
            this.LoadingForm_Label_Title_002.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.LoadingForm_Label_Title_002.Size = new System.Drawing.Size(80, 79);
            this.LoadingForm_Label_Title_002.TabIndex = 12;
            this.LoadingForm_Label_Title_002.Text = "B";
            this.LoadingForm_Label_Title_002.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // LoadingForm_Label_Title_001
            // 
            this.LoadingForm_Label_Title_001.BackColor = System.Drawing.Color.LightSlateGray;
            this.LoadingForm_Label_Title_001.Font = new System.Drawing.Font("El Messiri", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.LoadingForm_Label_Title_001.ForeColor = System.Drawing.Color.White;
            this.LoadingForm_Label_Title_001.Location = new System.Drawing.Point(46, 132);
            this.LoadingForm_Label_Title_001.Name = "LoadingForm_Label_Title_001";
            this.LoadingForm_Label_Title_001.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.LoadingForm_Label_Title_001.Size = new System.Drawing.Size(80, 79);
            this.LoadingForm_Label_Title_001.TabIndex = 11;
            this.LoadingForm_Label_Title_001.Text = "M";
            this.LoadingForm_Label_Title_001.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // LoadingForm_Timer
            // 
            this.LoadingForm_Timer.Tick += new System.EventHandler(this.LoadingForm_Timer_Tick);
            // 
            // LoadingForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightSlateGray;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(560, 400);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "LoadingForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "LoadingForm";
            this.Load += new System.EventHandler(this.LoadingForm_Load);
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.LoadingForm_MouseDown);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.LoadingForm_PictureBox_Minimize)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.LoadingForm_PictureBox_Close)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Panel panel1;
        private PictureBox LoadingForm_PictureBox_Minimize;
        private PictureBox LoadingForm_PictureBox_Close;
        private Label LoadingForm_Label_PercentageValue;
        private Label label5;
        private Label LoadingForm_Label_Title_004;
        private Label LoadingForm_Label_Title_003;
        private Label LoadingForm_Label_Title_002;
        private Label LoadingForm_Label_Title_001;
        private System.Windows.Forms.Timer LoadingForm_Timer;
        private ProgressBar LoadingForm_ProgressBar;
    }
}