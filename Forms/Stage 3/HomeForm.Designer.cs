

using MBTI_Search_Engine.Data;
using MBTI_Search_Engine.DataTransfer;
using MBTI_Search_Engine.Logic.TransferClasses;
using MBTI_Search_Engine.UserControls.Stage_2;
using MBTI_Search_Engine.UserControls.Stage_3;

namespace MBTI_Search_Engine.Forms.Stage_3
{
    partial class HomeForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HomeForm));
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.HomeForm_PictureBox_Minimize = new System.Windows.Forms.PictureBox();
            this.HomeForm_PictureBox_Close = new System.Windows.Forms.PictureBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.HomeForm_Panel_Main = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.panel7 = new System.Windows.Forms.Panel();
            this.HomeForm_PictureBox_Profile = new System.Windows.Forms.PictureBox();
            this.HomeForm_PictureBox_Comparisons = new System.Windows.Forms.PictureBox();
            this.HomeForm_PictureBox_SearchEngine = new System.Windows.Forms.PictureBox();
            this.HomeForm_PictureBox_TypeDetails = new System.Windows.Forms.PictureBox();
            this.HomeForm_PictureBox_TestResult = new System.Windows.Forms.PictureBox();
            this.HomeForm_Button_Comparisons = new System.Windows.Forms.Button();
            this.HomeForm_Button_SearchEngine = new System.Windows.Forms.Button();
            this.HomeForm_Button_TypeDetails = new System.Windows.Forms.Button();
            this.HomeForm_Button_TestResult = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.HomeForm_Button_Profile = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.HomeForm_PictureBox_Minimize)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.HomeForm_PictureBox_Close)).BeginInit();
            this.panel3.SuspendLayout();
            this.panel7.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.HomeForm_PictureBox_Profile)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.HomeForm_PictureBox_Comparisons)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.HomeForm_PictureBox_SearchEngine)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.HomeForm_PictureBox_TypeDetails)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.HomeForm_PictureBox_TestResult)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.Window;
            this.panel1.Controls.Add(this.panel4);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(903, 68);
            this.panel1.TabIndex = 1;
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.LightGray;
            this.panel4.Controls.Add(this.HomeForm_PictureBox_Minimize);
            this.panel4.Controls.Add(this.HomeForm_PictureBox_Close);
            this.panel4.Controls.Add(this.label5);
            this.panel4.Controls.Add(this.label4);
            this.panel4.Controls.Add(this.label3);
            this.panel4.Controls.Add(this.label2);
            this.panel4.Controls.Add(this.label1);
            this.panel4.Location = new System.Drawing.Point(12, 7);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(883, 50);
            this.panel4.TabIndex = 0;
            this.panel4.MouseDown += new System.Windows.Forms.MouseEventHandler(this.OnMouseDown);
            // 
            // HomeForm_PictureBox_Minimize
            // 
            this.HomeForm_PictureBox_Minimize.BackColor = System.Drawing.Color.LightGray;
            this.HomeForm_PictureBox_Minimize.Cursor = System.Windows.Forms.Cursors.Hand;
            this.HomeForm_PictureBox_Minimize.Image = ((System.Drawing.Image)(resources.GetObject("HomeForm_PictureBox_Minimize.Image")));
            this.HomeForm_PictureBox_Minimize.Location = new System.Drawing.Point(809, 5);
            this.HomeForm_PictureBox_Minimize.Name = "HomeForm_PictureBox_Minimize";
            this.HomeForm_PictureBox_Minimize.Size = new System.Drawing.Size(32, 35);
            this.HomeForm_PictureBox_Minimize.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.HomeForm_PictureBox_Minimize.TabIndex = 7;
            this.HomeForm_PictureBox_Minimize.TabStop = false;
            this.HomeForm_PictureBox_Minimize.Click += new System.EventHandler(this.pictureBox3_Click);
            this.HomeForm_PictureBox_Minimize.MouseLeave += new System.EventHandler(this.HomeForm_PictureBox_Minimize_MouseLeave);
            this.HomeForm_PictureBox_Minimize.MouseHover += new System.EventHandler(this.HomeForm_PictureBox_Minimize_MouseHover);
            // 
            // HomeForm_PictureBox_Close
            // 
            this.HomeForm_PictureBox_Close.BackColor = System.Drawing.Color.LightGray;
            this.HomeForm_PictureBox_Close.Cursor = System.Windows.Forms.Cursors.Hand;
            this.HomeForm_PictureBox_Close.Image = ((System.Drawing.Image)(resources.GetObject("HomeForm_PictureBox_Close.Image")));
            this.HomeForm_PictureBox_Close.Location = new System.Drawing.Point(847, 5);
            this.HomeForm_PictureBox_Close.Name = "HomeForm_PictureBox_Close";
            this.HomeForm_PictureBox_Close.Size = new System.Drawing.Size(32, 35);
            this.HomeForm_PictureBox_Close.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.HomeForm_PictureBox_Close.TabIndex = 5;
            this.HomeForm_PictureBox_Close.TabStop = false;
            this.HomeForm_PictureBox_Close.Click += new System.EventHandler(this.HomeForm_PictureBox_Close_Click);
            this.HomeForm_PictureBox_Close.MouseLeave += new System.EventHandler(this.HomeForm_PictureBox_Close_MouseLeave);
            this.HomeForm_PictureBox_Close.MouseHover += new System.EventHandler(this.HomeForm_PictureBox_Close_MouseHover);
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.LightGray;
            this.label5.Font = new System.Drawing.Font("El Messiri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label5.ForeColor = System.Drawing.Color.LightSlateGray;
            this.label5.Location = new System.Drawing.Point(106, 12);
            this.label5.Name = "label5";
            this.label5.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.label5.Size = new System.Drawing.Size(141, 25);
            this.label5.TabIndex = 4;
            this.label5.Text = "Search Engine";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.Goldenrod;
            this.label4.Font = new System.Drawing.Font("El Messiri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(82, 12);
            this.label4.Name = "label4";
            this.label4.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.label4.Size = new System.Drawing.Size(27, 25);
            this.label4.TabIndex = 3;
            this.label4.Text = "I";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.MediumAquamarine;
            this.label3.Font = new System.Drawing.Font("El Messiri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(59, 12);
            this.label3.Name = "label3";
            this.label3.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.label3.Size = new System.Drawing.Size(27, 25);
            this.label3.TabIndex = 2;
            this.label3.Text = "T";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.IndianRed;
            this.label2.Font = new System.Drawing.Font("El Messiri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(36, 12);
            this.label2.Name = "label2";
            this.label2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.label2.Size = new System.Drawing.Size(27, 25);
            this.label2.TabIndex = 1;
            this.label2.Text = "B";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.LightSlateGray;
            this.label1.Font = new System.Drawing.Font("El Messiri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(14, 12);
            this.label1.Name = "label1";
            this.label1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.label1.Size = new System.Drawing.Size(27, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "M";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // HomeForm_Panel_Main
            // 
            this.HomeForm_Panel_Main.BackColor = System.Drawing.Color.White;
            this.HomeForm_Panel_Main.Dock = System.Windows.Forms.DockStyle.Left;
            this.HomeForm_Panel_Main.Location = new System.Drawing.Point(0, 68);
            this.HomeForm_Panel_Main.Name = "HomeForm_Panel_Main";
            this.HomeForm_Panel_Main.Size = new System.Drawing.Size(703, 582);
            this.HomeForm_Panel_Main.TabIndex = 2;
            this.HomeForm_Panel_Main.Paint += new System.Windows.Forms.PaintEventHandler(this.panel2_Paint);
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.White;
            this.panel3.Controls.Add(this.panel7);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel3.Location = new System.Drawing.Point(703, 68);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(200, 582);
            this.panel3.TabIndex = 3;
            // 
            // panel7
            // 
            this.panel7.BackColor = System.Drawing.Color.LightGray;
            this.panel7.Controls.Add(this.HomeForm_PictureBox_Profile);
            this.panel7.Controls.Add(this.HomeForm_PictureBox_Comparisons);
            this.panel7.Controls.Add(this.HomeForm_PictureBox_SearchEngine);
            this.panel7.Controls.Add(this.HomeForm_PictureBox_TypeDetails);
            this.panel7.Controls.Add(this.HomeForm_PictureBox_TestResult);
            this.panel7.Controls.Add(this.HomeForm_Button_Comparisons);
            this.panel7.Controls.Add(this.HomeForm_Button_SearchEngine);
            this.panel7.Controls.Add(this.HomeForm_Button_TypeDetails);
            this.panel7.Controls.Add(this.HomeForm_Button_TestResult);
            this.panel7.Controls.Add(this.label7);
            this.panel7.Controls.Add(this.label6);
            this.panel7.Controls.Add(this.HomeForm_Button_Profile);
            this.panel7.Location = new System.Drawing.Point(15, 16);
            this.panel7.Name = "panel7";
            this.panel7.Size = new System.Drawing.Size(173, 554);
            this.panel7.TabIndex = 1;
            // 
            // HomeForm_PictureBox_Profile
            // 
            this.HomeForm_PictureBox_Profile.BackColor = System.Drawing.Color.Goldenrod;
            this.HomeForm_PictureBox_Profile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.HomeForm_PictureBox_Profile.Image = ((System.Drawing.Image)(resources.GetObject("HomeForm_PictureBox_Profile.Image")));
            this.HomeForm_PictureBox_Profile.Location = new System.Drawing.Point(0, 479);
            this.HomeForm_PictureBox_Profile.Name = "HomeForm_PictureBox_Profile";
            this.HomeForm_PictureBox_Profile.Size = new System.Drawing.Size(54, 72);
            this.HomeForm_PictureBox_Profile.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.HomeForm_PictureBox_Profile.TabIndex = 13;
            this.HomeForm_PictureBox_Profile.TabStop = false;
            this.HomeForm_PictureBox_Profile.Click += new System.EventHandler(this.pictureBox8_Click);
            // 
            // HomeForm_PictureBox_Comparisons
            // 
            this.HomeForm_PictureBox_Comparisons.BackColor = System.Drawing.Color.Peru;
            this.HomeForm_PictureBox_Comparisons.Cursor = System.Windows.Forms.Cursors.Hand;
            this.HomeForm_PictureBox_Comparisons.Image = ((System.Drawing.Image)(resources.GetObject("HomeForm_PictureBox_Comparisons.Image")));
            this.HomeForm_PictureBox_Comparisons.Location = new System.Drawing.Point(0, 408);
            this.HomeForm_PictureBox_Comparisons.Name = "HomeForm_PictureBox_Comparisons";
            this.HomeForm_PictureBox_Comparisons.Size = new System.Drawing.Size(54, 72);
            this.HomeForm_PictureBox_Comparisons.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.HomeForm_PictureBox_Comparisons.TabIndex = 12;
            this.HomeForm_PictureBox_Comparisons.TabStop = false;
            this.HomeForm_PictureBox_Comparisons.Click += new System.EventHandler(this.pictureBox7_Click);
            // 
            // HomeForm_PictureBox_SearchEngine
            // 
            this.HomeForm_PictureBox_SearchEngine.BackColor = System.Drawing.Color.MediumAquamarine;
            this.HomeForm_PictureBox_SearchEngine.Cursor = System.Windows.Forms.Cursors.Hand;
            this.HomeForm_PictureBox_SearchEngine.Image = ((System.Drawing.Image)(resources.GetObject("HomeForm_PictureBox_SearchEngine.Image")));
            this.HomeForm_PictureBox_SearchEngine.Location = new System.Drawing.Point(0, 339);
            this.HomeForm_PictureBox_SearchEngine.Name = "HomeForm_PictureBox_SearchEngine";
            this.HomeForm_PictureBox_SearchEngine.Size = new System.Drawing.Size(54, 72);
            this.HomeForm_PictureBox_SearchEngine.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.HomeForm_PictureBox_SearchEngine.TabIndex = 11;
            this.HomeForm_PictureBox_SearchEngine.TabStop = false;
            this.HomeForm_PictureBox_SearchEngine.Click += new System.EventHandler(this.pictureBox6_Click);
            // 
            // HomeForm_PictureBox_TypeDetails
            // 
            this.HomeForm_PictureBox_TypeDetails.BackColor = System.Drawing.Color.IndianRed;
            this.HomeForm_PictureBox_TypeDetails.Cursor = System.Windows.Forms.Cursors.Hand;
            this.HomeForm_PictureBox_TypeDetails.Image = ((System.Drawing.Image)(resources.GetObject("HomeForm_PictureBox_TypeDetails.Image")));
            this.HomeForm_PictureBox_TypeDetails.Location = new System.Drawing.Point(0, 270);
            this.HomeForm_PictureBox_TypeDetails.Name = "HomeForm_PictureBox_TypeDetails";
            this.HomeForm_PictureBox_TypeDetails.Size = new System.Drawing.Size(54, 72);
            this.HomeForm_PictureBox_TypeDetails.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.HomeForm_PictureBox_TypeDetails.TabIndex = 10;
            this.HomeForm_PictureBox_TypeDetails.TabStop = false;
            this.HomeForm_PictureBox_TypeDetails.Click += new System.EventHandler(this.pictureBox5_Click);
            // 
            // HomeForm_PictureBox_TestResult
            // 
            this.HomeForm_PictureBox_TestResult.BackColor = System.Drawing.Color.LightSlateGray;
            this.HomeForm_PictureBox_TestResult.Cursor = System.Windows.Forms.Cursors.Hand;
            this.HomeForm_PictureBox_TestResult.Image = ((System.Drawing.Image)(resources.GetObject("HomeForm_PictureBox_TestResult.Image")));
            this.HomeForm_PictureBox_TestResult.Location = new System.Drawing.Point(0, 201);
            this.HomeForm_PictureBox_TestResult.Name = "HomeForm_PictureBox_TestResult";
            this.HomeForm_PictureBox_TestResult.Size = new System.Drawing.Size(54, 72);
            this.HomeForm_PictureBox_TestResult.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.HomeForm_PictureBox_TestResult.TabIndex = 0;
            this.HomeForm_PictureBox_TestResult.TabStop = false;
            this.HomeForm_PictureBox_TestResult.Click += new System.EventHandler(this.pictureBox4_Click);
            // 
            // HomeForm_Button_Comparisons
            // 
            this.HomeForm_Button_Comparisons.BackColor = System.Drawing.Color.Peru;
            this.HomeForm_Button_Comparisons.Cursor = System.Windows.Forms.Cursors.Hand;
            this.HomeForm_Button_Comparisons.FlatAppearance.BorderSize = 0;
            this.HomeForm_Button_Comparisons.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.HomeForm_Button_Comparisons.Font = new System.Drawing.Font("El Messiri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.HomeForm_Button_Comparisons.ForeColor = System.Drawing.Color.White;
            this.HomeForm_Button_Comparisons.Location = new System.Drawing.Point(0, 408);
            this.HomeForm_Button_Comparisons.Name = "HomeForm_Button_Comparisons";
            this.HomeForm_Button_Comparisons.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.HomeForm_Button_Comparisons.Size = new System.Drawing.Size(173, 72);
            this.HomeForm_Button_Comparisons.TabIndex = 9;
            this.HomeForm_Button_Comparisons.Text = "مقارنات";
            this.HomeForm_Button_Comparisons.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.HomeForm_Button_Comparisons.UseVisualStyleBackColor = false;
            this.HomeForm_Button_Comparisons.Click += new System.EventHandler(this.button5_Click);
            // 
            // HomeForm_Button_SearchEngine
            // 
            this.HomeForm_Button_SearchEngine.BackColor = System.Drawing.Color.MediumAquamarine;
            this.HomeForm_Button_SearchEngine.Cursor = System.Windows.Forms.Cursors.Hand;
            this.HomeForm_Button_SearchEngine.FlatAppearance.BorderSize = 0;
            this.HomeForm_Button_SearchEngine.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.HomeForm_Button_SearchEngine.Font = new System.Drawing.Font("El Messiri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.HomeForm_Button_SearchEngine.ForeColor = System.Drawing.Color.White;
            this.HomeForm_Button_SearchEngine.Location = new System.Drawing.Point(0, 339);
            this.HomeForm_Button_SearchEngine.Name = "HomeForm_Button_SearchEngine";
            this.HomeForm_Button_SearchEngine.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.HomeForm_Button_SearchEngine.Size = new System.Drawing.Size(173, 72);
            this.HomeForm_Button_SearchEngine.TabIndex = 2;
            this.HomeForm_Button_SearchEngine.Text = "محرك بحث\r\nالأنماط\r\n";
            this.HomeForm_Button_SearchEngine.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.HomeForm_Button_SearchEngine.UseVisualStyleBackColor = false;
            this.HomeForm_Button_SearchEngine.Click += new System.EventHandler(this.button3_Click);
            // 
            // HomeForm_Button_TypeDetails
            // 
            this.HomeForm_Button_TypeDetails.BackColor = System.Drawing.Color.IndianRed;
            this.HomeForm_Button_TypeDetails.Cursor = System.Windows.Forms.Cursors.Hand;
            this.HomeForm_Button_TypeDetails.FlatAppearance.BorderSize = 0;
            this.HomeForm_Button_TypeDetails.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.HomeForm_Button_TypeDetails.Font = new System.Drawing.Font("El Messiri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.HomeForm_Button_TypeDetails.ForeColor = System.Drawing.Color.White;
            this.HomeForm_Button_TypeDetails.Location = new System.Drawing.Point(0, 270);
            this.HomeForm_Button_TypeDetails.Name = "HomeForm_Button_TypeDetails";
            this.HomeForm_Button_TypeDetails.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.HomeForm_Button_TypeDetails.Size = new System.Drawing.Size(173, 72);
            this.HomeForm_Button_TypeDetails.TabIndex = 1;
            this.HomeForm_Button_TypeDetails.Text = "اعرف\r\n نمطك";
            this.HomeForm_Button_TypeDetails.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.HomeForm_Button_TypeDetails.UseVisualStyleBackColor = false;
            this.HomeForm_Button_TypeDetails.Click += new System.EventHandler(this.button2_Click);
            // 
            // HomeForm_Button_TestResult
            // 
            this.HomeForm_Button_TestResult.BackColor = System.Drawing.Color.LightSlateGray;
            this.HomeForm_Button_TestResult.Cursor = System.Windows.Forms.Cursors.Hand;
            this.HomeForm_Button_TestResult.FlatAppearance.BorderSize = 0;
            this.HomeForm_Button_TestResult.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.HomeForm_Button_TestResult.Font = new System.Drawing.Font("El Messiri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.HomeForm_Button_TestResult.ForeColor = System.Drawing.Color.White;
            this.HomeForm_Button_TestResult.Location = new System.Drawing.Point(0, 201);
            this.HomeForm_Button_TestResult.Name = "HomeForm_Button_TestResult";
            this.HomeForm_Button_TestResult.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.HomeForm_Button_TestResult.Size = new System.Drawing.Size(173, 72);
            this.HomeForm_Button_TestResult.TabIndex = 0;
            this.HomeForm_Button_TestResult.Text = "نمط \r\nشخصيتك\r\n";
            this.HomeForm_Button_TestResult.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.HomeForm_Button_TestResult.UseVisualStyleBackColor = false;
            this.HomeForm_Button_TestResult.Click += new System.EventHandler(this.button1_Click);
            // 
            // label7
            // 
            this.label7.BackColor = System.Drawing.Color.WhiteSmoke;
            this.label7.Font = new System.Drawing.Font("El Messiri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label7.ForeColor = System.Drawing.Color.White;
            this.label7.Location = new System.Drawing.Point(0, 183);
            this.label7.Name = "label7";
            this.label7.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.label7.Size = new System.Drawing.Size(173, 24);
            this.label7.TabIndex = 8;
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label6
            // 
            this.label6.BackColor = System.Drawing.Color.LightGray;
            this.label6.Font = new System.Drawing.Font("El Messiri", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label6.ForeColor = System.Drawing.Color.LightSlateGray;
            this.label6.Location = new System.Drawing.Point(3, 62);
            this.label6.Name = "label6";
            this.label6.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.label6.Size = new System.Drawing.Size(167, 71);
            this.label6.TabIndex = 8;
            this.label6.Text = "قائمة الخيارات";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // HomeForm_Button_Profile
            // 
            this.HomeForm_Button_Profile.BackColor = System.Drawing.Color.Goldenrod;
            this.HomeForm_Button_Profile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.HomeForm_Button_Profile.FlatAppearance.BorderSize = 0;
            this.HomeForm_Button_Profile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.HomeForm_Button_Profile.Font = new System.Drawing.Font("El Messiri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.HomeForm_Button_Profile.ForeColor = System.Drawing.Color.White;
            this.HomeForm_Button_Profile.Location = new System.Drawing.Point(0, 479);
            this.HomeForm_Button_Profile.Name = "HomeForm_Button_Profile";
            this.HomeForm_Button_Profile.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.HomeForm_Button_Profile.Size = new System.Drawing.Size(173, 74);
            this.HomeForm_Button_Profile.TabIndex = 3;
            this.HomeForm_Button_Profile.Text = "معلومات \r\nالحساب";
            this.HomeForm_Button_Profile.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.HomeForm_Button_Profile.UseVisualStyleBackColor = false;
            this.HomeForm_Button_Profile.Click += new System.EventHandler(this.button4_Click);
            // 
            // HomeForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(903, 650);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.HomeForm_Panel_Main);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "HomeForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "HomeForm";
            this.panel1.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.HomeForm_PictureBox_Minimize)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.HomeForm_PictureBox_Close)).EndInit();
            this.panel3.ResumeLayout(false);
            this.panel7.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.HomeForm_PictureBox_Profile)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.HomeForm_PictureBox_Comparisons)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.HomeForm_PictureBox_SearchEngine)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.HomeForm_PictureBox_TypeDetails)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.HomeForm_PictureBox_TestResult)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Panel panel1;
        private Panel panel4;
        private PictureBox HomeForm_PictureBox_Minimize;
        private PictureBox HomeForm_PictureBox_Close;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Panel HomeForm_Panel_Main;
        private Panel panel3;
        private Panel panel7;
        private PictureBox HomeForm_PictureBox_Profile;
        private PictureBox HomeForm_PictureBox_Comparisons;
        private PictureBox HomeForm_PictureBox_SearchEngine;
        private PictureBox HomeForm_PictureBox_TypeDetails;
        private PictureBox HomeForm_PictureBox_TestResult;
        private Button HomeForm_Button_Comparisons;
        private Button HomeForm_Button_SearchEngine;
        private Button HomeForm_Button_TypeDetails;
        private Button HomeForm_Button_TestResult;
        private Label label7;
        private Label label6;
        private Button HomeForm_Button_Profile;
        private TestResultsUserControl           testResultsUserControl                = new TestResultsUserControl() { Dock = DockStyle.Fill};
   

        private TypeDetailsUserControl_001  typeDetailsUserControl_001      = new TypeDetailsUserControl_001() { Dock = DockStyle.Fill };
        private TypeDetailsUserControl_002  typeDetailsUserControl_002      = new TypeDetailsUserControl_002() { Dock = DockStyle.Fill };
        private TypeDetailsUserControl_003  typeDetailsUserControl_003      = new TypeDetailsUserControl_003() { Dock = DockStyle.Fill };
        private TypeDetailsUserControl_004  typeDetailsUserControl_004      = new TypeDetailsUserControl_004() { Dock = DockStyle.Fill };
        private TypeDetailsUserControl_005  typeDetailsUserControl_005      = new TypeDetailsUserControl_005() { Dock = DockStyle.Fill };
        private TypeDetailsUserControl_006  typeDetailsUserControl_006      = new TypeDetailsUserControl_006() { Dock = DockStyle.Fill };
        private TypeDetailsUserControl_007  typeDetailsUserControl_007      = new TypeDetailsUserControl_007() { Dock = DockStyle.Fill };
        private TypeDetailsUserControl_008  typeDetailsUserControl_008      = new TypeDetailsUserControl_008() { Dock = DockStyle.Fill };
        private TypeDetailsUserControls_009 typeDetailsUserControls_009 = new TypeDetailsUserControls_009() { Dock = DockStyle.Fill }; 
        private SearchEngineUserControl_000 searchEngineUserControl_000 = new SearchEngineUserControl_000() { Dock = DockStyle.Fill};
        private SearchEngineUserControl_001 searchEngineUserControl_001   = new SearchEngineUserControl_001() { Dock = DockStyle.Fill };
        private SearchEngineUserControl_002 searchEngineUserControl_002  = new SearchEngineUserControl_002() { Dock = DockStyle.Fill };
        private ComparisonsUserControl_001 comparisonUserControl = new ComparisonsUserControl_001() { Dock = DockStyle.Fill };
        //private ComparisonUserControl_001 comparisonUserControl_001 = new ComparisonUserControl_001() { Dock = DockStyle.Fill };
        //private ComparisonUserControl_002 comparisonUserControl_002 = new ComparisonUserControl_002() { Dock = DockStyle.Fill };
        //private ComparisonUserControl_003 comparisonUserControl_003 = new ComparisonUserControl_003() { Dock = DockStyle.Fill };
        //private ComparisonUserControl_004 comparisonUserControl_004 = new ComparisonUserControl_004() { Dock = DockStyle.Fill };
        private ProfileUserControl_001            profileUserControl_001              = new ProfileUserControl_001(){ Dock = DockStyle.Fill };
        private ProfileUserControl_002            profileUserControl_002              = new ProfileUserControl_002() { Dock = DockStyle.Fill };
        private ProfileUserControl_003            profileUserControl_003              = new ProfileUserControl_003() { Dock = DockStyle.Fill };

        private UserProfileDataTransfer transfer = new UserProfileDataTransfer();
        //private IEnumerable<ComparisonsDataTransfer> comparisons = new List<ComparisonsDataTransfer>();
        //private TypeComparisonTransfer typeComparison = new TypeComparisonTransfer();
        //private ComparisonsDataTransfer comparisonsData = new ComparisonsDataTransfer();
        
        private TypeEntity type = new TypeEntity();
        private TypeDetailsEntity details = new TypeDetailsEntity();
        private UserProfileEntity entity1 = new UserProfileEntity();
        private UserAccountEntity entity2 = new UserAccountEntity();

        private decimal[] ratios = new decimal[8];
        
        //private int comparisonCount = 1;



    }
}