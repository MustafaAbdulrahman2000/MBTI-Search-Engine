using MBTI_Search_Engine.Data;
using MBTI_Search_Engine.DataTransfer;
using MBTI_Search_Engine.Enums;
using MBTI_Search_Engine.Forms.Stage_1;
using MBTI_Search_Engine.Forms.Stage_3;
using MBTI_Search_Engine.Forms.Stage_3.RealCharacterManipulationForms;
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
    public partial class SearchEngineUserControl_002 : UserControl
    {
        public IEnumerable<RealCharacterDataTransfer> Entities { get; set; }
        public IEnumerable<RealCharacterDataTransfer> Entities1 { get; set; }

        public void Load2()
        {   
            Entities  = Transfer.RetrieveAll(new RealCharacterTransfer()) as IEnumerable<RealCharacterDataTransfer>;
            Entities1 = Entities;

            characterIdDataGridViewTextBoxColumn.Visible     = false;
            characterIconDataGridViewImageColumn.ImageLayout = DataGridViewImageCellLayout.Zoom;
            RealControl_DataGridView.DataSource              = Entities;
        }
        public void Load1()
        {
            characterIdDataGridViewTextBoxColumn.Visible     = false;
            characterIconDataGridViewImageColumn.ImageLayout = DataGridViewImageCellLayout.Zoom;
            RealControl_DataGridView.DataSource              = Entities;
        }

        public SearchEngineUserControl_002()
        {
            InitializeComponent();
        }

        private void ToUpdateForm(CharacterRealEntity entity)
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
        private void ShowMessage(string text, MessageFormEnum option)
        {
            MessageForm message = new MessageForm(text, option);
            message.Show();
        }
        private CharacterRealEntity FillEntity(DataGridView data)
        {
            var cells = new List<string>();

            cells.Add(data.SelectedCells[0].Value.ToString());
            cells.Add(data.SelectedCells[1].Value.ToString());
            cells.Add(data.SelectedCells[2].Value.ToString());
            cells.Add(data.SelectedCells[3].Value.ToString());
            cells.Add(data.SelectedCells[4].Value.ToString());
            cells.Add(data.SelectedCells[5].Value.ToString());
            cells.Add(data.SelectedCells[6].Value.ToString());
            cells.Add(data.SelectedCells[7].Value.ToString());
            cells.Add(data.SelectedCells[8].Value.ToString());

            var entity = new CharacterRealEntity()
            {
                CharacterId = Convert.ToInt32(cells.ElementAt(0)),
                CharacterIcon = (byte[])RealControl_DataGridView.SelectedCells[1].Value,
                CharacterName = cells.ElementAt(2),
                CharacterGender = cells.ElementAt(3),
                CharacterBirthDate = Convert.ToDateTime(cells.ElementAt(4)),
                CharacterDieDate = Convert.ToDateTime(cells.ElementAt(5)),
                CharacterBirthPlace = cells.ElementAt(6),
                CharacterCategory = cells.ElementAt(7),
                Type = SearchEngineHandler.GetType(cells.ElementAt(8))
            };

            return entity;
        }
        private CharacterRealEntity FillEntity(DataGridViewRow row)
        {
            var cells = new List<string>();

            cells.Add(row.Cells[0].Value.ToString());
            cells.Add(row.Cells[1].Value.ToString());
            cells.Add(row.Cells[2].Value.ToString());
            cells.Add(row.Cells[3].Value.ToString());
            cells.Add(row.Cells[4].Value.ToString());
            cells.Add(row.Cells[5].Value.ToString());
            cells.Add(row.Cells[6].Value.ToString());
            cells.Add(row.Cells[7].Value.ToString());
            cells.Add(row.Cells[8].Value.ToString());

            var entity = new CharacterRealEntity()
            {
                CharacterId = Convert.ToInt32(cells.ElementAt(0)),
                CharacterIcon = (byte[])row.Cells[1].Value,
                CharacterName = cells.ElementAt(2),
                CharacterGender = cells.ElementAt(3),
                CharacterBirthDate = Convert.ToDateTime(cells.ElementAt(4)),
                CharacterDieDate = Convert.ToDateTime(cells.ElementAt(5)),
                CharacterBirthPlace = cells.ElementAt(6),
                CharacterCategory = cells.ElementAt(7),
                Type = SearchEngineHandler.GetType(cells.ElementAt(8))
            };

            return entity;
        }
        private void SearchEngineUserControl_002_Load(object sender, EventArgs e)
        {
            Load2();
        }
        private void RealControl_ComboBox_Filter_TextChanged(object sender, EventArgs e)
        {
            Entities = SearchEngineHandler.RetrieveFilterReal(Entities,RealControl_ComboBox_Filter.Text);
            Load1();
        }
        private void RealControl_ComboBox_CategoryFilter_TextChanged(object sender, EventArgs e)
        {
            Entities = SearchEngineHandler.RetrieveCategoryFilterReal(Entities1, RealControl_ComboBox_CategoryFilter.Text);
            Load1();
        }
        private void RealControl_TextBox_Search_TextChanged(object sender, EventArgs e)
        {
            Entities = SearchEngineHandler.SearchReal(Entities1,RealControl_TextBox_Search.Text);
            Load1();
        }
        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Entities = SearchEngineHandler.SearchReal(Entities1, RealControl_TextBox_Search.Text);
            Load1();
        }
        private void RealControl_DataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void RealControl_DataGridView_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {


        }
        private void RealControl_Button_Update_Click(object sender, EventArgs e)
        {
            try
            {
                var entity = FillEntity(RealControl_DataGridView);
                
                ToUpdateForm(entity);
            }
            catch
            {
                ShowMessage("\r\nمن فضلك قم بتحديد شخصية من الشخصيات أعلاه بالضغط على يمين الصف بجانب صورة الشخصية.", MessageFormEnum.ErrorMessage);
            }
        }
        private void RealControl_Button_Add_Click(object sender, EventArgs e)
        {
            ToAddForm();
        }
        private void RealControl_DataGridView_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            var index  = e.RowIndex;
            var row    = RealControl_DataGridView.Rows[index];
            var entity = FillEntity(row);

            ToUpdateForm(entity);
        }
    }
}
