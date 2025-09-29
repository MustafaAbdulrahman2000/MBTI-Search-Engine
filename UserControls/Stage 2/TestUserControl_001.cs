using MBTI_Search_Engine.Data;
using MBTI_Search_Engine.DataTransfer;
using MBTI_Search_Engine.Enums;
using MBTI_Search_Engine.Forms.Stage_1;
using MBTI_Search_Engine.Forms.Stage_3;
using MBTI_Search_Engine.Logic.Interfaces;
using MBTI_Search_Engine.Logic.MainClasses;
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

namespace MBTI_Search_Engine.UserControls.Stage_2
{
    public partial class TestUserControl_001 : UserControl
    {
        int count  = 1;
        int count1 = 1;
        int count2 = 2;

        decimal[] ratios  = new decimal[8];
        string [] answers = new string[40];

        string answer11 = "";
        string answer12 = "";
        string answer21 = "";
        string answer22 = "";

        TypeEntity type;

        IEnumerable<QuestionEntity> test        = new List<QuestionEntity>();
        IEnumerable<QuestionEntity> questions   = new List<QuestionEntity>();
        IEnumerable<QuestionDataTransfer> model = new List<QuestionDataTransfer>();
        IEnumerable<string> answers1            = new List<string>();

        public TestUserControl_001()
        {
            InitializeComponent();

            
            test = TestBuilder.BuildTest();


            if (count == 1)
                TestControl_PictureBox_Previous.Visible = false;

        }

