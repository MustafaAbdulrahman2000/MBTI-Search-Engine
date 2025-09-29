using MBTI_Search_Engine.Logic.StaticClasses;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace MBTI_Search_Engine.Forms.Stage_3.ComparisonForms
{
    public partial class ComparisonForm_001 : Form
    {
        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int HTCAPTION = 0x2;

        public int count    = 1;
        public string title = "";

        public Label ComparisonNumber
        {
            get
            {
                return ComparisonForm_Label_ComparisonNumber;
            }
            set
            {
                ComparisonForm_Label_ComparisonNumber = value;
            }
        }

        public ComparisonForm_001()
        {
            InitializeComponent();
        }
        public ComparisonForm_001(int comparison)
        {
            InitializeComponent();

            count = comparison;
            title = ComparisonHandler.GetComparisonTitle(count);

            ComparisonForm_Panel_Main.Controls.Add(comparisonUserControl_001);
            ComparisonForm_Panel_Main.Controls.Add(comparisonUserControl_002);
            ComparisonForm_Panel_Main.Controls.Add(comparisonUserControl_003);
            ComparisonForm_Panel_Main.Controls.Add(comparisonUserControl_004);

            comparisonUserControl_001.BringToFront();
        }

        private void ComparisonForm_001_Load(object sender, EventArgs e)
        {
            
        }
        private void pictureBox1_Click(object sender, EventArgs e)
        {
        }
        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }
        private void pictureBox5_Click(object sender, EventArgs e)
        {
        }
        private void panel5_Paint(object sender, PaintEventArgs e)
        {

        }
        private void pictureBox5_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
        private void pictureBox6_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
        }
        private void pictureBox5_MouseHover(object sender, EventArgs e)
        {
            ComparisonForm_PictureBox_Close.BackColor = Color.IndianRed;
        }
        private void ComparisonForm_PictureBox_Minimize_MouseHover(object sender, EventArgs e)
        {
            ComparisonForm_PictureBox_Minimize.BackColor = Color.Khaki;
        }
        private void ComparisonForm_PictureBox_Close_MouseLeave(object sender, EventArgs e)
        {
            ComparisonForm_PictureBox_Close.BackColor = Color.White;
        }
        private void ComparisonForm_PictureBox_Minimize_MouseLeave(object sender, EventArgs e)
        {
            ComparisonForm_PictureBox_Minimize.BackColor = Color.White;
        }
        [DllImport("User32.dll")]
        public static extern bool ReleaseCapture();
        [DllImport("User32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        private void OnMouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0);
            }
        }
    }
}
