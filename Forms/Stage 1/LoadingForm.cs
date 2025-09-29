using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MBTI_Search_Engine.Forms.Stage_3;
using System.Runtime.InteropServices;

namespace MBTI_Search_Engine.Forms.Stage_1
{
    public partial class LoadingForm : Form
    {
        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int HTCAPTION = 0x2;


        public LoadingForm()
        {
            InitializeComponent();
        }

        private void LoadingForm_Load(object sender, EventArgs e)
        {
            LoadingForm_Timer.Start();
        }
        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
        private void LoadingForm_Timer_Tick(object sender, EventArgs e)
        {
            if (LoadingForm_ProgressBar.Value < 100)
            {
                LoadingForm_ProgressBar.Value += 1;
                LoadingForm_Label_PercentageValue.Text = LoadingForm_ProgressBar.Value.ToString() + " %";
                
                if (LoadingForm_ProgressBar.Value < 25)
                {
                    LoadingForm_Label_PercentageValue.ForeColor = LoadingForm_Label_Title_001.BackColor;
                    LoadingForm_ProgressBar.ForeColor = LoadingForm_Label_Title_001.BackColor;
                }
                else if (LoadingForm_ProgressBar.Value < 50)
                {
                   LoadingForm_Label_PercentageValue.ForeColor = LoadingForm_Label_Title_002.BackColor;
                   LoadingForm_ProgressBar.ForeColor = LoadingForm_Label_Title_002.BackColor;
                }
                else if (LoadingForm_ProgressBar.Value < 75)
                {
                    LoadingForm_Label_PercentageValue.ForeColor = LoadingForm_Label_Title_003.BackColor;
                    LoadingForm_ProgressBar.ForeColor = LoadingForm_Label_Title_003.BackColor;
                }
                else
                {
                    LoadingForm_Label_PercentageValue.ForeColor = LoadingForm_Label_Title_004.BackColor;
                    LoadingForm_ProgressBar.ForeColor = LoadingForm_Label_Title_004.BackColor;
                }
            }
            else
            {
                LoadingForm_Timer.Stop();

                this.Hide();

                HomeForm homeForm = new HomeForm();
                homeForm.Show();
            
            }
        }
        private void LoadingForm_PictureBox_Minimize_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
        }
        private void LoadingForm_PictureBox_Close_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void LoadingForm_PictureBox_Close_MouseHover(object sender, EventArgs e)
        {
            LoadingForm_PictureBox_Close.BackColor = Color.IndianRed;
        }
        private void LoadingForm_PictureBox_Minimize_MouseHover(object sender, EventArgs e)
        {
            LoadingForm_PictureBox_Minimize.BackColor = Color.Khaki;
        }
        private void LoadingForm_PictureBox_Close_MouseLeave(object sender, EventArgs e)
        {
            LoadingForm_PictureBox_Close.BackColor = Color.LightGray;
        }
        private void LoadingForm_PictureBox_Minimize_MouseLeave(object sender, EventArgs e)
        {
            LoadingForm_PictureBox_Minimize.BackColor = Color.LightGray;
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

        private void LoadingForm_MouseDown(object sender, MouseEventArgs e)
        {

        }
    }
}
