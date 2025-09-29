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
    public partial class ComparisonUserControl_003 : UserControl
    {
        public ComparisonUserControl_003()
        {
            InitializeComponent();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            var homeFormMainPanel = this.Parent as Panel;
            var homeForm = homeFormMainPanel.TopLevelControl as Form;

            homeFormMainPanel.Controls["comparisonUserControl_002"].BringToFront();
        }
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            var homeFormMainPanel = this.Parent as Panel;
            var homeForm = homeFormMainPanel.TopLevelControl as Form;

            homeFormMainPanel.Controls["comparisonUserControl_004"].BringToFront();
        }
        private void pictureBox3_Click(object sender, EventArgs e)
        {
            var homeFormMainPanel = this.Parent as Panel;
            var homeForm = homeFormMainPanel.TopLevelControl as Form;

            homeFormMainPanel.Controls["comparisonUserControl"].BringToFront();
        }
        private void ComparisonUserControl_003_Load(object sender, EventArgs e)
        {
            var homeFormMainPanel = this.Parent as Panel;
            var homeForm = homeFormMainPanel.TopLevelControl as Form;
            var parentForm = homeForm as ComparisonForm_001;

            var opinion1 = ComparisonHandler.GetTypeOpinion(parentForm.count, ISTJ.Text.ToString());
            var opinion2 = ComparisonHandler.GetTypeOpinion(parentForm.count, ESTJ.Text.ToString());
            var opinion3 = ComparisonHandler.GetTypeOpinion(parentForm.count, ISTP.Text.ToString());
            var opinion4 = ComparisonHandler.GetTypeOpinion(parentForm.count, ESTP.Text.ToString());

            ComparisonControl3_Label_Title.Text = parentForm.title;

            ComparisonControl3_Label_ISTJ.Text = opinion1;
            ComparisonControl3_Label_ESTJ.Text = opinion2;
            ComparisonControl3_Label_ISTP.Text = opinion3;
            ComparisonControl3_Label_ESTP.Text = opinion4;
        }
        private void ComparisonControl3_PictureBox_Previous_Click(object sender, EventArgs e)
        {
            var homeFormMainPanel = this.Parent as Panel;
            var homeForm = homeFormMainPanel.TopLevelControl as Form;

            homeFormMainPanel.Controls["comparisonUserControl_002"].BringToFront();
        }
        private void ComparisonControl3_PictureBox_Next_Click(object sender, EventArgs e)
        {
            var homeFormMainPanel = this.Parent as Panel;
            var homeForm = homeFormMainPanel.TopLevelControl as Form;

            homeFormMainPanel.Controls["comparisonUserControl_004"].BringToFront();
        }
        private void ComparisonControl3_PictureBox_Previous_MouseHover(object sender, EventArgs e)
        {
            ComparisonControl3_PictureBox_Previous.BackColor = Color.MediumSeaGreen;
        }
        private void ComparisonControl3_PictureBox_Next_MouseHover(object sender, EventArgs e)
        {
            ComparisonControl3_PictureBox_Next.BackColor = Color.MediumSeaGreen;
        }
        private void ComparisonControl3_PictureBox_Previous_MouseLeave(object sender, EventArgs e)
        {
            ComparisonControl3_PictureBox_Previous.BackColor = Color.MediumAquamarine;
        }
        private void ComparisonControl3_PictureBox_Next_MouseLeave(object sender, EventArgs e)
        {
            ComparisonControl3_PictureBox_Next.BackColor = Color.MediumAquamarine;
        }
    }
}
