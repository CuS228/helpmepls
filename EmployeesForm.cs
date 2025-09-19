using System;
using System.Drawing;
using System.Windows.Forms;

namespace MasterPol
{
    public partial class EmployeesForm : Form
    {
        public EmployeesForm()
        {
            InitializeComponent();
            SetupUI();
        }

        private void SetupUI()
        {
            this.Text = "Сотрудники";
            this.BackColor = Color.White;
            this.Size = new Size(800, 600);

            // Заголовок
            Label title = new Label();
            title.Text = "Сотрудники";
            title.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            title.AutoSize = true;
            title.Location = new Point(20, 20);
            this.Controls.Add(title);

            // Таблица
            DataGridView dataGridView = new DataGridView();
            dataGridView.Size = new Size(740, 400);
            dataGridView.Location = new Point(20, title.Bottom + 20);
            dataGridView.BackgroundColor = Color.FromArgb(244, 232, 211);
            dataGridView.Columns.Add("Name", "ФИО");
            dataGridView.Columns.Add("Position", "Должность");
            dataGridView.Rows.Add("Иванов Иван Иванович", "Менеджер");
            dataGridView.Rows.Add("Петров Петр Петрович", "Мастер производства");
            this.Controls.Add(dataGridView);
        }

        private void EmployeesForm_Load(object sender, EventArgs e)
        {

        }
    }
}
