namespace MBTI_Search_Engine.UserControls.Stage_3
{
    partial class SearchEngineUserControl_001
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SearchEngineUserControl_001));
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.FicControl_DataGridView = new System.Windows.Forms.DataGridView();
            this.characterIdDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.characterIconDataGridViewImageColumn = new System.Windows.Forms.DataGridViewImageColumn();
            this.characterNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.characterGenderDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.characterAnimeNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.typeCodeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.fictionalCharacterDataTransferBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.panel3 = new System.Windows.Forms.Panel();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.panel4 = new System.Windows.Forms.Panel();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.FicControl_ComboBox_Filter = new System.Windows.Forms.ComboBox();
            this.FicControl_TextBox_Search = new System.Windows.Forms.TextBox();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.FicControl_DataGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fictionalCharacterDataTransferBindingSource)).BeginInit();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            this.panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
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
            this.label1.Location = new System.Drawing.Point(249, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(203, 30);
            this.label1.TabIndex = 1;
            this.label1.Text = "محرك بحث الأنماط";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel2.Controls.Add(this.FicControl_DataGridView);
            this.panel2.Location = new System.Drawing.Point(12, 142);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(676, 323);
            this.panel2.TabIndex = 1;
            // 
            // FicControl_DataGridView
            // 
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.LightGray;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("El Messiri", 9.749999F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.LightSlateGray;
            dataGridViewCellStyle1.Padding = new System.Windows.Forms.Padding(5);
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            this.FicControl_DataGridView.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.FicControl_DataGridView.AutoGenerateColumns = false;
            this.FicControl_DataGridView.BackgroundColor = System.Drawing.Color.LightSlateGray;
            this.FicControl_DataGridView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.FicControl_DataGridView.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.FicControl_DataGridView.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("El Messiri", 9.749999F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(5);
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.FicControl_DataGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.FicControl_DataGridView.ColumnHeadersHeight = 50;
            this.FicControl_DataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.characterIdDataGridViewTextBoxColumn,
            this.characterIconDataGridViewImageColumn,
            this.characterNameDataGridViewTextBoxColumn,
            this.characterGenderDataGridViewTextBoxColumn,
            this.characterAnimeNameDataGridViewTextBoxColumn,
            this.typeCodeDataGridViewTextBoxColumn});
            this.FicControl_DataGridView.Cursor = System.Windows.Forms.Cursors.Hand;
            this.FicControl_DataGridView.DataSource = this.fictionalCharacterDataTransferBindingSource;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("El Messiri", 9.749999F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.LightSlateGray;
            dataGridViewCellStyle3.Padding = new System.Windows.Forms.Padding(5);
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.FicControl_DataGridView.DefaultCellStyle = dataGridViewCellStyle3;
            this.FicControl_DataGridView.Location = new System.Drawing.Point(15, 16);
            this.FicControl_DataGridView.Name = "FicControl_DataGridView";
            this.FicControl_DataGridView.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.FicControl_DataGridView.RowHeadersWidth = 130;
            this.FicControl_DataGridView.RowTemplate.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.FicControl_DataGridView.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("El Messiri", 9.749999F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.FicControl_DataGridView.RowTemplate.DefaultCellStyle.ForeColor = System.Drawing.Color.LightSlateGray;
            this.FicControl_DataGridView.RowTemplate.DefaultCellStyle.Padding = new System.Windows.Forms.Padding(5);
            this.FicControl_DataGridView.RowTemplate.DefaultCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            this.FicControl_DataGridView.RowTemplate.DividerHeight = 5;
            this.FicControl_DataGridView.RowTemplate.Height = 50;
            this.FicControl_DataGridView.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.FicControl_DataGridView.Size = new System.Drawing.Size(643, 292);
            this.FicControl_DataGridView.TabIndex = 0;
            this.FicControl_DataGridView.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.FicControl_DataGridView_CellContentClick);
            this.FicControl_DataGridView.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.FicControl_DataGridView_CellDoubleClick);
            // 
            // characterIdDataGridViewTextBoxColumn
            // 
            this.characterIdDataGridViewTextBoxColumn.DataPropertyName = "CharacterId";
            this.characterIdDataGridViewTextBoxColumn.HeaderText = "رقم الشخصية";
            this.characterIdDataGridViewTextBoxColumn.Name = "characterIdDataGridViewTextBoxColumn";
            // 
            // characterIconDataGridViewImageColumn
            // 
            this.characterIconDataGridViewImageColumn.DataPropertyName = "CharacterIcon";
            this.characterIconDataGridViewImageColumn.HeaderText = "صورة الشخصية";
            this.characterIconDataGridViewImageColumn.Name = "characterIconDataGridViewImageColumn";
            // 
            // characterNameDataGridViewTextBoxColumn
            // 
            this.characterNameDataGridViewTextBoxColumn.DataPropertyName = "CharacterName";
            this.characterNameDataGridViewTextBoxColumn.HeaderText = "اسم الشخصية";
            this.characterNameDataGridViewTextBoxColumn.Name = "characterNameDataGridViewTextBoxColumn";
            // 
            // characterGenderDataGridViewTextBoxColumn
            // 
            this.characterGenderDataGridViewTextBoxColumn.DataPropertyName = "CharacterGender";
            this.characterGenderDataGridViewTextBoxColumn.HeaderText = "نوع الشخصية";
            this.characterGenderDataGridViewTextBoxColumn.Name = "characterGenderDataGridViewTextBoxColumn";
            // 
            // characterAnimeNameDataGridViewTextBoxColumn
            // 
            this.characterAnimeNameDataGridViewTextBoxColumn.DataPropertyName = "CharacterAnimeName";
            this.characterAnimeNameDataGridViewTextBoxColumn.HeaderText = "اسم الأنمي";
            this.characterAnimeNameDataGridViewTextBoxColumn.Name = "characterAnimeNameDataGridViewTextBoxColumn";
            // 
            // typeCodeDataGridViewTextBoxColumn
            // 
            this.typeCodeDataGridViewTextBoxColumn.DataPropertyName = "TypeCode";
            this.typeCodeDataGridViewTextBoxColumn.HeaderText = "نمط الشخصية";
            this.typeCodeDataGridViewTextBoxColumn.Name = "typeCodeDataGridViewTextBoxColumn";
            // 
            // fictionalCharacterDataTransferBindingSource
            // 
            this.fictionalCharacterDataTransferBindingSource.DataSource = typeof(MBTI_Search_Engine.DataTransfer.FictionalCharacterDataTransfer);
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel3.Controls.Add(this.pictureBox4);
            this.panel3.Controls.Add(this.pictureBox3);
            this.panel3.Controls.Add(this.button2);
            this.panel3.Controls.Add(this.button1);
            this.panel3.Location = new System.Drawing.Point(12, 485);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(676, 84);
            this.panel3.TabIndex = 2;
            // 
            // pictureBox4
            // 
            this.pictureBox4.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pictureBox4.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pictureBox4.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox4.Image")));
            this.pictureBox4.Location = new System.Drawing.Point(237, 20);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(39, 47);
            this.pictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox4.TabIndex = 5;
            this.pictureBox4.TabStop = false;
            // 
            // pictureBox3
            // 
            this.pictureBox3.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pictureBox3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pictureBox3.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox3.Image")));
            this.pictureBox3.Location = new System.Drawing.Point(455, 20);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(39, 47);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox3.TabIndex = 4;
            this.pictureBox3.TabStop = false;
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.Goldenrod;
            this.button2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button2.FlatAppearance.BorderSize = 0;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Font = new System.Drawing.Font("El Messiri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.button2.ForeColor = System.Drawing.Color.White;
            this.button2.Location = new System.Drawing.Point(237, 20);
            this.button2.Name = "button2";
            this.button2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.button2.Size = new System.Drawing.Size(203, 47);
            this.button2.TabIndex = 1;
            this.button2.Text = "تعديل";
            this.button2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.MediumAquamarine;
            this.button1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("El Messiri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(455, 20);
            this.button1.Name = "button1";
            this.button1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.button1.Size = new System.Drawing.Size(203, 47);
            this.button1.TabIndex = 0;
            this.button1.Text = "إضافة";
            this.button1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel4.Controls.Add(this.pictureBox2);
            this.panel4.Controls.Add(this.pictureBox1);
            this.panel4.Controls.Add(this.FicControl_ComboBox_Filter);
            this.panel4.Controls.Add(this.FicControl_TextBox_Search);
            this.panel4.Location = new System.Drawing.Point(12, 66);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(676, 60);
            this.panel4.TabIndex = 3;
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.Color.White;
            this.pictureBox2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(20, 20);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(23, 21);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 3;
            this.pictureBox2.TabStop = false;
            this.pictureBox2.Click += new System.EventHandler(this.pictureBox2_Click_1);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Goldenrod;
            this.pictureBox1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(622, 13);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(36, 37);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            // 
            // FicControl_ComboBox_Filter
            // 
            this.FicControl_ComboBox_Filter.Font = new System.Drawing.Font("El Messiri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.FicControl_ComboBox_Filter.FormattingEnabled = true;
            this.FicControl_ComboBox_Filter.Items.AddRange(new object[] {
            "اسم الشخصية",
            "نوع الشخصية",
            "اسم الأنمي",
            "نمط الشخصية"});
            this.FicControl_ComboBox_Filter.Location = new System.Drawing.Point(383, 13);
            this.FicControl_ComboBox_Filter.Name = "FicControl_ComboBox_Filter";
            this.FicControl_ComboBox_Filter.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.FicControl_ComboBox_Filter.Size = new System.Drawing.Size(233, 37);
            this.FicControl_ComboBox_Filter.TabIndex = 1;
            this.FicControl_ComboBox_Filter.Text = " ترشيح الشخصيات ";
            this.FicControl_ComboBox_Filter.TextChanged += new System.EventHandler(this.FicControl_ComboBox_Filter_TextChanged);
            // 
            // FicControl_TextBox_Search
            // 
            this.FicControl_TextBox_Search.Font = new System.Drawing.Font("El Messiri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.FicControl_TextBox_Search.Location = new System.Drawing.Point(15, 13);
            this.FicControl_TextBox_Search.Multiline = true;
            this.FicControl_TextBox_Search.Name = "FicControl_TextBox_Search";
            this.FicControl_TextBox_Search.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.FicControl_TextBox_Search.Size = new System.Drawing.Size(336, 36);
            this.FicControl_TextBox_Search.TabIndex = 0;
            this.FicControl_TextBox_Search.Text = "ادخل اسم الشخصية";
            this.FicControl_TextBox_Search.TextChanged += new System.EventHandler(this.FicControl_TextBox_Search_TextChanged);
            // 
            // SearchEngineUserControl_001
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "SearchEngineUserControl_001";
            this.Size = new System.Drawing.Size(703, 582);
            this.Load += new System.EventHandler(this.SearchEngineUserControl_001_Load);
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.FicControl_DataGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fictionalCharacterDataTransferBindingSource)).EndInit();
            this.panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Panel panel2;
        private DataGridView FicControl_DataGridView;
        private Panel panel3;
        private PictureBox pictureBox4;
        private PictureBox pictureBox3;
        private Button button2;
        private Button button1;
        private Panel panel4;
        private PictureBox pictureBox2;
        private PictureBox pictureBox1;
        private ComboBox FicControl_ComboBox_Filter;
        private TextBox FicControl_TextBox_Search;
        private DataGridViewTextBoxColumn characterIdDataGridViewTextBoxColumn;
        private DataGridViewImageColumn characterIconDataGridViewImageColumn;
        private DataGridViewTextBoxColumn characterNameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn characterGenderDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn characterAnimeNameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn typeCodeDataGridViewTextBoxColumn;
        private BindingSource fictionalCharacterDataTransferBindingSource;
    }
}
