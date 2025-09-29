using MBTI_Search_Engine.Data;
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
    public partial class TypeDetailsUserControl_001 : UserControl
    {
        public TypeDetailsUserControl_001()
        {
            InitializeComponent();
        }

        private HomeForm GetHomeForm()
        {
            var homeFormMainPanel = this.Parent as Panel;
            var homeForm          = homeFormMainPanel.TopLevelControl as Form;
            var parentForm        = homeForm as HomeForm;

            return parentForm;
        }
        private Panel GetPanel()
        {
            var panel = this.Parent as Panel;

            return panel;
        }
        private void MoveToUserControl(string userControl)
        {
            var panel = GetPanel();

            panel.Controls[userControl].BringToFront();
        }
        private void TypeDetailsUserControl_001_Load(object sender, EventArgs e)
        {
            var parentForm = GetHomeForm();

            parentForm.Details = DatabaseConnector.GetEntity(new TypeDetailsBehavior(),parentForm.Type.TypeId) as TypeDetailsEntity;

            TypeDetailsControl_Label_Description.Text = parentForm.Details.TypeDescription;
        }
        private void pictureBox2_Click(object sender, EventArgs e)
        {
            MoveToUserControl("typeDetailsUserControl_002");
        }
        private void pictureBox2_MouseHover(object sender, EventArgs e)
        {
            TypeDetailsControl_PictureBox_Next.BackColor = Color.SeaGreen;
        }
        private void TypeDetailsControl_PictureBox_Next_MouseLeave(object sender, EventArgs e)
        {
            TypeDetailsControl_PictureBox_Next.BackColor = Color.MediumAquamarine;
        }
    }
}
