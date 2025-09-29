using MBTI_Search_Engine.Data;
using MBTI_Search_Engine.DataTransfer;
using MBTI_Search_Engine.Enums;
using MBTI_Search_Engine.Forms.Stage_1;
using MBTI_Search_Engine.Forms.Stage_3;
using MBTI_Search_Engine.Forms.Stage_3.FictionalCharacterManipulationForms;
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
    public partial class SearchEngineUserControl_001 : UserControl
    {
        public IEnumerable<FictionalCharacterDataTransfer> Entities { get; set; }
        public IEnumerable<FictionalCharacterDataTransfer> Entities1 { get; set; }
        public FictionalCharacterDataTransfer Entity { get; set; }

        public void Load2()
        {
            Entities  = Transfer.RetrieveAll(new FictionalCharacterTransfer()) as IEnumerable<FictionalCharacterDataTransfer>;
            Entities1 = Entities;

            characterIdDataGridViewTextBoxColumn.Visible     = false;
            characterIconDataGridViewImageColumn.ImageLayout = DataGridViewImageCellLayout.Zoom;
            FicControl_DataGridView.DataSource               = Entities;
        }
        public void Load1()
        {
            characterIdDataGridViewTextBoxColumn.Visible     = false;
            characterIconDataGridViewImageColumn.ImageLayout = DataGridViewImageCellLayout.Zoom;
            FicControl_DataGridView.DataSource               = Entities;
        }

        public SearchEngineUserControl_001()
        {
            InitializeComponent();

        }

        private void ShowMessage(string text, MessageFormEnum option)
        {
            MessageForm message = new MessageForm(text, option);
            message.Show();
        }
        private void ToAddForm()
        {
            var panel = this.Parent as Panel;
            var parentForm = panel.TopLevelControl as Forms.Stage_3.HomeForm;

            AddForm form = new AddForm();

            parentForm.Hide();
            form.ShowDialog();

            form = null;

            Load2();
            parentForm.Show();
        }
        private void ToUpdateForm(CharacterFictionalEntity entity)
        {
            var panel = this.Parent as Panel;
            var parentForm = panel.TopLevelControl as Forms.Stage_3.HomeForm;

            UpdateForm form = new UpdateForm(entity);

            parentForm.Hide();

            form.ShowDialog();
            form = null;

            Load2();
            parentForm.Show();
        }
        private CharacterFictionalEntity FillEntity(DataGridView data)
        {
            var cells = new List<string>();

            cells.Add(data.SelectedCells[0].Value.ToString());
            cells.Add(data.SelectedCells[1].Value.ToString());
            cells.Add(data.SelectedCells[2].Value.ToString());
            cells.Add(data.SelectedCells[3].Value.ToString());
            cells.Add(data.SelectedCells[4].Value.ToString());
            cells.Add(data.SelectedCells[5].Value.ToString());

            var entity = new CharacterFictionalEntity()
            {
                CharacterId        = Convert.ToInt32(cells.ElementAt(0)),
                CharacterIcon      = (byte[])FicControl_DataGridView.SelectedCells[1].Value,
                CharacterGender    = cells.ElementAt(3),
                CharacterName      = cells.ElementAt(2),
                CharacterAnimeName = cells.ElementAt(4),
                Type               = SearchEngineHandler.GetType(cells.ElementAt(5))
            };

            return entity;
        }
        private CharacterFictionalEntity FillEntity(DataGridViewRow row)
        {
            var cells = new List<string>();

            cells.Add(row.Cells[0].Value.ToString());
            cells.Add(row.Cells[1].Value.ToString());
            cells.Add(row.Cells[2].Value.ToString());
            cells.Add(row.Cells[3].Value.ToString());
            cells.Add(row.Cells[4].Value.ToString());
            cells.Add(row.Cells[5].Value.ToString());

            var entity = new CharacterFictionalEntity()
            {
                CharacterId = Convert.ToInt32(cells.ElementAt(0)),
                CharacterIcon = (byte[])row.Cells[1].Value,
                CharacterGender = cells.ElementAt(3),
                CharacterName = cells.ElementAt(2),
                CharacterAnimeName = cells.ElementAt(4),
                Type = SearchEngineHandler.GetType(cells.ElementAt(5))
            };

            return entity;
        }
        private void SearchEngineUserControl_001_Load(object sender, EventArgs e)
        {
            Load2();
        }
        private void FicControl_ComboBox_Filter_TextChanged(object sender, EventArgs e)
        {
            Entities = SearchEngineHandler.RetrieveFilter(Entities,FicControl_ComboBox_Filter.Text);
            Load1();
        }
        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Entities = SearchEngineHandler.SearchFictional(Entities1, FicControl_TextBox_Search.Text);
            Load1();
        }
        private void pictureBox2_Click_1(object sender, EventArgs e)
        {

        }
        private void FicControl_TextBox_Search_TextChanged(object sender, EventArgs e)
        {
            Entities = SearchEngineHandler.SearchFictional(Entities1, FicControl_TextBox_Search.Text);
            Load1();
        }
        private void FicControl_DataGridView_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            var index   = e.RowIndex;
            var row     = FicControl_DataGridView.Rows[index];
            var entity  = FillEntity(row);

            ToUpdateForm(entity);
        }
        private void FicControl_DataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }
        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                var entity = FillEntity(FicControl_DataGridView);

                ToUpdateForm(entity);
            }
            catch
            {             
                ShowMessage("\r\nمن فضلك قم بتحديد شخصية من الشخصيات أعلاه بالضغط على يمين الصف بجانب صورة الشخصية.", MessageFormEnum.ErrorMessage);
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            ToAddForm();
        }
    }
}
