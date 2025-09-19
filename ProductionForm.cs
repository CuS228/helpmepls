using System;
using System.Drawing;
using System.Windows.Forms;

namespace MasterPol
{
    public partial class ProductionForm : Form
    {
        public ProductionForm()
        {
            InitializeComponent();
            SetupUI();
        }

        private void SetupUI()
        {
            this.Text = "Производство";
            this.BackColor = Color.White;
            this.Size = new Size(800, 600);

            // Заголовок
            Label title = new Label();
            title.Text = "Производство";
            title.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            title.AutoSize = true;
            title.Location = new Point(20, 20);
            this.Controls.Add(title);

            // Таблица
            DataGridView dataGridView = new DataGridView();
            dataGridView.Size = new Size(740, 400);
            dataGridView.Location = new Point(20, title.Bottom + 20);
            dataGridView.BackgroundColor = Color.FromArgb(244, 232, 211);
            dataGridView.Columns.Add("Product", "Продукция");
            dataGridView.Columns.Add("Status", "Статус");
            dataGridView.Rows.Add("Ламинат Дуб дымчато-белый", "В производстве");
            dataGridView.Rows.Add("Паркетная доска Ясень", "Готово");
            this.Controls.Add(dataGridView);
        }

        private void ProductionForm_Load(object sender, EventArgs e)
        {

        }
    }
}
