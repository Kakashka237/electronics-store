using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Npgsql.Replication.PgOutput.Messages.RelationMessage;

namespace WindowsFormsApp3
{
    public partial class Form1 : Form
    {
        public string con = "Server=localhost;Port=5432;Database=MarketPlace; User Id=postgres; Password=1325;";
        public string Action = "";

        private Color mainBackground = ColorTranslator.FromHtml("#1E1E1E");
        private Color panelColor = ColorTranslator.FromHtml("#2D2D2D");
        private Color accentColor = ColorTranslator.FromHtml("#0078D4");
        private Color accentColorHover = ColorTranslator.FromHtml("#1E90FF"); 
        private Color textDark = ColorTranslator.FromHtml("#FFFFFF");
        private Color textLight = ColorTranslator.FromHtml("#000000");
        private Color sectionHeader = ColorTranslator.FromHtml("#0087FF");
        
        public Form1()
        {
            InitializeComponent();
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

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        

        private void button1_Click(object sender, EventArgs e)
        {
            string login = textBox1.Text;
            string password = textBox2.Text;    

            NpgsqlConnection connection = new NpgsqlConnection(con);
            connection.Open();
            string query = $"SELECT role, user_id FROM users WHERE login = '{login}' AND password = '{password}';";
            using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
            {
                NpgsqlDataReader reader = command.ExecuteReader();
                string role = "";
                string id = "";
                bool LogIn = false;
                while (reader.Read())
                {
                    if (reader.HasRows)
                    {
                        LogIn = true;
                        role = reader["role"].ToString();
                        MessageBox.Show($"Вы вошли как {role}");

                        if (role == "Авторизованный клиент")
                        {
                            id = reader["user_id"].ToString();
                            Form2 form2 = new Form2(this);
                            form2.Info(role, id);
                            this.Hide();
                            form2.ShowDialog();
                        }
                        else
                        {
                            Form2 form2 = new Form2(this);
                            form2.Info(role);
                            this.Hide();
                            form2.ShowDialog();
                        }
                        
                        textBox1.Clear();
                        textBox2.Clear();
                    }
                    else
                    {
                        MessageBox.Show("Неверный логин или пароль");
                    }
                }
                if (LogIn == false)
                {
                    MessageBox.Show("Неверный логин или пароль");
                }
            }
            connection.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string role = "Гость";
            Form2 form2 = new Form2(this);
            form2.Info(role);
            this.Hide();
            form2.ShowDialog();
        }
    }
}
