using MBTI_Search_Engine.Forms.Stage_3;
using MBTI_Search_Engine.Forms.Stage_3.ComparisonForms;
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
    public partial class ComparisonsUserControl_001 : UserControl
    {
        public int comparison = 1;

        public ComparisonsUserControl_001()
        {
            InitializeComponent();
        }

        private void MoveToComparisonForm(int comparison)
        {
            var homeFormMainPanel = this.Parent as Panel;
            var homeForm          = homeFormMainPanel.TopLevelControl as Form;

            homeForm.Hide();

            ComparisonForm_001 comparisonForm = new ComparisonForm_001(comparison);

            comparisonForm.ShowDialog();
            comparisonForm = null;

            homeForm.Show();
        }
        private void ComparisonsUserControl_001_Load(object sender, EventArgs e)
        {

        }
        private void button1_Click(object sender, EventArgs e)
        {
            comparison = 1;
            MoveToComparisonForm(comparison);
        }
        private void button2_Click(object sender, EventArgs e)
        {
            comparison = 2;
            MoveToComparisonForm(comparison);   
        }
        private void button3_Click(object sender, EventArgs e)
        {
            comparison = 3;
            MoveToComparisonForm(comparison);
        }
        private void button4_Click(object sender, EventArgs e)
        {
            comparison = 4;
            MoveToComparisonForm(comparison);
        }
        private void button5_Click(object sender, EventArgs e)
        {
            comparison = 5;
            MoveToComparisonForm(comparison);
        }
        private void button6_Click(object sender, EventArgs e)
        {
            comparison = 6;
            MoveToComparisonForm(comparison);
        }
        private void button12_Click(object sender, EventArgs e)
        {
            comparison = 7;
            MoveToComparisonForm(comparison);
        }
        private void button11_Click(object sender, EventArgs e)
        {
            comparison = 8;
            MoveToComparisonForm(comparison);
        }
        private void button10_Click(object sender, EventArgs e)
        {
            comparison = 9;
            MoveToComparisonForm(comparison);
        }
        private void button9_Click(object sender, EventArgs e)
        {
            comparison = 10;
            MoveToComparisonForm(comparison);
        }
        private void button8_Click(object sender, EventArgs e)
        {
            comparison = 11;
            MoveToComparisonForm(comparison);
        }
        private void button7_Click(object sender, EventArgs e)
        {
            comparison = 12;
            MoveToComparisonForm(comparison);
        }
        private void button18_Click(object sender, EventArgs e)
        {
            comparison = 13;
            MoveToComparisonForm(comparison);
        }
        private void button17_Click(object sender, EventArgs e)
        {
            comparison = 14;
            MoveToComparisonForm(comparison);
        }
        private void button16_Click(object sender, EventArgs e)
        {
            comparison = 15;
            MoveToComparisonForm(comparison);
        }
        private void button15_Click(object sender, EventArgs e)
        {
            comparison = 16;
            MoveToComparisonForm(comparison);
        }
        private void button14_Click(object sender, EventArgs e)
        {
            comparison = 17;
            MoveToComparisonForm(comparison);
        }
        private void button13_Click(object sender, EventArgs e)
        {
            comparison = 18;
            MoveToComparisonForm(comparison);
        }
        private void button24_Click(object sender, EventArgs e)
        {
            comparison = 19;
            MoveToComparisonForm(comparison);
        }
        private void button23_Click(object sender, EventArgs e)
        {
            comparison = 20;
            MoveToComparisonForm(comparison);
        }
        private void button22_Click(object sender, EventArgs e)
        {
            comparison = 21;
            MoveToComparisonForm(comparison);
        }
        private void button21_Click(object sender, EventArgs e)
        {
            comparison = 22;
            MoveToComparisonForm(comparison);
        }
    }
}
