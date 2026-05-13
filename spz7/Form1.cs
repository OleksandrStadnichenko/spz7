namespace spz7
{
    public partial class fMain : Form
    {
        public fMain()
        {
            InitializeComponent();
            gvAnimals.AutoGenerateColumns = false;
            gvAnimals.DataSource = bindSrcAnimals;

            ConfigureGridColumns();


            bindSrcAnimals.Add(new Animal("Рекс", "Пес", "Вівчарка", 24, 32.5, 45.0, true, true));
        }

        private void fMain_Resize(object sender, EventArgs e)
        {
            int buttonsSize = 5 * btnAdd.Width + 2 * tsSeparator1.Width + 30;
            btnExit.Margin = new Padding(Width - buttonsSize, 0, 0, 0);
        }

        private void fMain_Load(object sender, EventArgs e)
        {
            OnResize(EventArgs.Empty);
        }
        private void ConfigureGridColumns()
        {
            gvAnimals.Columns.Clear();

            DataGridViewColumn column = new DataGridViewTextBoxColumn();
            column.DataPropertyName = "Name";
            column.Name = "Кличка";
            gvAnimals.Columns.Add(column);

            column = new DataGridViewTextBoxColumn();
            column.DataPropertyName = "Species";
            column.Name = "Вид";
            gvAnimals.Columns.Add(column);

            column = new DataGridViewTextBoxColumn();
            column.DataPropertyName = "Breed";
            column.Name = "Порода";
            gvAnimals.Columns.Add(column);

            column = new DataGridViewTextBoxColumn();
            column.DataPropertyName = "AgeMonths";
            column.Name = "Вік (міс.)";
            gvAnimals.Columns.Add(column);

            column = new DataGridViewTextBoxColumn();
            column.DataPropertyName = "Weight";
            column.Name = "Вага (кг)";
            gvAnimals.Columns.Add(column);

            column = new DataGridViewTextBoxColumn();
            column.DataPropertyName = "DailyFoodCost";
            column.Name = "Корм/день (грн)";
            gvAnimals.Columns.Add(column);

            column = new DataGridViewCheckBoxColumn();
            column.DataPropertyName = "IsVaccinated";
            column.Name = "Вакцинація";
            column.Width = 90;
            gvAnimals.Columns.Add(column);

            column = new DataGridViewCheckBoxColumn();
            column.DataPropertyName = "IsPredator";
            column.Name = "Хижак";
            column.Width = 70;
            gvAnimals.Columns.Add(column);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Очистити всі записи про тварин?", "Підтвердження",
    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                bindSrcAnimals.Clear();
            }
        }

        private void btnDel_Click(object sender, EventArgs e)
        {
            if (bindSrcAnimals.Current != null)
            {
                if (MessageBox.Show("Видалити вибраний запис?", "Видалення",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    bindSrcAnimals.RemoveCurrent();
                }
            }
            else
            {
                MessageBox.Show("Немає записів для видалення.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Animal newAnimal = new Animal();

            fAnimal form = new fAnimal(newAnimal);

            if (form.ShowDialog() == DialogResult.OK)
            {
                bindSrcAnimals.Add(newAnimal);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {

            Animal selectedAnimal = (Animal)bindSrcAnimals.Current;

            if (selectedAnimal != null)
            {

                fAnimal form = new fAnimal(selectedAnimal);

                if (form.ShowDialog() == DialogResult.OK)
                {

                    bindSrcAnimals.ResetCurrentItem();
                }
            }
            else
            {
                MessageBox.Show("Будь ласка, виберіть тварину з таблиці для редагування!",
                                "Увага", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
