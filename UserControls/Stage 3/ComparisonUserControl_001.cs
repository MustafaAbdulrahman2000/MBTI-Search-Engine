using MBTI_Search_Engine.DataTransfer;
using MBTI_Search_Engine.Forms.Stage_3;
using MBTI_Search_Engine.Forms.Stage_3.ComparisonForms;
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

namespace MBTI_Search_Engine.UserControls.Stage_3
{
    public partial class ComparisonUserControl_001 : UserControl
    {
        public ComparisonUserControl_001()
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

            homeFormMainPanel.Controls["comparisonUserControl"].BringToFront();
        }
        private void ComparisonUserControl_001_Load(object sender, EventArgs e)
        {
            var homeFormMainPanel = this.Parent as Panel;
            var homeForm = homeFormMainPanel.TopLevelControl as Form;
            var parentForm = homeForm as ComparisonForm_001;

            parentForm.ComparisonNumber.Text = parentForm.count.ToString(); 

            var opinion1 = ComparisonHandler.GetTypeOpinion(parentForm.count,INTJ.Text.ToString());
            var opinion2 = ComparisonHandler.GetTypeOpinion(parentForm.count, ENTJ.Text.ToString()) ;
            var opinion3 = ComparisonHandler.GetTypeOpinion(parentForm.count, INTP.Text.ToString()) ;
            var opinion4 = ComparisonHandler.GetTypeOpinion(parentForm.count, ENTP.Text.ToString());

            ComparisonControl1_Label_Title.Text = parentForm.title;

            ComparisonControl1_Label_INTJ.Text = opinion1;
            ComparisonControl1_Label_ENTJ.Text = opinion2;
            ComparisonControl1_Label_INTP.Text = opinion3;
            ComparisonControl1_Label_ENTP.Text = opinion4;
        }
        private void label4_Click(object sender, EventArgs e)
        {

        }
        private void ComparisonControl1_PictureBox_Next_Click(object sender, EventArgs e)
        {
            var homeFormMainPanel = this.Parent as Panel;
            var homeForm = homeFormMainPanel.TopLevelControl as Form;

            homeFormMainPanel.Controls["comparisonUserControl_002"].BringToFront();
        }
        private void ComparisonControl1_PictureBox_Next_MouseHover(object sender, EventArgs e)
        {
            ComparisonControl1_PictureBox_Next.BackColor = Color.MediumSeaGreen;
        }
        private void ComparisonControl1_PictureBox_Next_MouseLeave(object sender, EventArgs e)
        {
            ComparisonControl1_PictureBox_Next.BackColor = Color.MediumAquamarine;
        }
    }
}
