using MBTI_Search_Engine.Enums;
using MBTI_Search_Engine.Forms.Stage_1;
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

namespace MBTI_Search_Engine.UserControls.Stage_2
{
    public partial class RegisterationUserControl_002 : UserControl
    {
        string phone        = "";
        string email        = "";
        string userName     = "";
        string userPassword = "";

        public RegisterationUserControl_002()
        {
            InitializeComponent();
        }

        public Panel GetPanel()
        {
            var panel = this.Parent as Panel;

            return panel;
        }
        public HomeForm GetHomeForm()
        {
            var homeFormMainPanel = this.Parent as Panel;
            var homeForm = homeFormMainPanel.TopLevelControl as Form;
            var parentForm = homeForm as HomeForm;

            return parentForm;
        }
        private void ShowMessage(string text, MessageFormEnum option)
        {
            MessageForm message = new MessageForm(text, option);
            message.Show();
        }
        public void MoveToUserControl(string userControl)
        {
            var panel = GetPanel();

            panel.Controls[userControl].BringToFront();
        }
        public void ChangePasswordCharacters()
        {
            if (RegisterationControl2_TextBox_UserPassword.UseSystemPasswordChar == true)
                RegisterationControl2_TextBox_UserPassword.UseSystemPasswordChar = false;
            else
                RegisterationControl2_TextBox_UserPassword.UseSystemPasswordChar = true;
        }
        private void SetRegisterationInformation()
        {
            phone        = RegisterationControl2_TextBox_Phone.Text.ToString();
            email        = RegisterationControl2_TextBox_Email.Text.ToString();
            userName     = RegisterationControl2_TextBox_UserName.Text.ToString();
            userPassword = RegisterationControl2_TextBox_UserPassword.Text.ToString();
        }
        private (bool, string) ValidateRegisterationPage()
        {
            var test = RegisterationHandler.ValidateRegisterationPage_002(phone, email, userName, userPassword);

            return test;
        }
        private void RegisterationControl2_Button_Next_Click(object sender, EventArgs e)
        {
            SetRegisterationInformation();

            var test = ValidateRegisterationPage();

            if (test.Item1 == true)
            {
                var parentForm = GetHomeForm();

                parentForm.Entity  = RegisterationHandler.Register2(parentForm.Entity, phone, email);
                parentForm.Entity1 = RegisterationHandler.Register2(parentForm.Entity1, userName, userPassword);

                MoveToUserControl("registerationUserControl_003");
            }
            else
            {
                //MessageBox.Show(test.Item2);
                ShowMessage(test.Item2, MessageFormEnum.ErrorMessage);
            }
        }
        private void RegisterationUserControl_002_Load(object sender, EventArgs e)
        {

        }
        private void LogInControl_PictureBox_ShowHide_Click(object sender, EventArgs e)
        {
            ChangePasswordCharacters();
        }
    }
}
