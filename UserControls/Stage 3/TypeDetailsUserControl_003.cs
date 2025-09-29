using MBTI_Search_Engine.Forms.Stage_3;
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
    public partial class TypeDetailsUserControl_003 : UserControl
    {
        public TypeDetailsUserControl_003()
        {
            InitializeComponent();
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
        private void MoveToUserControl(string userControl)
        {
            var panel = GetPanel();

            panel.Controls[userControl].BringToFront();
        }
        private void TypeDetailsUserControl_003_Load(object sender, EventArgs e)
        {
            var parentForm = GetHomeForm();

            TypeDetailsControl_Label_Disadvantages.Text = parentForm.Details.TypeDisadvantages;
        }
        private void pictureBox3_Click(object sender, EventArgs e)
        {
            MoveToUserControl("typeDetailsUserControl_002");
        }
        private void pictureBox2_Click(object sender, EventArgs e)
        {
            MoveToUserControl("typeDetailsUserControl_004");
        }
        private void pictureBox2_MouseHover(object sender, EventArgs e)
        {
            pictureBox2.BackColor = Color.MediumSeaGreen;
        }
        private void pictureBox3_MouseHover(object sender, EventArgs e)
        {
            pictureBox3.BackColor = Color.MediumSeaGreen;
        }

        private void pictureBox3_MouseLeave(object sender, EventArgs e)
        {
            pictureBox3.BackColor = Color.MediumAquamarine;
        }

        private void pictureBox2_MouseLeave(object sender, EventArgs e)
        {
            pictureBox2.BackColor = Color.MediumAquamarine;
        }
    }
}
