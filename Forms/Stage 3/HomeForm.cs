using MBTI_Search_Engine.Data;
using MBTI_Search_Engine.DataTransfer;
using MBTI_Search_Engine.Logic.StaticClasses;
using MBTI_Search_Engine.Logic.TransferClasses;
using MBTI_Search_Engine.UserControls.Stage_2;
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

namespace MBTI_Search_Engine.Forms.Stage_3
{
    public partial class HomeForm : Form
    {
        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int HTCAPTION = 0x2;

        public UserProfileDataTransfer Transfer
        {
            get
            {
                return transfer;
            }
            set
            {
                transfer = value;
            }
        }
        public TypeEntity Type
        {
            get
            {
                return type;
            }
            set
            {
                type = value;
            }
        }
        public TypeDetailsEntity Details
        {
            get
            {
                return details;
            }
            set
            {
                details = value;
            }
        }
        public UserProfileEntity Entity1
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
        public UserAccountEntity Entity2
        {
            get
            {
                return entity2; 
            }
            set 
            {
                entity2 = value;
            }
        }
        public decimal[] Ratios
        {
            get
            {
                return ratios;
            }
            set 
            {
                ratios = value;
            }
        }

        public HomeForm()
        {
            InitializeComponent();
            InitializeHome();

            testResultsUserControl.BringToFront();
        }
        public HomeForm(UserProfileDataTransfer transfer, TypeEntity type)
        {
            InitializeComponent();

            Transfer = transfer;
            Type = type;
            Ratios = TestResultPresenter.RetrieveRatios(Transfer.UserId);

            InitializeHome();

            testResultsUserControl.BringToFront();
        }
        public HomeForm(UserProfileDataTransfer transfer, TypeEntity type, decimal[] ratios)
        {
            InitializeComponent();

            Transfer = transfer;
            Type = type;
            Ratios = ratios;

            InitializeHome();
          
            testResultsUserControl.BringToFront();
        }

        private void InitializeHome()
        {
            HomeForm_Panel_Main.Controls.Add(testResultsUserControl);
            HomeForm_Panel_Main.Controls.Add(typeDetailsUserControl_001);
            HomeForm_Panel_Main.Controls.Add(typeDetailsUserControl_002);
            HomeForm_Panel_Main.Controls.Add(typeDetailsUserControl_003);

            HomeForm_Panel_Main.Controls.Add(typeDetailsUserControl_004);
            HomeForm_Panel_Main.Controls.Add(typeDetailsUserControl_005);
            HomeForm_Panel_Main.Controls.Add(typeDetailsUserControl_006);
            HomeForm_Panel_Main.Controls.Add(typeDetailsUserControl_007);

            HomeForm_Panel_Main.Controls.Add(typeDetailsUserControl_008);
            HomeForm_Panel_Main.Controls.Add(typeDetailsUserControls_009);
            HomeForm_Panel_Main.Controls.Add(searchEngineUserControl_000);
            HomeForm_Panel_Main.Controls.Add(searchEngineUserControl_001);
            HomeForm_Panel_Main.Controls.Add(searchEngineUserControl_002);

            HomeForm_Panel_Main.Controls.Add(comparisonUserControl);
            HomeForm_Panel_Main.Controls.Add(profileUserControl_001);
            HomeForm_Panel_Main.Controls.Add(profileUserControl_002);
            HomeForm_Panel_Main.Controls.Add(profileUserControl_003);
        }
        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }
        private void button1_Click(object sender, EventArgs e)
        {
            testResultsUserControl.BringToFront();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            typeDetailsUserControl_001.BringToFront();
        }
        private void button3_Click(object sender, EventArgs e)
        {
            searchEngineUserControl_000.BringToFront();
        }
        private void button5_Click(object sender, EventArgs e)
        {
            comparisonUserControl.BringToFront();
        }
        private void button4_Click(object sender, EventArgs e)
        {
            profileUserControl_001.BringToFront();
        }
        private void pictureBox4_Click(object sender, EventArgs e)
        {
            testResultsUserControl.BringToFront();
        }
        private void pictureBox5_Click(object sender, EventArgs e)
        {
            typeDetailsUserControl_001.BringToFront();
        }
        private void pictureBox6_Click(object sender, EventArgs e)
        {
            searchEngineUserControl_000.BringToFront();
        }
        private void pictureBox7_Click(object sender, EventArgs e)
        {
            comparisonUserControl.BringToFront();
        }
        private void pictureBox8_Click(object sender, EventArgs e)
        {
            profileUserControl_001.BringToFront();
        }
        private void pictureBox3_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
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
        private void HomeForm_PictureBox_Close_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
