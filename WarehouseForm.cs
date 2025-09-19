using System;
using System.Drawing;
using System.Windows.Forms;

namespace MasterPol
{
    public partial class WarehouseForm : Form
    {
        public WarehouseForm()
        {
            InitializeComponent();
            SetupUI();
        }

        private void SetupUI()
        {
            this.Text = "Склад и материалы";
            this.BackColor = Color.White;
            this.Size = new Size(800, 600);

            // Заголовок
            Label title = new Label();
            title.Text = "Склад и материалы";
            title.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            title.AutoSize = true;
            title.Location = new Point(20, 20);
            this.Controls.Add(title);

            // Таблица
            DataGridView dataGridView = new DataGridView();
            dataGridView.Size = new Size(740, 400);
            dataGridView.Location = new Point(20, title.Bottom + 20);
            dataGridView.BackgroundColor = Color.FromArgb(244, 232, 211);
            dataGridView.Columns.Add("Name", "Наименование");
            dataGridView.Columns.Add("Quantity", "Количество");
            dataGridView.Columns.Add("MinQuantity", "Минимальное количество");
            dataGridView.Rows.Add("Дубовая доска", "500", "100");
            dataGridView.Rows.Add("Ламинат", "300", "50");
            this.Controls.Add(dataGridView);
        }

        private void WarehouseForm_Load(object sender, EventArgs e)
        {

        }
    }
}
