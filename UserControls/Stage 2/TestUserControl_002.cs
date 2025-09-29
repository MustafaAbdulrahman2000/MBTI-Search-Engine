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
    public partial class TestUserControl_002 : UserControl
    {
        public ListBox List1
        { 
            get { return listBox1; }
            set { listBox1 = value; }
        }

        public ListBox List2
        {
            get { return listBox2; }
            set { listBox2 = value; }
        }

        public ListBox List3
        {
            get { return listBox3; }
            set { listBox3 = value; }
        }

        public TestUserControl_002()
        {
            InitializeComponent();

        }

        private void TestUserControl_002_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            var homeFormMainPanel = this.Parent as Panel;
            var homeForm = homeFormMainPanel.TopLevelControl as Form;

            homeFormMainPanel.Controls["testUserControl_001"].BringToFront();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            var homeFormMainPanel = this.Parent as Panel;
            var homeForm = homeFormMainPanel.TopLevelControl as Form;

            homeFormMainPanel.Controls["testUserControl_003"].BringToFront();
        }
    }
}
