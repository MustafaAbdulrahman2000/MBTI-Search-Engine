using MBTI_Search_Engine.Enums;
using MBTI_Search_Engine.Forms.Stage_1;
using MBTI_Search_Engine.Forms.Stage_3;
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

namespace MBTI_Search_Engine.UserControls.Stage_3
{
    public partial class ProfileUserControl_002 : UserControl
    {
        public ProfileUserControl_002()
        {
            InitializeComponent();
        }

        private Forms.Stage_3.HomeForm GetHomeForm()
        {
            var homeFormMainPanel = this.Parent as Panel;
            var homeForm = homeFormMainPanel.TopLevelControl as Form;
            var parentForm = homeForm as Forms.Stage_3.HomeForm;

            return parentForm;
        }
        private Panel GetPanel()
        {
            var panel = this.Parent as Panel;
            return panel;
        }
        private void ShowMessage(string text, MessageFormEnum option)
        {
            MessageForm message = new MessageForm(text, option);
            message.Show();
        }
        private void ChangePasswordCharacters()
        {
            if (ProfileControl_TextBox_UserAccountPassword.UseSystemPasswordChar == true)
                ProfileControl_TextBox_UserAccountPassword.UseSystemPasswordChar = false;

            else
                ProfileControl_TextBox_UserAccountPassword.UseSystemPasswordChar = true;
        }
        private void SetFields(Forms.Stage_3.HomeForm form)
        {
            ProfileControl_TextBox_Phone.Text               = form.Transfer.UserPhone;
            ProfileControl_TextBox_Email.Text               = form.Transfer.UserEmail;
            ProfileControl_TextBox_UserAccountName.Text     = form.Transfer.UserAccountName;
            ProfileControl_TextBox_UserAccountPassword.Text = form.Transfer.UserAccountPassword;
        }
        private void MoveToUserControl(string userControl)
        {
            var panel = GetPanel();

            panel.Controls[userControl].BringToFront();
        }
        private void SetTransfer(Forms.Stage_3.HomeForm form)
        {
            form.Transfer.UserPhone           = ProfileControl_TextBox_Phone.Text;
            form.Transfer.UserEmail           = ProfileControl_TextBox_Email.Text;
            form.Transfer.UserAccountName     = ProfileControl_TextBox_UserAccountName.Text;
            form.Transfer.UserAccountPassword = ProfileControl_TextBox_UserAccountPassword.Text;
        }
        private void SetProfileEntity(Forms.Stage_3.HomeForm form)
        {
            form.Entity1.UserPhone = form.Transfer.UserPhone;
            form.Entity1.UserEmail = form.Transfer.UserEmail;
        }
        private void SetAccountEntity(Forms.Stage_3.HomeForm form)
        {
            form.Entity2.UserAccountName     = form.Transfer.UserAccountName;
            form.Entity2.UserAccountPassword = form.Transfer.UserAccountPassword;
        }
        private void ProfileUserControl_002_Load(object sender, EventArgs e)
        {
            var parentForm = GetHomeForm();

            SetFields(parentForm);
        }
        private void pictureBox3_Click(object sender, EventArgs e)
        {
            MoveToUserControl("profileUserControl_001");
        }
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            var parentForm = GetHomeForm();
            var panel      = GetPanel();

            SetTransfer(parentForm);
            SetProfileEntity(parentForm);
            SetAccountEntity(parentForm);

            var test = ProfileHandler.CheckProfileInfo_002(parentForm.Entity1, parentForm.Entity2);

            if (test.Item1 == true)
                MoveToUserControl("profileUserControl_003");
            else
                ShowMessage(test.Item2, MessageFormEnum.ErrorMessage);
        }
        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }
        private void pictureBox2_Click(object sender, EventArgs e)
        {
            ChangePasswordCharacters();
        }
        private void ProfileControl_PictureBox_Previous_MouseHover(object sender, EventArgs e)
        {
            ProfileControl_PictureBox_Previous.BackColor = Color.MediumAquamarine;
        }
        private void ProfileControl_PictureBox_Next_MouseHover(object sender, EventArgs e)
        {
            ProfileControl_PictureBox_Next.BackColor = Color.MediumAquamarine;
        }

        private void ProfileControl_PictureBox_Previous_MouseLeave(object sender, EventArgs e)
        {
            ProfileControl_PictureBox_Previous.BackColor = Color.WhiteSmoke;
        }

        private void ProfileControl_PictureBox_Next_MouseLeave(object sender, EventArgs e)
        {
            ProfileControl_PictureBox_Next.BackColor = Color.WhiteSmoke;
        }
    }
}
