using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MBTI_Search_Engine.Data;
using MBTI_Search_Engine.DataTransfer;
using MBTI_Search_Engine.UserControls.Stage_1;
using MBTI_Search_Engine.UserControls.Stage_2;
using System.Runtime.InteropServices;

namespace MBTI_Search_Engine.Forms.Stage_1
{
    public partial class HomeForm : Form
    {
        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int HTCAPTION = 0x2;

        public UserProfileEntity Entity
        {
            get
            {
                return entity;
            }
            set
            {
                entity = value;
            }
        }
        public UserAccountEntity Entity1
        {
            get 
            {
                return entity1;
            }        
            set
            {
                entity1 = value;
            }
        }
        public UserProfileDataTransfer Transfer 
        {
            get
            {
                return userProfileDataTransfer;
            }
            set 
            {
                userProfileDataTransfer = value;
            }
        }
        public IEnumerable<QuestionEntity> Questions
        {
            get
            {
                return questions;
            }          
            set
            {
                questions = value;
            }
        }
        public IEnumerable<string> Answers
        {
            get 
            {
                return answers; 
            }
            set 
            {
                answers = value;
            }
        }
        public IEnumerable<QuestionDataTransfer> QuestionDataTransfers
        {
            get
            {
                return questionDataTransfers;
            }         
            set
            {
                questionDataTransfers = value;
            }
        }

        public HomeForm()
        {
            InitializeComponent();
            InitializeHome();

            homeUserControl.BringToFront();
        }

        private void InitializeHome()
        {
            HomeForm_Panel_Main.Controls.Add(homeUserControl);
            HomeForm_Panel_Main.Controls.Add(informationUserControl);
            HomeForm_Panel_Main.Controls.Add(userManualUserControl);
            HomeForm_Panel_Main.Controls.Add(loginUserControl);
            HomeForm_Panel_Main.Controls.Add(registerationUserControl_001);
            HomeForm_Panel_Main.Controls.Add(registerationUserControl_002);
            HomeForm_Panel_Main.Controls.Add(registerationUserControl_003);
            HomeForm_Panel_Main.Controls.Add(testUserControl_001);
            HomeForm_Panel_Main.Controls.Add(testUserControl_002);
            HomeForm_Panel_Main.Controls.Add(testUserControl_003);
            HomeForm_Panel_Main.Controls.Add(testUserControl_004);
            HomeForm_Panel_Main.Controls.Add(testUserControl_005);
            HomeForm_Panel_Main.Controls.Add(testUserControl_006);
            HomeForm_Panel_Main.Controls.Add(testUserControl_007);
            HomeForm_Panel_Main.Controls.Add(testUserControl_008);
            HomeForm_Panel_Main.Controls.Add(testUserControl_009);
            HomeForm_Panel_Main.Controls.Add(testUserControl_010);
            HomeForm_Panel_Main.Controls.Add(testUserControl_011);
            HomeForm_Panel_Main.Controls.Add(testUserControl_012);
            HomeForm_Panel_Main.Controls.Add(testUserControl_013);
            HomeForm_Panel_Main.Controls.Add(testUserControl_014);
            HomeForm_Panel_Main.Controls.Add(testUserControl_015);
            HomeForm_Panel_Main.Controls.Add(testUserControl_016);
            HomeForm_Panel_Main.Controls.Add(testUserControl_017);
            HomeForm_Panel_Main.Controls.Add(testUserControl_018);
            HomeForm_Panel_Main.Controls.Add(testUserControl_019);
            HomeForm_Panel_Main.Controls.Add(testUserControl_020);
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }
        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }
        private void HomePage_ControlLabels_Label1_Click(object sender, EventArgs e)
        {

        }
        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
        private void panel3_Paint_1(object sender, PaintEventArgs e)
        {

        }
        private void button2_Click(object sender, EventArgs e)
        {
            userManualUserControl.BringToFront();
        }
        private void pictureBox5_Click(object sender, EventArgs e)
        {
            userManualUserControl.BringToFront();
        }
        private void HomeForm_Load(object sender, EventArgs e)
        {

        }
        private void button1_Click(object sender, EventArgs e)
        {
            informationUserControl.BringToFront();
        }
        private void HomeForm_Button_LogIn_Click(object sender, EventArgs e)
        {
            loginUserControl.BringToFront();
        }
        private void HomeForm_Button_Registeration_Click(object sender, EventArgs e)
        {
            registerationUserControl_001.BringToFront();
        }
        private void HomeForm_PictureBox_MBTIInformation_Click(object sender, EventArgs e)
        {
            informationUserControl.BringToFront();
        }
        private void HomeForm_PictureBox_LogIn_Click(object sender, EventArgs e)
        {
            loginUserControl.BringToFront();
        }
        private void HomeForm_PictureBox_Registeration_Click(object sender, EventArgs e)
        {
            registerationUserControl_001.BringToFront();
        }
        private void panel2_Paint(object sender, PaintEventArgs e)
        {
        }
        private void HomeForm_PictureBox_Minimize_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
        }
        private void HomeForm_PictureBox_Close_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void HomeForm_PictureBox_Close_MouseHover(object sender, EventArgs e)
        {
            HomeForm_PictureBox_Close.BackColor = Color.IndianRed;
        }
        private void HomeForm_PictureBox_Minimize_MouseHover(object sender, EventArgs e)
        {
            HomeForm_PictureBox_Minimize.BackColor = Color.Khaki;
        }
        private void HomeForm_PictureBox_Close_MouseLeave(object sender, EventArgs e)
        {
            HomeForm_PictureBox_Close.BackColor = Color.LightGray;
        }
        private void HomeForm_PictureBox_Minimize_MouseLeave(object sender, EventArgs e)
        {
            HomeForm_PictureBox_Minimize.BackColor = Color.LightGray;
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
