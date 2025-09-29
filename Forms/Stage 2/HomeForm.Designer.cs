using MBTI_Search_Engine.Data;
using MBTI_Search_Engine.DataTransfer;
using MBTI_Search_Engine.UserControls.Stage_1;
using MBTI_Search_Engine.UserControls.Stage_2;

namespace MBTI_Search_Engine.Forms.Stage_1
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
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.HomeForm_PictureBox_Registeration = new System.Windows.Forms.PictureBox();
            this.HomeForm_PictureBox_LogIn = new System.Windows.Forms.PictureBox();
            this.HomeForm_PictureBox_UserManual = new System.Windows.Forms.PictureBox();
            this.HomeForm_PictureBox_MBTIInformation = new System.Windows.Forms.PictureBox();
            this.HomeForm_Button_Registeration = new System.Windows.Forms.Button();
            this.HomeForm_Button_LogIn = new System.Windows.Forms.Button();
            this.HomeForm_Button_UserManual = new System.Windows.Forms.Button();
            this.HomeForm_Button_MBTIInformation = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.HomeForm_PictureBox_Minimize)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.HomeForm_PictureBox_Close)).BeginInit();
            this.panel3.SuspendLayout();
            this.panel7.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.HomeForm_PictureBox_Registeration)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.HomeForm_PictureBox_LogIn)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.HomeForm_PictureBox_UserManual)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.HomeForm_PictureBox_MBTIInformation)).BeginInit();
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
            this.panel1.TabIndex = 0;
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
            this.HomeForm_PictureBox_Minimize.Click += new System.EventHandler(this.HomeForm_PictureBox_Minimize_Click);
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
            this.HomeForm_Panel_Main.TabIndex = 1;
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
            this.panel3.TabIndex = 2;
            this.panel3.Paint += new System.Windows.Forms.PaintEventHandler(this.panel3_Paint_1);
            // 
            // panel7
            // 
            this.panel7.BackColor = System.Drawing.Color.LightGray;
            this.panel7.Controls.Add(this.label7);
            this.panel7.Controls.Add(this.label6);
            this.panel7.Controls.Add(this.HomeForm_PictureBox_Registeration);
            this.panel7.Controls.Add(this.HomeForm_PictureBox_LogIn);
            this.panel7.Controls.Add(this.HomeForm_PictureBox_UserManual);
            this.panel7.Controls.Add(this.HomeForm_PictureBox_MBTIInformation);
            this.panel7.Controls.Add(this.HomeForm_Button_Registeration);
            this.panel7.Controls.Add(this.HomeForm_Button_LogIn);
            this.panel7.Controls.Add(this.HomeForm_Button_UserManual);
            this.panel7.Controls.Add(this.HomeForm_Button_MBTIInformation);
            this.panel7.Location = new System.Drawing.Point(15, 16);
            this.panel7.Name = "panel7";
            this.panel7.Size = new System.Drawing.Size(173, 554);
            this.panel7.TabIndex = 1;
            // 
            // label7
            // 
            this.label7.BackColor = System.Drawing.Color.WhiteSmoke;
            this.label7.Font = new System.Drawing.Font("El Messiri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label7.ForeColor = System.Drawing.Color.White;
            this.label7.Location = new System.Drawing.Point(0, 225);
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
            this.label6.Location = new System.Drawing.Point(3, 83);
            this.label6.Name = "label6";
            this.label6.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.label6.Size = new System.Drawing.Size(167, 71);
            this.label6.TabIndex = 8;
            this.label6.Text = "قائمة الخيارات";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // HomeForm_PictureBox_Registeration
            // 
            this.HomeForm_PictureBox_Registeration.BackColor = System.Drawing.Color.Goldenrod;
            this.HomeForm_PictureBox_Registeration.Cursor = System.Windows.Forms.Cursors.Hand;
            this.HomeForm_PictureBox_Registeration.Image = ((System.Drawing.Image)(resources.GetObject("HomeForm_PictureBox_Registeration.Image")));
            this.HomeForm_PictureBox_Registeration.Location = new System.Drawing.Point(0, 472);
            this.HomeForm_PictureBox_Registeration.Name = "HomeForm_PictureBox_Registeration";
            this.HomeForm_PictureBox_Registeration.Size = new System.Drawing.Size(54, 81);
            this.HomeForm_PictureBox_Registeration.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.HomeForm_PictureBox_Registeration.TabIndex = 7;
            this.HomeForm_PictureBox_Registeration.TabStop = false;
            this.HomeForm_PictureBox_Registeration.Click += new System.EventHandler(this.HomeForm_PictureBox_Registeration_Click);
            // 
            // HomeForm_PictureBox_LogIn
            // 
            this.HomeForm_PictureBox_LogIn.BackColor = System.Drawing.Color.MediumAquamarine;
            this.HomeForm_PictureBox_LogIn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.HomeForm_PictureBox_LogIn.Image = ((System.Drawing.Image)(resources.GetObject("HomeForm_PictureBox_LogIn.Image")));
            this.HomeForm_PictureBox_LogIn.Location = new System.Drawing.Point(0, 395);
            this.HomeForm_PictureBox_LogIn.Name = "HomeForm_PictureBox_LogIn";
            this.HomeForm_PictureBox_LogIn.Size = new System.Drawing.Size(54, 81);
            this.HomeForm_PictureBox_LogIn.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.HomeForm_PictureBox_LogIn.TabIndex = 6;
            this.HomeForm_PictureBox_LogIn.TabStop = false;
            this.HomeForm_PictureBox_LogIn.Click += new System.EventHandler(this.HomeForm_PictureBox_LogIn_Click);
            // 
            // HomeForm_PictureBox_UserManual
            // 
            this.HomeForm_PictureBox_UserManual.BackColor = System.Drawing.Color.IndianRed;
            this.HomeForm_PictureBox_UserManual.Cursor = System.Windows.Forms.Cursors.Hand;
            this.HomeForm_PictureBox_UserManual.Image = ((System.Drawing.Image)(resources.GetObject("HomeForm_PictureBox_UserManual.Image")));
            this.HomeForm_PictureBox_UserManual.Location = new System.Drawing.Point(0, 319);
            this.HomeForm_PictureBox_UserManual.Name = "HomeForm_PictureBox_UserManual";
            this.HomeForm_PictureBox_UserManual.Size = new System.Drawing.Size(54, 81);
            this.HomeForm_PictureBox_UserManual.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.HomeForm_PictureBox_UserManual.TabIndex = 5;
            this.HomeForm_PictureBox_UserManual.TabStop = false;
            this.HomeForm_PictureBox_UserManual.Click += new System.EventHandler(this.pictureBox5_Click);
            // 
            // HomeForm_PictureBox_MBTIInformation
            // 
            this.HomeForm_PictureBox_MBTIInformation.BackColor = System.Drawing.Color.LightSlateGray;
            this.HomeForm_PictureBox_MBTIInformation.Cursor = System.Windows.Forms.Cursors.Hand;
            this.HomeForm_PictureBox_MBTIInformation.Image = ((System.Drawing.Image)(resources.GetObject("HomeForm_PictureBox_MBTIInformation.Image")));
            this.HomeForm_PictureBox_MBTIInformation.Location = new System.Drawing.Point(0, 243);
            this.HomeForm_PictureBox_MBTIInformation.Name = "HomeForm_PictureBox_MBTIInformation";
            this.HomeForm_PictureBox_MBTIInformation.Size = new System.Drawing.Size(54, 81);
            this.HomeForm_PictureBox_MBTIInformation.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.HomeForm_PictureBox_MBTIInformation.TabIndex = 4;
            this.HomeForm_PictureBox_MBTIInformation.TabStop = false;
            this.HomeForm_PictureBox_MBTIInformation.Click += new System.EventHandler(this.HomeForm_PictureBox_MBTIInformation_Click);
            // 
            // HomeForm_Button_Registeration
            // 
            this.HomeForm_Button_Registeration.BackColor = System.Drawing.Color.Goldenrod;
            this.HomeForm_Button_Registeration.Cursor = System.Windows.Forms.Cursors.Hand;
            this.HomeForm_Button_Registeration.FlatAppearance.BorderSize = 0;
            this.HomeForm_Button_Registeration.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.HomeForm_Button_Registeration.Font = new System.Drawing.Font("El Messiri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.HomeForm_Button_Registeration.ForeColor = System.Drawing.Color.White;
            this.HomeForm_Button_Registeration.Location = new System.Drawing.Point(0, 472);
            this.HomeForm_Button_Registeration.Name = "HomeForm_Button_Registeration";
            this.HomeForm_Button_Registeration.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.HomeForm_Button_Registeration.Size = new System.Drawing.Size(173, 81);
            this.HomeForm_Button_Registeration.TabIndex = 3;
            this.HomeForm_Button_Registeration.Text = "إنشاء\r\n حساب";
            this.HomeForm_Button_Registeration.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.HomeForm_Button_Registeration.UseVisualStyleBackColor = false;
            this.HomeForm_Button_Registeration.Click += new System.EventHandler(this.HomeForm_Button_Registeration_Click);
            // 
            // HomeForm_Button_LogIn
            // 
            this.HomeForm_Button_LogIn.BackColor = System.Drawing.Color.MediumAquamarine;
            this.HomeForm_Button_LogIn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.HomeForm_Button_LogIn.FlatAppearance.BorderSize = 0;
            this.HomeForm_Button_LogIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.HomeForm_Button_LogIn.Font = new System.Drawing.Font("El Messiri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.HomeForm_Button_LogIn.ForeColor = System.Drawing.Color.White;
            this.HomeForm_Button_LogIn.Location = new System.Drawing.Point(0, 395);
            this.HomeForm_Button_LogIn.Name = "HomeForm_Button_LogIn";
            this.HomeForm_Button_LogIn.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.HomeForm_Button_LogIn.Size = new System.Drawing.Size(173, 81);
            this.HomeForm_Button_LogIn.TabIndex = 2;
            this.HomeForm_Button_LogIn.Text = "تسجيل \r\nالدخول\r\n";
            this.HomeForm_Button_LogIn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.HomeForm_Button_LogIn.UseVisualStyleBackColor = false;
            this.HomeForm_Button_LogIn.Click += new System.EventHandler(this.HomeForm_Button_LogIn_Click);
            // 
            // HomeForm_Button_UserManual
            // 
            this.HomeForm_Button_UserManual.BackColor = System.Drawing.Color.IndianRed;
            this.HomeForm_Button_UserManual.Cursor = System.Windows.Forms.Cursors.Hand;
            this.HomeForm_Button_UserManual.FlatAppearance.BorderSize = 0;
            this.HomeForm_Button_UserManual.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.HomeForm_Button_UserManual.Font = new System.Drawing.Font("El Messiri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.HomeForm_Button_UserManual.ForeColor = System.Drawing.Color.White;
            this.HomeForm_Button_UserManual.Location = new System.Drawing.Point(0, 319);
            this.HomeForm_Button_UserManual.Name = "HomeForm_Button_UserManual";
            this.HomeForm_Button_UserManual.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.HomeForm_Button_UserManual.Size = new System.Drawing.Size(173, 81);
            this.HomeForm_Button_UserManual.TabIndex = 1;
            this.HomeForm_Button_UserManual.Text = "دليل\r\n المستخدم";
            this.HomeForm_Button_UserManual.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.HomeForm_Button_UserManual.UseVisualStyleBackColor = false;
            this.HomeForm_Button_UserManual.Click += new System.EventHandler(this.button2_Click);
            // 
            // HomeForm_Button_MBTIInformation
            // 
            this.HomeForm_Button_MBTIInformation.BackColor = System.Drawing.Color.LightSlateGray;
            this.HomeForm_Button_MBTIInformation.Cursor = System.Windows.Forms.Cursors.Hand;
            this.HomeForm_Button_MBTIInformation.FlatAppearance.BorderSize = 0;
            this.HomeForm_Button_MBTIInformation.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.HomeForm_Button_MBTIInformation.Font = new System.Drawing.Font("El Messiri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.HomeForm_Button_MBTIInformation.ForeColor = System.Drawing.Color.White;
            this.HomeForm_Button_MBTIInformation.Location = new System.Drawing.Point(0, 243);
            this.HomeForm_Button_MBTIInformation.Name = "HomeForm_Button_MBTIInformation";
            this.HomeForm_Button_MBTIInformation.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.HomeForm_Button_MBTIInformation.Size = new System.Drawing.Size(173, 81);
            this.HomeForm_Button_MBTIInformation.TabIndex = 0;
            this.HomeForm_Button_MBTIInformation.Text = "معلومات عن\r\n MBTI";
            this.HomeForm_Button_MBTIInformation.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.HomeForm_Button_MBTIInformation.UseVisualStyleBackColor = false;
            this.HomeForm_Button_MBTIInformation.Click += new System.EventHandler(this.button1_Click);
            // 
            // HomeForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.ClientSize = new System.Drawing.Size(903, 650);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.HomeForm_Panel_Main);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "HomeForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "HomeForm";
            this.Load += new System.EventHandler(this.HomeForm_Load);
            this.panel1.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.HomeForm_PictureBox_Minimize)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.HomeForm_PictureBox_Close)).EndInit();
            this.panel3.ResumeLayout(false);
            this.panel7.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.HomeForm_PictureBox_Registeration)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.HomeForm_PictureBox_LogIn)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.HomeForm_PictureBox_UserManual)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.HomeForm_PictureBox_MBTIInformation)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Panel panel1;
        private Panel HomeForm_Panel_Main;
        private Panel panel4;
        private PictureBox HomeForm_PictureBox_Minimize;
        private PictureBox HomeForm_PictureBox_Close;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Panel panel3;
        private Panel panel7;
        private Label label7;
        private Label label6;
        private PictureBox HomeForm_PictureBox_Registeration;
        private PictureBox HomeForm_PictureBox_LogIn;
        private PictureBox HomeForm_PictureBox_UserManual;
        private PictureBox HomeForm_PictureBox_MBTIInformation;
        private Button HomeForm_Button_Registeration;
        private Button HomeForm_Button_LogIn;
        private Button HomeForm_Button_UserManual;
        private Button HomeForm_Button_MBTIInformation;
        static HomeForm object1;
        private HomeUserControl homeUserControl = new HomeUserControl() { Dock = DockStyle.Fill };
        private InformationUserControl informationUserControl = new InformationUserControl() { Dock = DockStyle.Fill };
        private UserManualUserControl userManualUserControl = new UserManualUserControl() { Dock = DockStyle.Fill };
        private LoginUserControl loginUserControl = new LoginUserControl() { Dock = DockStyle.Fill };
        private RegisterationUserControl_001 registerationUserControl_001 = new RegisterationUserControl_001() { Dock = DockStyle.Fill };
        private RegisterationUserControl_002 registerationUserControl_002 = new RegisterationUserControl_002() { Dock = DockStyle.Fill };
        private RegisterationUserControl_003 registerationUserControl_003 = new RegisterationUserControl_003() { Dock = DockStyle.Fill };
        private TestUserControl_001 testUserControl_001 = new TestUserControl_001() { Dock = DockStyle.Fill };
        private TestUserControl_002 testUserControl_002 = new TestUserControl_002() { Dock = DockStyle.Fill };
        private TestUserControl_003 testUserControl_003 = new TestUserControl_003() { Dock = DockStyle.Fill };
        private TestUserControl_004 testUserControl_004 = new TestUserControl_004() { Dock = DockStyle.Fill };
        private TestUserControl_005 testUserControl_005 = new TestUserControl_005() { Dock = DockStyle.Fill };
        private TestUserControl_006 testUserControl_006 = new TestUserControl_006() { Dock = DockStyle.Fill };
        private TestUserControl_007 testUserControl_007 = new TestUserControl_007() { Dock = DockStyle.Fill };
        private TestUserControl_008 testUserControl_008 = new TestUserControl_008() { Dock = DockStyle.Fill };
        private TestUserControl_009 testUserControl_009 = new TestUserControl_009() { Dock = DockStyle.Fill };
        private TestUserControl_010 testUserControl_010 = new TestUserControl_010() { Dock = DockStyle.Fill };

        private TestUserControl_011 testUserControl_011 = new TestUserControl_011() { Dock = DockStyle.Fill };
        private TestUserControl_012 testUserControl_012 = new TestUserControl_012() { Dock = DockStyle.Fill };
        private TestUserControl_013 testUserControl_013 = new TestUserControl_013() { Dock = DockStyle.Fill };
        private TestUserControl_014 testUserControl_014 = new TestUserControl_014() { Dock = DockStyle.Fill };
        private TestUserControl_015 testUserControl_015 = new TestUserControl_015() { Dock = DockStyle.Fill };
        private TestUserControl_016 testUserControl_016 = new TestUserControl_016() { Dock = DockStyle.Fill };
        private TestUserControl_017 testUserControl_017 = new TestUserControl_017() { Dock = DockStyle.Fill };
        private TestUserControl_018 testUserControl_018 = new TestUserControl_018() { Dock = DockStyle.Fill };
        private TestUserControl_019 testUserControl_019 = new TestUserControl_019() { Dock = DockStyle.Fill };
        private TestUserControl_020 testUserControl_020 = new TestUserControl_020() { Dock = DockStyle.Fill };

        private UserProfileEntity entity = new UserProfileEntity();
        private UserAccountEntity entity1 = new UserAccountEntity();

        private IEnumerable<QuestionEntity> questions = new List<QuestionEntity>();
        private IEnumerable<string> answers = new List<string>();
        private IEnumerable<QuestionDataTransfer> questionDataTransfers = new List<QuestionDataTransfer>();

        private UserProfileDataTransfer userProfileDataTransfer = new UserProfileDataTransfer();


    }
}