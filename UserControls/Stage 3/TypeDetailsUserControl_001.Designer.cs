namespace MBTI_Search_Engine.UserControls.Stage_3
{
    partial class TypeDetailsUserControl_001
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TypeDetailsUserControl_001));
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panel3 = new System.Windows.Forms.Panel();
            this.TypeDetailsControl_Label_Description = new System.Windows.Forms.Label();
            this.TypeDetailsControl_PictureBox_Next = new System.Windows.Forms.PictureBox();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.TypeDetailsControl_PictureBox_Next)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(703, 48);
            this.panel1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("El Messiri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label1.ForeColor = System.Drawing.Color.LightSlateGray;
            this.label1.Location = new System.Drawing.Point(231, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(240, 30);
            this.label1.TabIndex = 1;
            this.label1.Text = "اعرف نمطك";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.pictureBox1);
            this.panel2.Location = new System.Drawing.Point(18, 65);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(663, 91);
            this.panel2.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.IndianRed;
            this.label2.Font = new System.Drawing.Font("El Messiri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(325, 16);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(240, 60);
            this.label2.TabIndex = 2;
            this.label2.Text = "الوصف العام للنمط";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(585, 16);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(60, 60);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel3.Controls.Add(this.TypeDetailsControl_Label_Description);
            this.panel3.Controls.Add(this.TypeDetailsControl_PictureBox_Next);
            this.panel3.Location = new System.Drawing.Point(18, 174);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(663, 391);
            this.panel3.TabIndex = 3;
            // 
            // TypeDetailsControl_Label_Description
            // 
            this.TypeDetailsControl_Label_Description.Font = new System.Drawing.Font("El Messiri", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.TypeDetailsControl_Label_Description.ForeColor = System.Drawing.SystemColors.ControlText;
            this.TypeDetailsControl_Label_Description.Location = new System.Drawing.Point(14, 22);
            this.TypeDetailsControl_Label_Description.Name = "TypeDetailsControl_Label_Description";
            this.TypeDetailsControl_Label_Description.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.TypeDetailsControl_Label_Description.Size = new System.Drawing.Size(631, 323);
            this.TypeDetailsControl_Label_Description.TabIndex = 2;
            this.TypeDetailsControl_Label_Description.Text = "1";
            // 
            // TypeDetailsControl_PictureBox_Next
            // 
            this.TypeDetailsControl_PictureBox_Next.BackColor = System.Drawing.Color.MediumAquamarine;
            this.TypeDetailsControl_PictureBox_Next.Cursor = System.Windows.Forms.Cursors.Hand;
            this.TypeDetailsControl_PictureBox_Next.Image = ((System.Drawing.Image)(resources.GetObject("TypeDetailsControl_PictureBox_Next.Image")));
            this.TypeDetailsControl_PictureBox_Next.Location = new System.Drawing.Point(3, 359);
            this.TypeDetailsControl_PictureBox_Next.Name = "TypeDetailsControl_PictureBox_Next";
            this.TypeDetailsControl_PictureBox_Next.Size = new System.Drawing.Size(99, 29);
            this.TypeDetailsControl_PictureBox_Next.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.TypeDetailsControl_PictureBox_Next.TabIndex = 3;
            this.TypeDetailsControl_PictureBox_Next.TabStop = false;
            this.TypeDetailsControl_PictureBox_Next.Click += new System.EventHandler(this.pictureBox2_Click);
            this.TypeDetailsControl_PictureBox_Next.MouseLeave += new System.EventHandler(this.TypeDetailsControl_PictureBox_Next_MouseLeave);
            this.TypeDetailsControl_PictureBox_Next.MouseHover += new System.EventHandler(this.pictureBox2_MouseHover);
            // 
            // TypeDetailsUserControl_001
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "TypeDetailsUserControl_001";
            this.Size = new System.Drawing.Size(703, 582);
            this.Load += new System.EventHandler(this.TypeDetailsUserControl_001_Load);
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.TypeDetailsControl_PictureBox_Next)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Panel panel2;
        private Label label2;
        private PictureBox pictureBox1;
        private Panel panel3;
        private Label TypeDetailsControl_Label_Description;
        private PictureBox TypeDetailsControl_PictureBox_Next;
    }
}
