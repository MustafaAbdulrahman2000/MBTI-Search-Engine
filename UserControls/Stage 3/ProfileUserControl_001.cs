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
    public partial class ProfileUserControl_001 : UserControl
    {
        public ProfileUserControl_001()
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
            return this.Parent as Panel;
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
        private void SetTransfer(Forms.Stage_3.HomeForm form)
        {
            form.Transfer.UserRealName      = ProfileControl_TextBox_RealName.Text;
            form.Transfer.UserGender        = ProfileControl_TextBox_Gender.Text;
            form.Transfer.UserMaritalStatus = ProfileControl_TextBox_MaritalStatus.Text;
            form.Transfer.UserBirthDate     = ProfileControl_DateTimePicker_BirthDate.Value;

            var country = ProfileControl_TextBox_Country.Text + "-";
            var city    = ProfileControl_ComboBox_City.Text + "-";
            var region  = ProfileControl_TextBox_Region.Text;

            form.Transfer.UserAddress = country + city + region;
        }
        private void SetEntity(Forms.Stage_3.HomeForm form)
        {
            form.Entity1.UserRealName      = form.Transfer.UserRealName;
            form.Entity1.UserGender        = form.Transfer.UserGender;
            form.Entity1.UserMaritalStatus = form.Transfer.UserMaritalStatus;
            form.Entity1.UserBirthDate     = form.Transfer.UserBirthDate;
            form.Entity1.UserAddress       = form.Transfer.UserAddress;
        }
        private void ProfileUserControl_001_Load(object sender, EventArgs e)
        {
            var parentForm = GetHomeForm();

            ProfileControl_TextBox_RealName.Text          = parentForm.Transfer.UserRealName;
            ProfileControl_TextBox_Gender.Text            = parentForm.Transfer.UserGender;
            ProfileControl_TextBox_MaritalStatus.Text     = parentForm.Transfer.UserMaritalStatus;
            ProfileControl_DateTimePicker_BirthDate.Value = parentForm.Transfer.UserBirthDate;
            ProfileControl_TextBox_Region.Text            = parentForm.Transfer.UserAddress.Split("-")[2];
            ProfileControl_ComboBox_City.Text             = parentForm.Transfer.UserAddress.Split("-")[1];
            ProfileControl_TextBox_Country.Text           = parentForm.Transfer.UserAddress.Split("-")[0];
        }
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            var parentForm = GetHomeForm();

            SetTransfer(parentForm);
            SetEntity(parentForm);
            
            var test        = ProfileHandler.CheckProfileInfo_001(parentForm.Entity1);
            var parentPanel = GetPanel();

            if (test.Item1 == true)
                MoveToUserControl("profileUserControl_002");
            else
                ShowMessage(test.Item2, MessageFormEnum.ErrorMessage);
        }
        private void ProfileControl_PictureBox_Next_MouseHover(object sender, EventArgs e)
        {
            ProfileControl_PictureBox_Next.BackColor = Color.MediumAquamarine;
        }

        private void ProfileControl_PictureBox_Next_MouseLeave(object sender, EventArgs e)
        {
            ProfileControl_PictureBox_Next.BackColor = Color.WhiteSmoke;
        }
    }
}
