using System;
using System.Drawing;
using System.Windows.Forms;

namespace MasterPol
{
    public partial class ProductsForm : Form
    {
        public ProductsForm()
        {
            InitializeComponent();
            SetupUI();
        }

        private void SetupUI()
        {
            this.Text = "Продукция";
            this.BackColor = Color.White;
            this.Size = new Size(800, 600);

            // Заголовок
            Label title = new Label();
            title.Text = "Продукция";
            title.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            title.AutoSize = true;
            title.Location = new Point(20, 20);
            this.Controls.Add(title);

            // Поиск
            TextBox searchBox = new TextBox();
            searchBox.Text = "Поиск по названию";
            searchBox.Size = new Size(300, 30);
            searchBox.Location = new Point(20, title.Bottom + 20);
            this.Controls.Add(searchBox);

            // Таблица
            DataGridView dataGridView = new DataGridView();
            dataGridView.Size = new Size(740, 400);
            dataGridView.Location = new Point(20, searchBox.Bottom + 20);
            dataGridView.BackgroundColor = Color.FromArgb(244, 232, 211);
            dataGridView.Columns.Add("Name", "Наименование");
            dataGridView.Columns.Add("Article", "Артикул");
            dataGridView.Columns.Add("MinPrice", "Минимальная стоимость");
            dataGridView.Rows.Add("Ламинат Дуб дымчато-белый", "7750282", "1799,33");
            dataGridView.Rows.Add("Паркетная доска Ясень", "8758385", "4456,90");
            this.Controls.Add(dataGridView);
        }

        private void ProductsForm_Load(object sender, EventArgs e)
        {

        }
    }
}
