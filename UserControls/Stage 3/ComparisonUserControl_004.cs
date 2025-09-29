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
    public partial class ComparisonUserControl_004 : UserControl
    {
        public ComparisonUserControl_004()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
        private void pictureBox2_Click(object sender, EventArgs e)
        {

            
            
        }
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            var homeFormMainPanel = this.Parent as Panel;
            var homeForm = homeFormMainPanel.TopLevelControl as Form;

            homeFormMainPanel.Controls["comparisonUserControl"].BringToFront();
        }
        private void label5_Click(object sender, EventArgs e)
        {

        }
        private void pictureBox1_Click_1(object sender, EventArgs e)
        {
            var homeFormMainPanel = this.Parent as Panel;
            var homeForm = homeFormMainPanel.TopLevelControl as Form;

            homeFormMainPanel.Controls["comparisonUserControl_003"].BringToFront();
        }
        private void ComparisonUserControl_004_Load(object sender, EventArgs e)
        {
            var homeFormMainPanel = this.Parent as Panel;
            var homeForm = homeFormMainPanel.TopLevelControl as Form;
            var parentForm = homeForm as ComparisonForm_001;

            var opinion1 = ComparisonHandler.GetTypeOpinion(parentForm.count, ISFJ.Text.ToString());
            var opinion2 = ComparisonHandler.GetTypeOpinion(parentForm.count, ESFJ.Text.ToString());
            var opinion3 = ComparisonHandler.GetTypeOpinion(parentForm.count, ISFP.Text.ToString());
            var opinion4 = ComparisonHandler.GetTypeOpinion(parentForm.count, ESFP.Text.ToString());

            ComparisonControl4_Label_Title.Text = parentForm.title;

            ComparisonControl4_Label_ISFJ.Text = opinion1;
            ComparisonControl4_Label_ESFJ.Text = opinion2;
            ComparisonControl4_Label_ISFP.Text = opinion3;
            ComparisonControl4_Label_ESFP.Text = opinion4;
        }
        private void ComparisonControl4_PictureBox_Previous_Click(object sender, EventArgs e)
        {
            var homeFormMainPanel = this.Parent as Panel;
            var homeForm = homeFormMainPanel.TopLevelControl as Form;

            homeFormMainPanel.Controls["comparisonUserControl_003"].BringToFront();
        }
        private void ComparisonControl4_PictureBox_Previous_MouseHover(object sender, EventArgs e)
        {
            ComparisonControl4_PictureBox_Previous.BackColor = Color.MediumSeaGreen;
        }
        private void ComparisonControl4_PictureBox_Previous_MouseLeave(object sender, EventArgs e)
        {
            ComparisonControl4_PictureBox_Previous.BackColor = Color.MediumAquamarine;
        }
    }
}
