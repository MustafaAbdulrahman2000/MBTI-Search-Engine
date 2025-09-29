using MBTI_Search_Engine.Forms.Stage_3;
using MBTI_Search_Engine.Forms.Stage_3.ComparisonForms;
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
    public partial class ComparisonUserControl_002 : UserControl
    {
        public ComparisonUserControl_002()
        {
            InitializeComponent();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            var homeFormMainPanel = this.Parent as Panel;
            var homeForm = homeFormMainPanel.TopLevelControl as Form;

            homeFormMainPanel.Controls["comparisonUserControl_001"].BringToFront();
        }
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            var homeFormMainPanel = this.Parent as Panel;
            var homeForm = homeFormMainPanel.TopLevelControl as Form;

            homeFormMainPanel.Controls["comparisonUserControl_003"].BringToFront();
        }
        private void pictureBox3_Click(object sender, EventArgs e)
        {
            var homeFormMainPanel = this.Parent as Panel;
            var homeForm = homeFormMainPanel.TopLevelControl as Form;

            homeFormMainPanel.Controls["comparisonUserControl"].BringToFront();
        }
        private void ComparisonUserControl_002_Load(object sender, EventArgs e)
        {
            var homeFormMainPanel = this.Parent as Panel;
            var homeForm = homeFormMainPanel.TopLevelControl as Form;
            var parentForm = homeForm as ComparisonForm_001;

            var opinion1 = ComparisonHandler.GetTypeOpinion(parentForm.count, INFJ.Text.ToString());
            var opinion2 = ComparisonHandler.GetTypeOpinion(parentForm.count, ENFJ.Text.ToString());
            var opinion3 = ComparisonHandler.GetTypeOpinion(parentForm.count, INFP.Text.ToString());
            var opinion4 = ComparisonHandler.GetTypeOpinion(parentForm.count, ENFP.Text.ToString());

            ComparisonControl2_Label_Title.Text = parentForm.title;

            ComparisonControl2_Label_INFJ.Text = opinion1;
            ComparisonControl2_Label_ENFJ.Text = opinion2;
            ComparisonControl2_Label_INFP.Text = opinion3;
            ComparisonControl2_Label_ENFP.Text = opinion4;
        }
        private void ComparisonControl2_PictureBox_Previous_Click(object sender, EventArgs e)
        {
            var homeFormMainPanel = this.Parent as Panel;
            var homeForm = homeFormMainPanel.TopLevelControl as Form;

            homeFormMainPanel.Controls["comparisonUserControl_001"].BringToFront();
        }
        private void ComparisonControl2_PictureBox_Next_Click(object sender, EventArgs e)
        {
            var homeFormMainPanel = this.Parent as Panel;
            var homeForm = homeFormMainPanel.TopLevelControl as Form;

            homeFormMainPanel.Controls["comparisonUserControl_003"].BringToFront();
        }
        private void ComparisonControl2_PictureBox_Previous_MouseHover(object sender, EventArgs e)
        {
            ComparisonControl2_PictureBox_Previous.BackColor = Color.MediumSeaGreen;
        }
        private void ComparisonControl2_PictureBox_Next_MouseHover(object sender, EventArgs e)
        {
            ComparisonControl2_PictureBox_Next.BackColor = Color.MediumSeaGreen;
        }
        private void ComparisonControl2_PictureBox_Previous_MouseLeave(object sender, EventArgs e)
        {
            ComparisonControl2_PictureBox_Previous.BackColor = Color.MediumAquamarine;
        }
        private void ComparisonControl2_PictureBox_Next_MouseLeave(object sender, EventArgs e)
        {
            ComparisonControl2_PictureBox_Next.BackColor = Color.MediumAquamarine;
        }
    }
}
