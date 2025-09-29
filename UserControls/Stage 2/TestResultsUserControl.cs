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

namespace MBTI_Search_Engine.UserControls.Stage_2
{
    public partial class TestResultsUserControl : UserControl
    {
        public TestResultsUserControl()
        {
            InitializeComponent();
        }

        public HomeForm GetHomeForm()
        {
            var homeFormMainPanel = this.Parent as Panel;
            var homeForm          = homeFormMainPanel.TopLevelControl as Form;
            var parentForm        = homeForm as HomeForm;

            return parentForm;
        }
        public Image GetImage(HomeForm form)
        {
            var imageBytes  = form.Type.TypeIcon;
            var imageStream = new MemoryStream(imageBytes);
            Image image     = Image.FromStream(imageStream);

            return image;
        }
        public void SetImage(Image image)
        {
            TestResultControl_PictureBox_TypeIcon.Image = image;
        }
        public void SetType(HomeForm form)
        {
            TestResultControl_Label_Label2.Text = form.Type.TypeName.ToString();
            TestResultControl_Label_IE.Text     = form.Type.TypeCode[0].ToString();
            TestResultControl_Label_NS.Text     = form.Type.TypeCode[1].ToString();
            TestResultControl_Label_TF.Text     = form.Type.TypeCode[2].ToString();
            TestResultControl_Label_JP.Text     = form.Type.TypeCode[3].ToString();
        }
        public void SetRatios(HomeForm form)
        {
            TestResultControl_Label_EPercentage.Text = Convert.ToInt32(form.Ratios[0]).ToString() + "%";
            TestResultControl_Label_IPercentage.Text = Convert.ToInt32(form.Ratios[1]).ToString() + "%";
            TestResultControl_Label_SPercentage.Text = Convert.ToInt32(form.Ratios[2]).ToString() + "%";
            TestResultControl_Label_NPercentage.Text = Convert.ToInt32(form.Ratios[3]).ToString() + "%";
                                                                       
            TestResultControl_Label_FPercentage.Text = Convert.ToInt32(form.Ratios[4]).ToString() + "%";
            TestResultControl_Label_TPercentage.Text = Convert.ToInt32(form.Ratios[5]).ToString() + "%";
            TestResultControl_Label_PPercentage.Text = Convert.ToInt32(form.Ratios[6]).ToString() + "%";
            TestResultControl_Label_JPercentage.Text = Convert.ToInt32(form.Ratios[7]).ToString() + "%";
        }
        public void SetProgressBarValues(HomeForm form)
        {
            TestResultControl_ProgressBar_IE.Value = (form.Ratios[0] > form.Ratios[1]) ? Convert.ToInt32(form.Ratios[0]) : Convert.ToInt32(form.Ratios[1]);
            TestResultControl_ProgressBar_NS.Value = (form.Ratios[2] > form.Ratios[3]) ? Convert.ToInt32(form.Ratios[2]) : Convert.ToInt32(form.Ratios[3]);
            TestResultControl_ProgressBar_TF.Value = (form.Ratios[4] > form.Ratios[5]) ? Convert.ToInt32(form.Ratios[4]) : Convert.ToInt32(form.Ratios[5]);
            TestResultControl_ProgressBar_JP.Value = (form.Ratios[6] > form.Ratios[7]) ? Convert.ToInt32(form.Ratios[6]) : Convert.ToInt32(form.Ratios[7]);
        }
        private void TestResultsUserControl_Load(object sender, EventArgs e)
        {
            var parentForm = GetHomeForm();

            SetType(parentForm);
            SetRatios(parentForm);
            SetProgressBarValues(parentForm);

            var image = GetImage(parentForm);

            SetImage(image);
        }
    }
}
