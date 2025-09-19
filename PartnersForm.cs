using System;
using System.Drawing;
using System.Windows.Forms;

namespace MasterPol
{
    public partial class PartnersForm : Form
    {
        public PartnersForm()
        {
            InitializeComponent();
            SetupUI();
        }

        private void SetupUI()
        {
            this.Text = "Партнеры";
            this.BackColor = Color.White;
            this.Size = new Size(800, 600);

            // Заголовок
            Label title = new Label();
            title.Text = "Партнеры";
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
            dataGridView.Columns.Add("Rating", "Рейтинг");
            dataGridView.Columns.Add("Sales", "Объем продаж");
            dataGridView.Rows.Add("База Строитель", "7", "15500");
            dataGridView.Rows.Add("МонтажПро", "10", "670000");
            this.Controls.Add(dataGridView);

            // Кнопка добавления
            Button addButton = new Button();
            addButton.Text = "Добавить партнера";
            addButton.BackColor = Color.FromArgb(103, 186, 128);
            addButton.ForeColor = Color.White;
            addButton.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            addButton.Size = new Size(200, 50);
            addButton.Location = new Point((this.Width - addButton.Width) / 2, dataGridView.Bottom + 20);
            this.Controls.Add(addButton);
        }

        private void PartnersForm_Load(object sender, EventArgs e)
        {

        }
    }
}
