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
    public partial class ComparisonForm_004 : Form
    {
        public ComparisonForm_004()
        {
            InitializeComponent();
        }

        private void ComparisonForm_004_Load(object sender, EventArgs e)
        {

        }
        private void pictureBox2_Click(object sender, EventArgs e)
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
