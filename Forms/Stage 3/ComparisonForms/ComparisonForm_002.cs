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
    public partial class ComparisonForm_002 : Form
    {
        public ComparisonForm_002()
        {
            InitializeComponent();
        }

        private void ComparisonForm_002_Load(object sender, EventArgs e)
        {

        }
        private void label3_Click(object sender, EventArgs e)
        {

        }
        private void pictureBox2_Click(object sender, EventArgs e)
        {
            this.Hide();

            ComparisonForm_001 comparisonForm = new ComparisonForm_001();
            comparisonForm.Show();
        }
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Hide();

            ComparisonForm_003 comparisonForm = new ComparisonForm_003();
            comparisonForm.Show();
        }
        private void pictureBox5_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
