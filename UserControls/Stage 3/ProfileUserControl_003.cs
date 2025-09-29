using MBTI_Search_Engine.Data;
using MBTI_Search_Engine.Enums;
using MBTI_Search_Engine.Forms.Stage_1;
using MBTI_Search_Engine.Forms.Stage_3;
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

namespace MBTI_Search_Engine.UserControls.Stage_3
{
    public partial class ProfileUserControl_003 : UserControl
    {
        public ProfileUserControl_003()
        {
            InitializeComponent();
        }

        private void MoveToUserControl(string userControl)
        {
            var panel = GetPanel();

            panel.Controls[userControl].BringToFront();
        }
        private void SetTransfer(Forms.Stage_3.HomeForm form)
        {
            form.Transfer.UserJobTitle  = ProfileControl_TextBox_JobTitle.Text;
            form.Transfer.UserEducation = ProfileControl_TextBox_Education.Text;
        }
        private void SetEntity(Forms.Stage_3.HomeForm form)
        {
            form.Entity1.UserEducation = form.Transfer.UserEducation;
            form.Entity1.UserJobTitle  = form.Transfer.UserJobTitle;
        }
        private void SetFields(Forms.Stage_3.HomeForm form)
        {
            ProfileControl_TextBox_Education.Text = form.Transfer.UserEducation;
            ProfileControl_TextBox_JobTitle.Text  = form.Transfer.UserJobTitle; 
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
            var panel = this.Parent;
            var parentForm = panel.TopLevelControl as Forms.Stage_3.HomeForm;

            MessageForm messageForm = new MessageForm(text, option);

            messageForm.ShowDialog();
            messageForm = null;

            parentForm.Show();
        }
        private Forms.Stage_1.HomeForm GetHomeForm_001()
        {
            var homeFormMainPanel = this.Parent as Panel;
            var homeForm          = homeFormMainPanel.TopLevelControl as Form;
            var parentForm        = homeForm as Forms.Stage_1.HomeForm;

            return parentForm;
        }
        private Forms.Stage_3.HomeForm GetHomeForm_002()
        {
            var homeFormMainPanel = this.Parent as Panel;
            var homeForm = homeFormMainPanel.TopLevelControl as Form;
            var parentForm = homeForm as Forms.Stage_3.HomeForm;

            return parentForm;
        }
        private void pictureBox2_Click(object sender, EventArgs e)
        {
            var parentForm = GetHomeForm_002();

            parentForm.Hide();

            Forms.Stage_1.HomeForm homeForm = new Forms.Stage_1.HomeForm();
            
            homeForm.Show();
        }
        private void ProfileUserControl_003_Load(object sender, EventArgs e)
        {
            var parentForm = GetHomeForm_002();

            ProfileControl_TextBox_Education.Text = parentForm.Transfer.UserEducation;
            ProfileControl_TextBox_JobTitle.Text  = parentForm.Transfer.UserJobTitle;
        }
        private void pictureBox3_Click(object sender, EventArgs e)
        {
            MoveToUserControl("profileUserControl_002");
        }
        private void button3_Click(object sender, EventArgs e)
        {

            ShowMessage_01("تم تسجيل الخروج بنجاح.\r\n\r\nسيتم نقلكم للصفحة الرئيسية.", MessageFormEnum.InformationMessage);

            var parentForm = GetHomeForm_002();

            parentForm.Hide();

            Forms.Stage_1.HomeForm homeForm = new Forms.Stage_1.HomeForm();
            
            homeForm.Show();
        }
        private void ProfileControl_Button_Save_Click(object sender, EventArgs e)
        {
            var parentForm = GetHomeForm_002();

            SetTransfer(parentForm);
            SetEntity(parentForm);

            var test = ProfileHandler.CheckProfileInfo_003(parentForm.Entity1);

            if (test.Item1 == true)
            {
                DatabaseConnector.UpdateEntity(new UserAccountBehavior()
                {
                    Entity = new UserAccountEntity()
                    {
                        UserAccountId       = parentForm.Transfer.UserId,
                        UserAccountName     = parentForm.Transfer.UserAccountName,
                        UserAccountPassword = parentForm.Transfer.UserAccountPassword
                    }
                });
                DatabaseConnector.UpdateEntity(new UserProfileBehavior()
                {
                    Entity = new UserProfileEntity()
                    {
                        UserId            = parentForm.Transfer.UserId,
                        UserRealName      = parentForm.Transfer.UserRealName,
                        UserGender        = parentForm.Transfer.UserGender,
                        UserPhone         = parentForm.Transfer.UserPhone,
                        UserEmail         = parentForm.Transfer.UserEmail,
                        UserAddress       = parentForm.Transfer.UserAddress,
                        UserBirthDate     = parentForm.Transfer.UserBirthDate,
                        UserEducation     = parentForm.Transfer.UserEducation,
                        UserJobTitle      = parentForm.Transfer.UserJobTitle,
                        UserMaritalStatus = parentForm.Transfer.UserMaritalStatus,
                        TypeId            = parentForm.Transfer.TypeId,
                        TestId            = parentForm.Transfer.TestId
                    }
                });

                SetFields(parentForm);

                ShowMessage_00("\r\nتم حفظ المعلومات الجديدة للحساب الخاص بكم بنجاح.\r\n\r\nشكرًا لزيارة صفحة مدير الحساب.", MessageFormEnum.InformationMessage);
            }
            else
            {
                ShowMessage_00(test.Item2, MessageFormEnum.ErrorMessage);
            }
        }
        private void ProfileControl_Button_Delete_Click(object sender, EventArgs e)
        {
            var parentForm = GetHomeForm_002();

            SetTransfer(parentForm);

            DatabaseConnector.DeleteEntity(new UserAccountBehavior()
            {
                Entity = new UserAccountEntity()
                {
                    UserAccountId       = parentForm.Transfer.UserId,
                    UserAccountName     = parentForm.Transfer.UserAccountName,
                    UserAccountPassword = parentForm.Transfer.UserAccountPassword
                }
            });
            DatabaseConnector.DeleteEntity(new UserRatioBehavior()
            {
                Entity = new UserRatioEntity()
                {
                    RatioId = parentForm.Transfer.UserId,
                    ERatio  = parentForm.Ratios[0],
                    IRatio  = parentForm.Ratios[1],
                    SRatio  = parentForm.Ratios[2],
                    NRatio  = parentForm.Ratios[3],
                    FRatio  = parentForm.Ratios[4],
                    TRatio  = parentForm.Ratios[5],
                    PRatio  = parentForm.Ratios[6],
                    JRatio  = parentForm.Ratios[7]
                }
            });
            DatabaseConnector.DeleteEntity(new UserProfileBehavior()
            {
                Entity = new UserProfileEntity()
                {
                    UserId            = parentForm.Transfer.UserId,
                    UserRealName      = parentForm.Transfer.UserRealName,
                    UserGender        = parentForm.Transfer.UserGender,
                    UserPhone         = parentForm.Transfer.UserPhone,
                    UserEmail         = parentForm.Transfer.UserEmail,
                    UserAddress       = parentForm.Transfer.UserAddress,
                    UserBirthDate     = parentForm.Transfer.UserBirthDate,
                    UserEducation     = parentForm.Transfer.UserEducation,
                    UserJobTitle      = parentForm.Transfer.UserJobTitle,
                    UserMaritalStatus = parentForm.Transfer.UserMaritalStatus,
                    TypeId            = parentForm.Transfer.TypeId,
                    TestId            = parentForm.Transfer.TestId
                }
            });

            ShowMessage_01("تم حذف الحساب بنجاح.\r\n\r\nسيتم نقلكم للصفحة الرئيسية.", MessageFormEnum.InformationMessage);

            parentForm.Hide();

            Forms.Stage_1.HomeForm homeForm2 = new Forms.Stage_1.HomeForm();
            
            homeForm2.Show();
        }
        private void ProfileControl_PictureBox_Previous_MouseHover(object sender, EventArgs e)
        {
            ProfileControl_PictureBox_Previous.BackColor = Color.MediumAquamarine;
        }

        private void ProfileControl_PictureBox_Previous_MouseLeave(object sender, EventArgs e)
        {
            ProfileControl_PictureBox_Previous.BackColor = Color.WhiteSmoke;
        }
    }
}
