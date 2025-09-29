using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MBTI_Search_Engine.Forms.Stage_3.ComparisonForms
{
    public partial class ComparisonForm_003 : Form
    {
        public ComparisonForm_003()
        {
            InitializeComponent();
        }

        private void ComparisonForm_003_Load(object sender, EventArgs e)
        {

        }
        private void pictureBox2_Click(object sender, EventArgs e)
        {
            this.Hide();

            ComparisonForm_002 comparisonForm = new ComparisonForm_002();
            comparisonForm.Show();
        }
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Hide();

            ComparisonForm_004 comparisonForm = new ComparisonForm_004();
            comparisonForm.Show();
        }
        private void pictureBox5_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
