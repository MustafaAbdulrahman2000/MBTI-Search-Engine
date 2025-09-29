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

namespace MBTI_Search_Engine.Forms.Stage_3.FictionalCharacterManipulationForms
{
    public partial class UpdateForm : Form
    {
        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int HTCAPTION = 0x2;
        public int id = 0;

        public string gender = "";

        public UpdateForm()
        {
            InitializeComponent();
        }
        public UpdateForm(CharacterFictionalEntity entity)
        {
            InitializeComponent();
            SetInformation(entity);
        }

        private void ShowMessage_01(string text, MessageFormEnum option)
        {
            var form = this;

            MessageForm messageForm = new MessageForm(text, option);

            messageForm.ShowDialog();
            messageForm = null;

            form.Show();
        }
        private void ShowMessage_00(string text, MessageFormEnum option)
        {
            MessageForm message = new MessageForm(text, option);
            message.Show();
        }
        private void SetInformation(CharacterFictionalEntity entity)
        {
            id = entity.CharacterId;

            var ms = new MemoryStream(entity.CharacterIcon);

            FicForm_PictureBox_CharacterIcon.Image = Image.FromStream(ms);
            FicForm_TextBox_CharacterName.Text = entity.CharacterName;
            FicForm_TextBox_CharacterAnimeName.Text = entity.CharacterAnimeName;
            FicForm_ComboBox_CharacterType.Text = SearchEngineHandler.GetType(entity.Type);

            if (entity.CharacterGender == "ذكر")
                FicForm_RadioButton_Male.Checked = true;
            else
                FicForm_RadioButton_Female.Checked = true;
        }
        private void UpdateForm_Load(object sender, EventArgs e)
        {

        }
        private void label6_Click(object sender, EventArgs e)
        {

        }
        private void pictureBox5_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void FicForm_PictureBox_Male_Click(object sender, EventArgs e)
        {
            gender = "ذكر";
            FicForm_RadioButton_Male.Checked = true;
        }
        private void FicForm_PictureBox_Female_Click(object sender, EventArgs e)
        {
            gender = "أنثى";
            FicForm_RadioButton_Female.Checked = true;
        }
        private void FicForm_PictureBox_CharacterIcon_Click(object sender, EventArgs e)
        {
            OpenFileDialog open = new OpenFileDialog();
            open.Filter = "*Image files (*.jpg; *.jpeg; *.png;)|*.jpg; *.jpeg; *.png;";

            if (open.ShowDialog() == DialogResult.OK)
            {
                FicForm_PictureBox_CharacterIcon.Image = Image.FromFile(open.FileName);
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            var image = FicForm_PictureBox_CharacterIcon.Image;
            var ms = new MemoryStream();
            image.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);

            DatabaseConnector.UpdateEntity(new FictionalCharacterBehavior()
            {
                Entity = new CharacterFictionalEntity()
                {
                    CharacterId = id,
                    CharacterName = FicForm_TextBox_CharacterName.Text,
                    CharacterAnimeName = FicForm_TextBox_CharacterAnimeName.Text,
                    CharacterGender = gender,
                    CharacterIcon = ms.ToArray(),
                    Type = SearchEngineHandler.GetType(FicForm_ComboBox_CharacterType.Text)
                }
            });

            ShowMessage_00("تم تعديل معلومات الشخصية بنجاح.", MessageFormEnum.InformationMessage);
        }
        private void pictureBox6_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
        }
        private void UpdateForm_PictureBox_Close_MouseHover(object sender, EventArgs e)
        {
            UpdateForm_PictureBox_Close.BackColor = Color.IndianRed;
        }
        private void UpdateForm_PictureBox_Minimize_MouseHover(object sender, EventArgs e)
        {
            UpdateForm_PictureBox_Minimize.BackColor = Color.Khaki;
        }
        private void UpdateForm_PictureBox_Close_MouseLeave(object sender, EventArgs e)
        {
            UpdateForm_PictureBox_Close.BackColor = Color.White;
        }
        private void UpdateForm_PictureBox_Minimize_MouseLeave(object sender, EventArgs e)
        {
            UpdateForm_PictureBox_Minimize.BackColor = Color.White;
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
        private void FicForm_RadioButton_Male_CheckedChanged(object sender, EventArgs e)
        {
            gender = "ذكر";
        }
        private void FicForm_RadioButton_Female_CheckedChanged(object sender, EventArgs e)
        {
            gender = "أنثى";
        }
    }
}
