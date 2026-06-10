using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Laba9
{
    public partial class Form1 : Form
    {
        private CheckBox chkFromFile;
        private Label lblYear;
        private TextBox txtYear;
        private Button btnCalc;
        private Label lblResult;
        private RichTextBox rtbLog;
        private Label lblLog;

        private const string FilePath = "data.txt";

        public Form1()
        {
            InitializeComponent();
            SetupUI();
        }

        private void SetupUI()
        {
            this.Text = "Лаб. роб. №9. Варіант 11 — Калькулятор віку";
            this.ClientSize = new Size(480, 420);
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 10);

            var lblTitle = new Label
            {
                Text = "Калькулятор віку",
                Font = new Font("Segoe UI", 15, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 30, 60),
                AutoSize = true,
                Location = new Point(20, 18)
            };
            this.Controls.Add(lblTitle);

            var lblSub = new Label
            {
                Text = "Визначення вікової категорії людини",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.Gray,
                AutoSize = true,
                Location = new Point(22, 50)
            };
            this.Controls.Add(lblSub);

            var sep = new Panel
            {
                Size = new Size(440, 1),
                Location = new Point(20, 75),
                BackColor = Color.FromArgb(210, 215, 230)
            };
            this.Controls.Add(sep);

            chkFromFile = new CheckBox
            {
                Text = "Зчитати рік народження з файлу (data.txt)",
                AutoSize = true,
                Location = new Point(20, 90),
                ForeColor = Color.FromArgb(50, 50, 80)
            };
            chkFromFile.CheckedChanged += ChkFromFile_CheckedChanged;
            this.Controls.Add(chkFromFile);

            lblYear = new Label
            {
                Text = "Рік народження:",
                AutoSize = true,
                Location = new Point(20, 130),
                ForeColor = Color.FromArgb(50, 50, 80)
            };
            this.Controls.Add(lblYear);

            txtYear = new TextBox
            {
                Location = new Point(20, 153),
                Size = new Size(200, 28),
                Font = new Font("Segoe UI", 11),
                
            };
            this.Controls.Add(txtYear);

            btnCalc = new Button
            {
                Text = "Визначити категорію",
                Location = new Point(20, 198),
                Size = new Size(200, 38),
                BackColor = Color.FromArgb(99, 102, 241),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnCalc.FlatAppearance.BorderSize = 0;
            btnCalc.Click += BtnCalc_Click;
            this.Controls.Add(btnCalc);

            lblResult = new Label
            {
                Text = "",
                Location = new Point(20, 250),
                Size = new Size(440, 50),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 30, 60)
            };
            this.Controls.Add(lblResult);

            lblLog = new Label
            {
                Text = "Записано у файл (data.txt):",
                AutoSize = true,
                Location = new Point(20, 305),
                ForeColor = Color.Gray,
                Font = new Font("Segoe UI", 9)
            };
            this.Controls.Add(lblLog);

            rtbLog = new RichTextBox
            {
                Location = new Point(20, 325),
                Size = new Size(440, 75),
                BackColor = Color.FromArgb(240, 241, 248),
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Consolas", 9),
                ReadOnly = true,
                ForeColor = Color.FromArgb(60, 60, 100)
            };
            this.Controls.Add(rtbLog);
        }

        private void ChkFromFile_CheckedChanged(object sender, EventArgs e)
        {
            bool fromFile = chkFromFile.Checked;
            txtYear.Visible = !fromFile;
            lblYear.Visible = !fromFile;
        }

        private void BtnCalc_Click(object sender, EventArgs e)
        {
            int birthYear;

            if (chkFromFile.Checked)
            {
                if (!File.Exists(FilePath))
                {
                    MessageBox.Show("Файл data.txt не знайдено!\nСтворіть файл і запишіть у нього рік народження.",
                        "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string content = File.ReadAllText(FilePath).Trim();
                if (!int.TryParse(content, out birthYear))
                {
                    MessageBox.Show("Файл містить некоректні дані.\nЗапишіть у файл лише число (рік народження).",
                        "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            else
            {
                if (!int.TryParse(txtYear.Text.Trim(), out birthYear))
                {
                    MessageBox.Show("Введіть коректний рік народження!",
                        "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            int currentYear = DateTime.Now.Year;
            int age = currentYear - birthYear;

            if (age < 0 || age > 150)
            {
                MessageBox.Show("Введіть реальний рік народження!", "Помилка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string category;
            Color resultColor;

            switch (age)
            {
                case int a when a >= 0 && a <= 12:
                    category = "Дитина (0–12 років)";
                    resultColor = Color.FromArgb(34, 197, 94);
                    break;
                case int a when a >= 13 && a <= 17:
                    category = "Підліток (13–17 років)";
                    resultColor = Color.FromArgb(6, 182, 212);
                    break;
                case int a when a >= 18 && a <= 64:
                    category = "Дорослий (18–64 роки)";
                    resultColor = Color.FromArgb(99, 102, 241);
                    break;
                default:
                    category = "Літня людина (65+ років)";
                    resultColor = Color.FromArgb(249, 115, 22);
                    break;
            }

            lblResult.Text = $"Вік: {age} років  →  {category}";
            lblResult.ForeColor = resultColor;

            string record = $"Рік народження: {birthYear} | Вік: {age} | Категорія: {category} | Дата: {DateTime.Now:dd.MM.yyyy HH:mm}";
            File.AppendAllText(FilePath, record + Environment.NewLine);

            rtbLog.Text = record;
        }
    }
}   