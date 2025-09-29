using MBTI_Search_Engine.Data;
using MBTI_Search_Engine.Enums;
using MBTI_Search_Engine.Forms.Stage_1;
using MBTI_Search_Engine.Logic.MainClasses;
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
using DatabaseConnector = MBTI_Search_Engine.Logic.StaticClasses.DatabaseConnector;

namespace MBTI_Search_Engine.Forms.Stage_3.RealCharacterManipulationForms
{
    public partial class AddForm : Form
    {
        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int HTCAPTION = 0x2;

        public string gender = "";

        public AddForm()
        {
            InitializeComponent();
        }

        private void ShowMessage_01(string text, MessageFormEnum option)
        {
            var parentForm = this;

            MessageForm messageForm = new MessageForm(text, option);

            messageForm.ShowDialog();
            messageForm = null;

            parentForm.Show();
        }
        private void ShowMessage_00(string text, MessageFormEnum option)
        {
            MessageForm message = new MessageForm(text, option);
            message.Show();
        }
        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
        private void AddForm_Load(object sender, EventArgs e)
        {

        }
        private void RealForm_PictureBox_Male_Click(object sender, EventArgs e)
        {
            gender = "ذكر";
            RealForm_RadioButton_Male1.Checked = true;
        }
        private void RealForm_RadioButton_Male_CheckedChanged(object sender, EventArgs e)
        {
        }
        private void RealForm_PictureBox_Female_Click(object sender, EventArgs e)
        {
            gender = "أنثى";
            RealForm_RadioButton_Female1.Checked = true;
        }
        private void RealForm_RadioButton_Female_CheckedChanged(object sender, EventArgs e)
        {
        }
        private void RealForm_PictureBox_CharacterIcon_Click(object sender, EventArgs e)
        {
            OpenFileDialog open = new OpenFileDialog();
            open.Filter = "*Image files (*.jpg; *.jpeg; *.png;)|*.jpg; *.jpeg; *.png;";

            if (open.ShowDialog() == DialogResult.OK)
            {
                RealForm_PictureBox_CharacterIcon.Image = Image.FromFile(open.FileName);
            }
        }
        private void RealForm_Button_Add_Click(object sender, EventArgs e)
        {
            var image = RealForm_PictureBox_CharacterIcon.Image;
            var ms = new MemoryStream();
            image.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);

            DatabaseConnector.AddEntity(new RealCharacterBehavior()
            {
                Entity = new CharacterRealEntity()
                {
                    CharacterId = DatabaseConnector.GetLastId(new RealCharacterBehavior()) + 1,
                    CharacterName = RealForm_TextBox_CharacterName.Text,
                    CharacterBirthPlace = RealForm_TextBox_BirthPlace.Text,
                    CharacterBirthDate = RealForm_DateTimePicker_BirthDate.Value,
                    CharacterDieDate = RealForm_DateTimePicker_DieDate.Value,
                    CharacterCategory = RealForm_ComboBox_CharacterCategory.Text,
                    CharacterGender = gender,
                    CharacterIcon = ms.ToArray(),
                    Type = SearchEngineHandler.GetType(RealForm_ComboBox_CharacterType.Text)
                }
            });

            ShowMessage_00("\r\nتم إضافة معلومات الشخصية بنجاح.", MessageFormEnum.InformationMessage);
        }
        private void pictureBox5_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void pictureBox6_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
        }
        private void AddForm_PictureBox_Close_MouseHover(object sender, EventArgs e)
        {
            AddForm_PictureBox_Close.BackColor = Color.IndianRed;
        }
        private void AddForm_PictureBox_Minimize_MouseHover(object sender, EventArgs e)
        {
            AddForm_PictureBox_Minimize.BackColor = Color.Khaki;
        }
        private void AddForm_PictureBox_Close_MouseLeave(object sender, EventArgs e)
        {
            AddForm_PictureBox_Close.BackColor = Color.White;
        }
        private void AddForm_PictureBox_Minimize_MouseLeave(object sender, EventArgs e)
        {
            AddForm_PictureBox_Minimize.BackColor = Color.White;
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
        private void RealForm_RadioButton_Male_CheckedChanged_1(object sender, EventArgs e)
        {
            gender = "ذكر";
        }
        private void RealForm_RadioButton_Female1_CheckedChanged(object sender, EventArgs e)
        {
            gender = "أنثى";
        }
    }
}
