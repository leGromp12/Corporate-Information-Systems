using Microsoft.EntityFrameworkCore;
using StudentPerformanceEFApp.Data;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace StudentPerformanceEFApp
{
    public partial class Form1 : Form
    {
        private readonly string connectionString =
            @"Server=.\SQLEXPRESS;Database=StudentPerformance;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;";

        private readonly Button btnLoadData = new Button();

        private readonly DataGridView dgvData = new DataGridView();

        private readonly Label lblCount = new Label();

        public Form1()
        {
            InitializeComponent();

            InitializeInterface();
        }

        private void InitializeInterface()
        {
            // Налаштування головного вікна
            Text = "Успішність студентів — Entity Framework Core";
            Size = new Size(1200, 650);
            MinimumSize = new Size(800, 450);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 10);

            // Верхня панель
            Panel topPanel = new Panel();

            topPanel.Dock = DockStyle.Top;
            topPanel.Height = 70;
            topPanel.BackColor = Color.WhiteSmoke;

            // Кнопка завантаження
            btnLoadData.Text = "Завантажити дані";
            btnLoadData.Location = new Point(15, 15);
            btnLoadData.Size = new Size(190, 40);
            btnLoadData.BackColor = Color.SteelBlue;
            btnLoadData.ForeColor = Color.White;
            btnLoadData.FlatStyle = FlatStyle.Flat;
            btnLoadData.FlatAppearance.BorderSize = 0;
            btnLoadData.Cursor = Cursors.Hand;

            btnLoadData.Click += btnLoadData_Click;

            // Кількість записів
            lblCount.Text = "Кількість записів: 0";
            lblCount.AutoSize = true;
            lblCount.Location = new Point(225, 25);

            topPanel.Controls.Add(btnLoadData);
            topPanel.Controls.Add(lblCount);

            // Налаштування таблиці
            dgvData.Dock = DockStyle.Fill;

            dgvData.ReadOnly = true;

            dgvData.AllowUserToAddRows = false;
            dgvData.AllowUserToDeleteRows = false;

            dgvData.AutoGenerateColumns = true;

            dgvData.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.AllCells;

            dgvData.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvData.MultiSelect = false;
            dgvData.RowHeadersVisible = false;

            dgvData.BackgroundColor = Color.White;

            dgvData.BorderStyle = BorderStyle.None;

            dgvData.AlternatingRowsDefaultCellStyle.BackColor =
                Color.AliceBlue;

            dgvData.RowTemplate.Height = 30;

            dgvData.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            // Додавання компонентів на форму
            Controls.Add(dgvData);
            Controls.Add(topPanel);
        }

        private async void btnLoadData_Click(
            object? sender,
            EventArgs e)
        {
            try
            {
                btnLoadData.Enabled = false;

                var options = new DbContextOptionsBuilder
                    <StudentPerformanceContext>()
                    .UseSqlServer(connectionString)
                    .Options;

                using var db =
                    new StudentPerformanceContext(options);

                var data = await (
                    from er in db.ExamResults

                    join s in db.Students
                        on er.StudentId equals s.StudentId

                    join sub in db.Subjects
                        on er.SubjectId equals sub.SubjectId

                    join t in db.Teachers
                        on sub.TeacherId equals t.TeacherId

                    orderby s.LastName,
                            s.FirstName,
                            er.ExamDate

                    select new
                    {
                        StudentID = s.StudentId,

                        s.LastName,
                        s.FirstName,
                        s.MiddleName,

                        s.Address,
                        s.Phone,
                        s.BirthDate,

                        s.ScholarshipAmount,

                        sub.SubjectName,

                        er.ExamDate,
                        er.Grade,

                        TeacherLastName = t.LastName,

                        TeacherFirstName = t.FirstName,

                        TeacherMiddleName = t.MiddleName
                    }
                ).ToListAsync();

                dgvData.DataSource = data;

                SetColumnHeaders();

                lblCount.Text =
                    $"Кількість записів: {data.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Помилка завантаження даних:\n" +
                    ex.Message,
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            finally
            {
                btnLoadData.Enabled = true;
            }
        }

        private void SetColumnHeaders()
        {
            string[] headers =
            {
                "ID студента",
                "Прізвище",
                "Ім'я",
                "По батькові",
                "Домашня адреса",
                "Телефон",
                "Дата народження",
                "Стипендія, грн",
                "Предмет",
                "Дата складання",
                "Оцінка",
                "Прізвище викладача",
                "Ім'я викладача",
                "По батькові викладача"
            };

            for (int i = 0; i < headers.Length; i++)
            {
                dgvData.Columns[i].HeaderText = headers[i];
            }

            dgvData.Columns[6].DefaultCellStyle.Format =
                "dd.MM.yyyy";

            dgvData.Columns[7].DefaultCellStyle.Format =
                "N2";

            dgvData.Columns[9].DefaultCellStyle.Format =
                "dd.MM.yyyy";

            dgvData.AutoResizeColumns();
        }
    }
}