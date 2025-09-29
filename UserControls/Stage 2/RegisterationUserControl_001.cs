using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MBTI_Search_Engine.Enums;
using MBTI_Search_Engine.Forms.Stage_1;
using MBTI_Search_Engine.Logic.StaticClasses;

namespace MBTI_Search_Engine.UserControls.Stage_2
{
    public partial class RegisterationUserControl_001 : UserControl
    {
        string genderlocal = "";
        string gender      = "";
        string name        = "";
        string addressCity = "";
        string address     = "";
        
        DateTime date;

        public RegisterationUserControl_001()
        {
            InitializeComponent();
        }

        private Panel GetPanel()
        {
            var panel = this.Parent as Panel;

            return panel;
        }
        private HomeForm GetHomeForm()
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
        private void MoveToUserControl(string userControl)
        {
            var panel = GetPanel();

            panel.Controls[userControl].BringToFront();
        }
        private void SetRegisterationInformation()
        {
            name        = RegisterationControl1_TextBox_RealName.Text.ToString();
            addressCity = (RegisterationControl1_ComboBox_AddressCity.SelectedItem is null) ? "" : RegisterationControl1_ComboBox_AddressCity.SelectedItem.ToString();
            address     = RegisterationControl1_Label_AddressCountry.Text.ToString() + "-" +
                          addressCity + "-" +
                          RegisterationControl1_TextBox_AddressRegion.Text.ToString();

            date        = RegisterationControl1_DataTimePicker_BirthDate.Value;
            genderlocal = gender;
        }
        private (bool,string) ValidateRegisterationPage()
        {
            var test = RegisterationHandler.ValidateRegisterationPage_001(name, address, genderlocal);

            return test;
        }
        private void button2_Click(object sender, EventArgs e)
        {

        }
        private void button3_Click(object sender, EventArgs e)
        {

        }
        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void RegisterationControl1_Button_Next_Click(object sender, EventArgs e)
        {
            SetRegisterationInformation();

            var test = ValidateRegisterationPage();

            if (test.Item1 == true)
            {
                var parentForm = GetHomeForm();

                parentForm.Entity = RegisterationHandler.Register1(parentForm.Entity, name, date, address, genderlocal);

                MoveToUserControl("registerationUserControl_002");
            }
            else
            {
                //MessageBox.Show(test.Item2);
                ShowMessage(test.Item2,MessageFormEnum.ErrorMessage);
            }
        }
        private void RegisterationControl1_PictureBox_Next_Click(object sender, EventArgs e)
        {
        }
        private void registerationUserControl_0021_Load(object sender, EventArgs e)
        {
        }
        private void RegisterationUserControl_001_Load(object sender, EventArgs e)
        {

        }
        private void RegisterationControl1_TextBox_RealName_TextChanged(object sender, EventArgs e)
        {

        }
        private void RegisterationControl1_RadioButton_Male_CheckedChanged(object sender, EventArgs e)
        {
            gender = "ذكر";
        }
        private void RegisterationControl1_RadioButton_Female_CheckedChanged(object sender, EventArgs e)
        {
            gender = "أنثى";
        }
        private void RegisterationControl1_PictureBox_Male_Click(object sender, EventArgs e)
        {
            gender = "ذكر";

            RegisterationControl1_RadioButton_Male.Checked = true;
        }
        private void RegisterationControl1_PictureBox_Female_Click(object sender, EventArgs e)
        {
            gender = "أنثى";

            RegisterationControl1_RadioButton_Female.Checked = true;
        }
        private void RegisterationControl1_TextBox_AddressRegion_MouseClick(object sender, MouseEventArgs e)
        {
        }
    }
}