        private Forms.Stage_1.HomeForm GetHomeForm()
        {
            var homeFormMainPanel = this.Parent as Panel;
            var homeForm1 = homeFormMainPanel.TopLevelControl as Form;
            var parentForm = homeForm1 as Forms.Stage_1.HomeForm;

            return parentForm;
        }
        private void ShowMessage(string text, MessageFormEnum option)
        {
            MessageForm message = new MessageForm(text, option);
            message.Show();
        }
        private void AnalyzePersonality(Forms.Stage_1.HomeForm form)
        {
            form.QuestionDataTransfers = TestAnalyzer.CombineTestWithAnswers(test, answers);

            var typeCode = TestAnalyzer.AnalyzePersonalityType(form.QuestionDataTransfers);
            ratios   = TestAnalyzer.AnalyzePersonalityRatios(form.QuestionDataTransfers);
            type     = DatabaseConnector.GetEntity(new TypeBehavior(), typeCode) as TypeEntity;

            form.Entity.TypeId = type.TypeId;

            DatabaseConnector.UpdateEntity(new UserProfileBehavior()
            {
                Entity = form.Entity
            });

            form.Transfer = Transfer.Create(new UserProfileTransfer(), new List<IDatabaseEntity>() { form.Entity, form.Entity1 }) as UserProfileDataTransfer;
            form.Transfer.TypeId = type.TypeId;

            DatabaseConnector.AddEntity(new UserRatioBehavior()
            {
                Entity = new UserRatioEntity()
                {
                    RatioId = form.Transfer.UserId,
                    ERatio = ratios[0],
                    IRatio = ratios[1],
                    SRatio = ratios[2],
                    NRatio = ratios[3],
                    FRatio = ratios[4],
                    TRatio = ratios[5],
                    PRatio = ratios[6],
                    JRatio = ratios[7]
                }
            });
        }
        private void HideChoiceIcons()
        {
            TestControl_PictureBox_Choice1.Visible = false;
            TestControl_PictureBox_Choice2.Visible = false;
            TestControl_PictureBox_Choice3.Visible = false;
            TestControl_PictureBox_Choice4.Visible = false;
        }
        private void ShowChoiceIcons(string answer1,string answer2)
        {
            if      (answer1 == answer11)
            {
                TestControl_PictureBox_Choice1.Visible = true;
            }
            else if (answer1 == answer12)
            {
                TestControl_PictureBox_Choice2.Visible = true;
            }

            if      (answer2 == answer21)
            {
                TestControl_PictureBox_Choice3.Visible = true;
            }
            else if (answer2 == answer22)
            {
                TestControl_PictureBox_Choice4.Visible = true;
            }
        }
        private void ShowPageQuestions(int count,int count1,int count2)
        {
            questions = test.Skip((count - 1) * 2).Take(2);

            TestControl_Label_Number1.Text        = count1.ToString();
            TestControl_Label_QuestionTitle1.Text = questions.ElementAt(0).QuestionTitle.ToString();
            TestControl_Button_FirstAnswer1.Text  = questions.ElementAt(0).QuestionFirstAnswer.ToString();
            TestControl_Button_SecondAnswer1.Text = questions.ElementAt(0).QuestionSecondAnswer.ToString();


            TestControl_Label_Number2.Text        = count2.ToString();
            TestControl_Label_QuestionTitle2.Text = questions.ElementAt(1).QuestionTitle.ToString();
            TestControl_Button_FirstAnswer2.Text  = questions.ElementAt(1).QuestionFirstAnswer.ToString();
            TestControl_Button_SecondAnswer2.Text = questions.ElementAt(1).QuestionSecondAnswer.ToString();
        }
        private void GetCurrentAnswers()
        {
            answer11 = TestControl_Button_FirstAnswer1.Text.ToString();
            answer12 = TestControl_Button_SecondAnswer1.Text.ToString();
            answer21 = TestControl_Button_FirstAnswer2.Text.ToString();
            answer22 = TestControl_Button_SecondAnswer2.Text.ToString();
        }
        private void Choose_001(string choice,PictureBox box1,PictureBox box2)
        {
            answers[count1 - 1] = choice;

            if (box1.Visible == true)
                box1.Visible = false;

            box2.Visible = true;
        }
        private void Choose_002(string choice, PictureBox box1, PictureBox box2)
        {
            answers[count2 - 1] = choice;

            if (box1.Visible == true)
                box1.Visible = false;

            box2.Visible = true;
        }
        private void label8_Click(object sender, EventArgs e)
        {

        }
        private void button3_Click(object sender, EventArgs e)
        {

        }
        private void button4_Click(object sender, EventArgs e)
        {

        }
        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }
        private void TestUserControl_001_Load(object sender, EventArgs e)
        {
            TestControl_Label_Counter.Text = count.ToString();

            ShowPageQuestions(count, count1, count2);
        }
        private void button4_Click_1(object sender, EventArgs e)
        {
            Choose_002(TestControl_Button_FirstAnswer2.Text.ToString(), TestControl_PictureBox_Choice4, TestControl_PictureBox_Choice3);
        }
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            if (answers[count1-1] is not null && answers[count2-1] is not null)
            {
                if (count < 20)
                {
                    count++;

                    if (count == 20)
                    {
                        TestControl_PictureBox_Next.Image = Image.FromFile(@"C:\Users\techno lab\source\repos\.Net projects\MBTI_Search_Engine\Images\Side Bar Icons\Personality Icon.png");
                    }
                    
                    HideChoiceIcons();

                    count1 += 2;
                    count2 += 2;

                    ShowPageQuestions(count, count1, count2);
                    GetCurrentAnswers();
                    ShowChoiceIcons(answers[count1 - 1], answers[count2 - 1]);
                    
                    TestControl_Label_Counter.Text = count.ToString();
                    TestControl_PictureBox_Previous.Visible = true;                    
                }
                else
                {
                    var parentForm = GetHomeForm();

                    AnalyzePersonality(parentForm);

                    parentForm.Hide();

                    Forms.Stage_3.HomeForm homeForm2 = new Forms.Stage_3.HomeForm(parentForm.Transfer, type,ratios);
                    homeForm2.Show();
                }
            }
            else
            {
                ShowMessage("برجاء الإجابة على جميع الأسئلة قبل الانتقال للصفحة التالية.", MessageFormEnum.ErrorMessage);
            }
        }
        private void pictureBox2_Click(object sender, EventArgs e)
        {
            if (count == 1)
                TestControl_PictureBox_Previous.Visible = false;

            else if (count > 1)
            {
                count--;

                if (count == 2)
                    TestControl_PictureBox_Previous.Visible = false;
                
                else if (count ==19)
                    TestControl_PictureBox_Next.Image = Image.FromFile(@"E:\.Net projects\MBTI Engine project\Project Stages\Project Stage 4\Task 1\Design Components\Icons\Transactions Icons\Previous Icon.png");

                count1 -= 2;
                count2 -= 2;

                HideChoiceIcons();
                ShowPageQuestions(count, count1, count2);
                GetCurrentAnswers();
                ShowChoiceIcons(answers[count1 - 1], answers[count2 - 1]);

                TestControl_Label_Counter.Text = count.ToString();
                TestControl_PictureBox_Previous.Visible = true;
            }
        }
        private void TestControl_Button_FirstAnswer1_Click(object sender, EventArgs e)
        {
            Choose_001(TestControl_Button_FirstAnswer1.Text.ToString(), TestControl_PictureBox_Choice2, TestControl_PictureBox_Choice1);
        }
        private void TestControl_Button_SecondAnswer1_Click(object sender, EventArgs e)
        {
            Choose_001(TestControl_Button_SecondAnswer1.Text.ToString(), TestControl_PictureBox_Choice1, TestControl_PictureBox_Choice2);
        }
        private void TestControl_Button_SecondAnswer2_Click(object sender, EventArgs e)
        {
            Choose_002(TestControl_Button_SecondAnswer2.Text.ToString(), TestControl_PictureBox_Choice3, TestControl_PictureBox_Choice4);
        }
        private void TestControl_PictureBox_Previous_MouseHover(object sender, EventArgs e)
        {
            TestControl_PictureBox_Previous.BackColor = Color.MediumAquamarine;
        }
        private void TestControl_PictureBox_Previous_MouseLeave(object sender, EventArgs e)
        {
            TestControl_PictureBox_Previous.BackColor = Color.WhiteSmoke;
        }
        private void TestControl_PictureBox_Next_MouseHover(object sender, EventArgs e)
        {
            TestControl_PictureBox_Next.BackColor = Color.MediumAquamarine;
        }
        private void TestControl_PictureBox_Next_MouseLeave(object sender, EventArgs e)
        {
            TestControl_PictureBox_Next.BackColor = Color.WhiteSmoke;
        }
    }
}
