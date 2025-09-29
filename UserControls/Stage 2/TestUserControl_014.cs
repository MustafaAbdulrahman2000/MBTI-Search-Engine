using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MBTI_Search_Engine.UserControls.Stage_2
{
    public partial class TestUserControl_014 : UserControl
    {
        public TestUserControl_014()
        {
            InitializeComponent();
        }

        private void TestUserControl_014_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            var homeFormMainPanel = this.Parent as Panel;
            var homeForm = homeFormMainPanel.TopLevelControl as Form;

            homeFormMainPanel.Controls["testUserControl_013"].BringToFront();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            var homeFormMainPanel = this.Parent as Panel;
            var homeForm = homeFormMainPanel.TopLevelControl as Form;

            homeFormMainPanel.Controls["testUserControl_015"].BringToFront();
        }
    }
}
