using MBTI_Search_Engine.DataTransfer;
using MBTI_Search_Engine.Enums;
using MBTI_Search_Engine.Forms.Stage_1;
using MBTI_Search_Engine.Logic.Interfaces;
using MBTI_Search_Engine.Logic.StaticClasses;
using MBTI_Search_Engine.Logic.TransferClasses;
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
    public partial class RegisterationUserControl_003 : UserControl
    {
        string education     = "";
        string job           = "";
        string maritalStatus = "";

        public RegisterationUserControl_003()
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
        private void ShowMessage_00(string text, MessageFormEnum option)
        {
            MessageForm message = new MessageForm(text, option);
            message.Show();
        }
        private void ShowMessage_01(string text, MessageFormEnum option)
        {
            var parentForm = GetHomeForm();

            MessageForm messageForm = new MessageForm(text, option);

            messageForm.ShowDialog();
            messageForm = null;

            parentForm.Show();
        }
        public (bool, string) ValidateRegisterationPage()
        {
            var test = RegisterationHandler.ValidateRegisterationPage_003(education, job, maritalStatus);

            return test;
        }
        public void MoveToUserControl(string userControl)
        {
            var panel = GetPanel();

            panel.Controls[userControl].BringToFront();
        }
        public void SetRegisterationInformation()
        {
            education     = (RegisterationControl3_ComboBox_Education.SelectedItem is null) ? "" : RegisterationControl3_ComboBox_Education.SelectedItem.ToString();
            job           = RegisterationControl3_TextBox_JobTitle.Text.ToString();
            maritalStatus = (RegisterationControl3_ComboBox_MaritalStatus.SelectedItem is null) ? "" : RegisterationControl3_ComboBox_MaritalStatus.SelectedItem.ToString();
        }
        private void RegisterationUserControl_003_Load(object sender, EventArgs e)
        {

        }
        private void RegisterationControl3_Button_Test_Click(object sender, EventArgs e)
        {
            SetRegisterationInformation();

            var test = ValidateRegisterationPage();

            if (test.Item1 == true)
            {
                var parentForm = GetHomeForm();

                (parentForm.Entity,parentForm.Entity1) = RegisterationHandler.Register3(parentForm.Entity, parentForm.Entity1, education, job, maritalStatus);

                RegisterationHandler.Register(parentForm.Entity, parentForm.Entity1);
                
                ShowMessage_01("تم إنشاء الحساب بنجاح.\r\n\r\nمن فضلك قم بالإجابة على أسئلة الاختبار التالي لتحليل نمط شخصيتك و معرفة المزيد عنها.",MessageFormEnum.InformationMessage);

                MoveToUserControl("testUserControl_001");
            }
            else
            {
                ShowMessage_00(test.Item2, MessageFormEnum.ErrorMessage);
            }
        }
    }
}
