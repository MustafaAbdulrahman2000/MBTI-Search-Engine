using MBTI_Search_Engine.Data;
using MBTI_Search_Engine.DataTransfer;
using MBTI_Search_Engine.Enums;
using MBTI_Search_Engine.Forms.Stage_1;
using MBTI_Search_Engine.Forms.Stage_3;
using MBTI_Search_Engine.Forms.Stage_3.ComparisonForms;
using MBTI_Search_Engine.Logic.HelperClasses;
using MBTI_Search_Engine.Logic.Interfaces;
using MBTI_Search_Engine.Logic.MainClasses;
using MBTI_Search_Engine.Logic.StaticClasses;
using MBTI_Search_Engine.Logic.TransferClasses;
using MBTI_Search_Engine.UserControls.Stage_1;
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
using HomeForm = MBTI_Search_Engine.Forms.Stage_1.HomeForm;

namespace MBTI_Search_Engine.UserControls.Stage_2
{
    public partial class LoginUserControl : UserControl
    {
        public LoginUserControl()
        {
            InitializeComponent();
        }


        private Form GetForm()
        {
            var panel = GetPanel();
            var form = panel.TopLevelControl as Form;

            return form;
        }
        private HomeForm GetHomeForm()
        {
            var homeFormMainPanel = this.Parent as Panel;
            var homeForm = homeFormMainPanel.TopLevelControl as Form;
            var parentForm = homeForm as HomeForm;

            return parentForm;
        }
        private Panel GetPanel()
        {
            var panel = this.Parent as Panel;

            return panel;
        }
        private void ShowMessage_00(string text, MessageFormEnum option)
        {
            MessageForm message = new MessageForm(text, option);
            message.Show();
        }
        private void ShowMessage_01(string text, MessageFormEnum option)
        {
            var parentForm = GetHomeForm();

            MessageForm messageForm = new MessageForm(text,option);

            messageForm.ShowDialog();
            messageForm = null;

            parentForm.Show();
        }
        private void MoveToUserControl(string userControl)
        {
            var panel = GetPanel();

            panel.Controls[userControl].BringToFront();
        }
        private void ChangeToPasswordCharacter()
        {
            if (LogInControl_TextBox_UserPassword.UseSystemPasswordChar == true)
                LogInControl_TextBox_UserPassword.UseSystemPasswordChar = false;
            else
                LogInControl_TextBox_UserPassword.UseSystemPasswordChar = true;
        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
        private void LoginUserControl_Load(object sender, EventArgs e)
        {

        }
        private void button1_Click(object sender, EventArgs e)
        {
            var userName     = LogInControl_TextBox_UserName.Text.ToString();
            var userPassword = LogInControl_TextBox_UserPassword.Text.ToString();

            var isNew = LoginHandler.LogIn_000(userName,userPassword);

            (bool, string) operation;

            if (isNew)
            {
                 operation = LoginHandler.LogIn_002(userName, userPassword);
            }
            else
            {
                 operation = LoginHandler.LogIn_001(userName, userPassword);
            }

            if (operation.Item1)
            {
                var parentForm = GetHomeForm();
                
                parentForm.Entity1  = DatabaseConnector.GetEntity(new UserAccountBehavior(),userName) as UserAccountEntity;
                parentForm.Entity   = DatabaseConnector.GetEntity(new UserProfileBehavior(),parentForm.Entity1.UserAccountId) as UserProfileEntity;
                parentForm.Transfer = Transfer.Create(new UserProfileTransfer(),new List<IDatabaseEntity>() { parentForm.Entity, parentForm.Entity1 }) as UserProfileDataTransfer;

                var type = DatabaseConnector.GetEntity(new TypeBehavior(),parentForm.Entity.TypeId) as TypeEntity;

                ShowMessage_01(operation.Item2, MessageFormEnum.InformationMessage);

                var form = GetForm();
                form.Hide();

                Forms.Stage_3.HomeForm homeForm2 = new Forms.Stage_3.HomeForm(parentForm.Transfer,type);
                homeForm2.Show();
            }
            else
            {
                ShowMessage_00(operation.Item2, MessageFormEnum.ErrorMessage);
            }  
        }
        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            MoveToUserControl("registerationUserControl_001");
        }
        private void pictureBox2_Click(object sender, EventArgs e)
        {
            ChangeToPasswordCharacter();
        }
    }
}
