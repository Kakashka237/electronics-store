using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace WindowsFormsApp3
{
    public partial class Form3 : Form
    {
        Form1 mainform;

        private Color mainBackground = ColorTranslator.FromHtml("#1E1E1E");
        private Color panelColor = ColorTranslator.FromHtml("#2D2D2D");
        private Color accentColor = ColorTranslator.FromHtml("#0078D4");
        private Color accentColorHover = ColorTranslator.FromHtml("#1E90FF");
        private Color textDark = ColorTranslator.FromHtml("#FFFFFF");
        private Color textLight = ColorTranslator.FromHtml("#000000");
        private Color sectionHeader = ColorTranslator.FromHtml("#0087FF");
        public Form3(Form1 form)
        {
            InitializeComponent();
            mainform = form;
            ApplyStyles();
        }

        private void ApplyStyles()
        {
            this.BackColor = mainBackground;
            this.ForeColor = textDark;

            ApplyThemeToControl(this);
        }

        private void ApplyThemeToControl(Control control)
        {
            foreach (Control ctrl in control.Controls)
            {
                if (ctrl is Panel || ctrl is MenuStrip || ctrl is ToolStrip)
                {
                    ctrl.BackColor = panelColor;
                    ctrl.ForeColor = textDark;
                }

                if (ctrl is Button btn)
                {
                    btn.BackColor = accentColor;
                    btn.ForeColor = textDark;
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 0;

                    btn.MouseEnter += (s, e) => btn.BackColor = accentColorHover;
                    btn.MouseLeave += (s, e) => btn.BackColor = accentColor;
                }

                if (ctrl is Label lbl)
                {
                    if (lbl.Font.Size == 14)
                    {
                        lbl.ForeColor = sectionHeader;
                        lbl.Font = new Font("Consolas", 14, FontStyle.Bold);
                    }
                    else
                    {
                        lbl.Font = new Font("Consolas", 10);
                        lbl.ForeColor = textDark;
                    }
                }

                if (ctrl.HasChildren)
                {
                    ApplyThemeToControl(ctrl);
                }
            }
        }

        private void Form3_Load(object sender, EventArgs e)
        {

        }

        public void AddUser(string role, string name, string login, string password)
        {
            NpgsqlConnection connection = new NpgsqlConnection(mainform.con);
            connection.Open();
            string query = $"INSERT INTO users (role, full_name, login, password, status) VALUES ('{role}', '{name}', '{login}', '{password}', 'Активен');";

            using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
            {
                command.ExecuteNonQuery();              
            }
            connection.Close();
        }

        public void EditUser(int id, string role, string name, string login, string password, string status)
        {
            NpgsqlConnection connection = new NpgsqlConnection(mainform.con);
            connection.Open();
            string query = $"UPDATE users SET role = '{role}', full_name = '{name}', login = '{login}', password = '{password}', status = '{status}' WHERE user_id = {id}";

            using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
            {
                command.ExecuteNonQuery();
            }
            connection.Close();
        }

        public void LabelsUser()
        {
            label2.Text = "Роль: ";
            label3.Text = "Полное имя: ";
            label4.Text = "Логин: ";
            label5.Text = "Пароль: ";
        }

        public void Info()
        {
            if (mainform.Action == "Добавить юзера")
            {
                LabelsUser();
                button2.Dispose();
                label6.Dispose();
                textBox5.Dispose();
                label7.Dispose();
                textBox6.Dispose();
            }
            else if (mainform.Action == "Удалить юзера")
            {
                label3.Dispose();
                label4.Dispose();
                label5.Dispose();
                textBox2.Dispose();
                textBox3.Dispose();
                textBox4.Dispose();
                label6.Dispose();
                textBox5.Dispose();
                button2.Dispose();
                label7.Dispose();
                textBox6.Dispose();
                label1.Text = "Удаление пользователя";
                textBox1.Location = new Point(170, 171);
                label2.Text = "ID пользователя: ";
                label2.Location = new Point(30, 172);
                button1.Location = new Point(114, 227);
                button1.Text = "Удалить";
            }
            else if (mainform.Action == "Редактировать юзера")
            {
                LabelsUser();
                label1.Text = "Редактировать пользователя";
                label1.Location = new Point(90, 90);
                label6.Text = "ID пользователя: ";
                button2.Text = "Найти";
                button1.Text = "Применить";
                label7.Text = "Статус: ";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {        
            if(mainform.Action == "Добавить юзера")
            {
                string role = textBox1.Text;
                string name = textBox2.Text;
                string login = textBox3.Text;
                string password = textBox4.Text;

                if (string.IsNullOrWhiteSpace(role) || string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
                {
                    MessageBox.Show("Не все поля заполнены");
                    return;
                }

                if (role == "Администратор" || role == "Менеджер" || role == "Авторизованный клиент")
                {
                    AddUser(role, name, login, password);
                    MessageBox.Show("Пользователь добавлен");
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Некорректная роль");
                }
            }
            else if (mainform.Action == "Редактировать юзера")
            {
                string role = textBox1.Text;
                string name = textBox2.Text;
                string login = textBox3.Text;
                string password = textBox4.Text;
                string status = textBox6.Text;
                string id = textBox5.Text;

                if (string.IsNullOrWhiteSpace(role) || string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(status))
                {
                    MessageBox.Show("Не все поля заполнены");
                    return;
                }

                if (!int.TryParse(id, out int resultId))
                {
                    MessageBox.Show("Неправильный ввод");
                    return;
                }

                if (status != "Активен" && status != "Неактивен")
                {
                    MessageBox.Show("Некорректный статус");
                    return;
                }
                else if (role != "Администратор" && role != "Менеджер" && role != "Авторизованный клиент")
                {
                    MessageBox.Show("Некорректная роль");
                    return;
                }
                else
                {
                    EditUser(resultId, role, name, login, password, status);
                    MessageBox.Show("Пользователь изменен");
                    this.Close();
                }                
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string id = textBox5.Text;

            if (!int.TryParse(id, out int resId))
            {
                MessageBox.Show("Некорректный ввод");
                return;
            }
            NpgsqlConnection connection = new NpgsqlConnection(mainform.con);
            connection.Open();
            string query = $"SELECT * FROM users WHERE user_id = {resId}";
            using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
            {
                NpgsqlDataReader reader = command.ExecuteReader();
                bool ExistUser = false;
                while (reader.Read())
                {
                    if (reader.HasRows)
                    {
                        ExistUser = true;
                        textBox1.Text = reader["role"].ToString();
                        textBox2.Text = reader["full_name"].ToString();
                        textBox3.Text = reader["login"].ToString();
                        textBox4.Text = reader["password"].ToString();
                        textBox6.Text = reader["status"].ToString();
                    }
                }
                if (ExistUser == false)
                {
                    MessageBox.Show("Пользователь не найден");
                    return;
                }
            }
        }
    }
}
