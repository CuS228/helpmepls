using System;
using System.Drawing;
using System.Windows.Forms;

namespace MasterPol
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            SetupUI();
        }

        private void SetupUI()
        {
            this.Text = "Система управления «Мастер пол»";
            this.BackColor = Color.White;
            this.Size = new Size(800, 600);

            // Логотип
            PictureBox logo = new PictureBox();
            logo.Image = Image.FromFile("C:/Users/Admin/Documents/Недолужко/КОД 09.02.07-2-2025 Приложения к образцу задания Том 1 (2)/КОД 09.02.07-2-2025 Приложения к образцу задания Том 1 (1)/Ресурсы/Мастер пол.png");
            logo.SizeMode = PictureBoxSizeMode.Zoom;
            logo.Size = new Size(200, 100);
            logo.Location = new Point((this.Width - logo.Width) / 2, 20);
            this.Controls.Add(logo);

            // Заголовок
            Label title = new Label();
            title.Text = "Система управления «Мастер пол»";
            title.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            title.AutoSize = true;
            title.Location = new Point((this.Width - title.Width) / 2, logo.Bottom + 20);
            this.Controls.Add(title);

            // Кнопки навигации
            Button[] buttons = {
                new Button { Text = "Продукция", BackColor = Color.FromArgb(103, 186, 128) },
                new Button { Text = "Склад и материалы", BackColor = Color.FromArgb(103, 186, 128) },
                new Button { Text = "Производство", BackColor = Color.FromArgb(103, 186, 128) },
                new Button { Text = "Сотрудники", BackColor = Color.FromArgb(103, 186, 128) },
                new Button { Text = "Партнеры", BackColor = Color.FromArgb(103, 186, 128) }
            };

            int y = title.Bottom + 50;
            foreach (Button btn in buttons)
            {
                btn.Size = new Size(200, 50);
                btn.Location = new Point((this.Width - btn.Width) / 2, y);
                btn.ForeColor = Color.White;
                btn.Font = new Font("Segoe UI", 12, FontStyle.Bold);
                btn.Click += new EventHandler(NavigateToForm);
                this.Controls.Add(btn);
                y += btn.Height + 20;
            }
        }

        private void NavigateToForm(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            Form form = null;

            switch (btn.Text)
            {
                case "Продукция":
                    form = new ProductsForm();
                    break;
                case "Склад и материалы":
                    form = new WarehouseForm();
                    break;
                case "Производство":
                    form = new ProductionForm();
                    break;
                case "Сотрудники":
                    form = new EmployeesForm();
                    break;
                case "Партнеры":
                    form = new PartnersForm();
                    break;
            }

            if (form != null)
            {
                form.ShowDialog();
            }
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }
    }
}
