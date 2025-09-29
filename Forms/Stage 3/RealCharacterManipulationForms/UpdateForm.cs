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
    public partial class UpdateForm : Form
    {
        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int HTCAPTION = 0x2;

        public int id  = 0;
        public string gender = "";

        public UpdateForm()
        {
            InitializeComponent();
        }
        public UpdateForm(CharacterRealEntity entity)
        {
            InitializeComponent();
            SetInformation(entity);
        }

        private void ShowMessage(string text, MessageFormEnum option)
        {
            MessageForm message = new MessageForm(text, option);
            message.Show();
        }
        private void SetInformation(CharacterRealEntity entity)
        {
            id = entity.CharacterId;

            var ms = new MemoryStream(entity.CharacterIcon);

            RealForm_PictureBox_CharacterIcon.Image = Image.FromStream(ms);
            RealForm_TextBox_CharacterName.Text = entity.CharacterName;
            RealForm_TextBox_BirthPlace.Text = entity.CharacterBirthPlace;
            RealForm_DateTimePicker_BirthDate.Value = entity.CharacterBirthDate;
            RealForm_DateTimePicker_DieDate.Value = entity.CharacterDieDate;
            RealForm_ComboBox_CharacterCategory.Text = entity.CharacterCategory;
            RealForm_ComboBox_CharacterType.Text = SearchEngineHandler.GetType(entity.Type);

            if (entity.CharacterGender == "أنثى")
                RealForm_RadioButton_Female.Checked = true;
            else
                RealForm_RadioButton_Male.Checked = true;
        }
        private void UpdateForm_Load(object sender, EventArgs e)
        {
           
        }
        private void RealForm_PictureBox_Close_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void RealForm_PictureBox_Male_Click(object sender, EventArgs e)
        {
            gender = "ذكر";
            RealForm_RadioButton_Male.Checked = true;
        }
        private void RealForm_RadioButton_Male_CheckedChanged(object sender, EventArgs e)
        {
            gender = "ذكر";
        }
        private void RealForm_PictureBox_Female_Click(object sender, EventArgs e)
        {
            gender = "أنثى";
            RealForm_RadioButton_Female.Checked = true;
        }
        private void RealForm_RadioButton_Female_CheckedChanged(object sender, EventArgs e)
        {
            gender = "أنثى";
        }
        private void RealForm_Button_Update_Click(object sender, EventArgs e)
        {   
            var image = RealForm_PictureBox_CharacterIcon.Image;
            var ms = new MemoryStream();
            image.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);

            DatabaseConnector.UpdateEntity(new RealCharacterBehavior()
            {
                Entity = new CharacterRealEntity()
                {
                    CharacterId =  id,
                    CharacterName = RealForm_TextBox_CharacterName.Text,
                    CharacterBirthPlace = RealForm_TextBox_BirthPlace.Text,
                    CharacterBirthDate = RealForm_DateTimePicker_BirthDate.Value,
                    CharacterDieDate = RealForm_DateTimePicker_DieDate.Value,
                    CharacterCategory = RealForm_ComboBox_CharacterCategory.Text,
                    Type = SearchEngineHandler.GetType(RealForm_ComboBox_CharacterType.Text),
                    CharacterGender = gender,
                    CharacterIcon = ms.ToArray()
                }
            });

            ShowMessage("تم تعديل معلومات الشخصية بنجاح.", MessageFormEnum.InformationMessage);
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
        private void RealForm_PictureBox_Minimize_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
        }
        private void RealForm_PictureBox_Close_MouseHover(object sender, EventArgs e)
        {
            RealForm_PictureBox_Close.BackColor = Color.IndianRed;
        }
        private void RealForm_PictureBox_Minimize_MouseHover(object sender, EventArgs e)
        {
            RealForm_PictureBox_Close.BackColor = Color.Khaki;
        }
        private void RealForm_PictureBox_Close_MouseLeave(object sender, EventArgs e)
        {
            RealForm_PictureBox_Close.BackColor = Color.White;
        }
        private void RealForm_PictureBox_Minimize_MouseLeave(object sender, EventArgs e)
        {
            RealForm_PictureBox_Close.BackColor = Color.White;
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
