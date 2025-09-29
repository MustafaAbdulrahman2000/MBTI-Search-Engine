using MBTI_Search_Engine.Enums;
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

namespace MBTI_Search_Engine.Forms.Stage_1
{
    public partial class MessageForm : Form
    {
        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int HTCAPTION = 0x2;

        public MessageForm()
        {
            InitializeComponent();
        }
        public MessageForm(string message, MessageFormEnum option)
        {
            InitializeComponent();

            SetIcon(option);
            SetMessage(message);
        }

        private void SetIcon(MessageFormEnum option)
        {
            if (option == MessageFormEnum.InformationMessage)
            {
                MessageForm_PictureBox_MessageIcon.Image = Image.FromFile(@"C:\Users\techno lab\source\repos\.Net projects\MBTI_Search_Engine\Images\Transactions Icons\Information Icon.jpg");
            }
            else
            {
                MessageForm_PictureBox_MessageIcon.Image = Image.FromFile(@"C:\Users\techno lab\source\repos\.Net projects\MBTI_Search_Engine\Images\Transactions Icons\Error Icon.png");
            }
        }
        private void SetMessage(string message)
        {
            MessageForm_Label_MessageText.Text = message;
        }
        private void MessageForm_Load(object sender, EventArgs e)
        {
            
        }
        private void MessageForm_PictureBox_Close_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void MessageForm_PictureBox_Minimize_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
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
