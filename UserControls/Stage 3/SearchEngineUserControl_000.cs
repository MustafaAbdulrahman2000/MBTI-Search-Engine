using MBTI_Search_Engine.Forms.Stage_3;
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
    public partial class SearchEngineUserControl_000 : UserControl
    {
        public SearchEngineUserControl_000()
        {
            InitializeComponent();
        }

        private Panel GetPanel()
        {
            var panel = this.Parent as Panel;

            return panel;
        }
        private void MoveToUserControl(string userControl)
        {
            var panel = GetPanel();

            panel.Controls[userControl].BringToFront();
        }
        private void SearchEngineUserControl_000_Load(object sender, EventArgs e)
        {

        }
        private void SearchControl_PictureBox_RealCharacter_Click(object sender, EventArgs e)
        {
            MoveToUserControl("searchEngineUserControl_002");
        }
        private void SearchControl_PictureBox_FictionalCharacter_Click(object sender, EventArgs e)
        {
            MoveToUserControl("searchEngineUserControl_001");
        }
        private void SearchControl_Button_RealCharacter_Click(object sender, EventArgs e)
        {
            MoveToUserControl("searchEngineUserControl_002");
        }
        private void SearchControl_Button_FictionalCharacter_Click(object sender, EventArgs e)
        {
            MoveToUserControl("searchEngineUserControl_001");
        }
    }
}
