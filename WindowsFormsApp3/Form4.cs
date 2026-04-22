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

namespace WindowsFormsApp3
{
    public partial class Form4 : Form
    {
        Form1 mainForm;

        private Color mainBackground = ColorTranslator.FromHtml("#1E1E1E");
        private Color panelColor = ColorTranslator.FromHtml("#2D2D2D");
        private Color accentColor = ColorTranslator.FromHtml("#0078D4");
        private Color accentColorHover = ColorTranslator.FromHtml("#1E90FF");
        private Color textDark = ColorTranslator.FromHtml("#FFFFFF");
        private Color textLight = ColorTranslator.FromHtml("#000000");
        private Color sectionHeader = ColorTranslator.FromHtml("#0087FF");
        public Form4(Form1 mainForm)
        {
            InitializeComponent();
            this.mainForm = mainForm;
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

        private void Form4_Load(object sender, EventArgs e)
        {

        }
        public void LabelsProd()
        {            
            label2.Text = "Артикул: ";
            label3.Text = "Имя: ";
            label4.Text = "Цена: ";
            label5.Text = "Поставщик: ";
            label6.Text = "Производитель: ";
            label7.Text = "Категория: ";
            label8.Text = "Скидка(%): ";
            label9.Text = "Кол-во: ";
            label10.Text = "Описание: ";            
        }
        public void Info()
        {
            if (mainForm.Action == "Добавить товар")
            {
                label1.Text = "Добавить новый товар";
                label1.Location = new Point(120, 55);
                label11.Dispose();
                textBox10.Dispose();
                button2.Dispose();
                LabelsProd();
                button1.Text = "Добавить";
            }
            else if (mainForm.Action == "Редактировать товар")
            {
                label1.Text = "Редактировать товар";
                label11.Text = "ID товара: ";
                button1.Text = "Применить";
                button2.Text = "Найти";
                LabelsProd();
            }
        }

        public void AddProd(string art, string name, string unit, decimal price, string supp, string manufac, string category, double discount, int stock, string desc)
        {    
            NpgsqlConnection connection = new NpgsqlConnection(mainForm.con);
            connection.Open();
            string query = $"INSERT INTO products (article, name, unit, price, supplier, manufacturer, category, discount_percent, stock_quantity, description)" +
                $"VALUES ('{art}', '{name}', '{unit}', {price}, '{supp}', '{manufac}', '{category}', {discount}, {stock}, '{desc}');";

            using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
            {
                command.ExecuteNonQuery();
            }
            connection.Close();
        }

        public void EditProd(int id, string art, string name, decimal price, string supp, string manufac, string category, double discount, int stock, string desc)
        {
            NpgsqlConnection connection = new NpgsqlConnection(mainForm.con);
            connection.Open();
            string query = $"UPDATE products SET article = '{art}', name = '{name}', price = {price}, supplier = '{supp}', manufacturer = '{manufac}', category = '{category}'," +
                $"discount_percent = {discount}, stock_quantity = {stock}, description = '{desc}' WHERE product_id = {id};";
            using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
            {
                command.ExecuteNonQuery();
            }
            connection.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (mainForm.Action == "Добавить товар")
            {
                string art = textBox1.Text;
                string name = textBox2.Text;
                string price = textBox3.Text;
                string supp = textBox4.Text;
                string manufac = textBox5.Text;
                string category = textBox6.Text;
                string discount = textBox7.Text;
                string stock = textBox8.Text;
                string desc = textBox9.Text;
                string unit = "шт";

                if (string.IsNullOrWhiteSpace(art) || string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(price))
                {
                    MessageBox.Show("Не все поля заполнены");
                    return;
                }
                if (string.IsNullOrWhiteSpace(supp) || string.IsNullOrWhiteSpace(manufac) || string.IsNullOrWhiteSpace(category))
                {
                    MessageBox.Show("Не все поля заполнены");
                    return;
                }
                if (string.IsNullOrWhiteSpace(discount) || string.IsNullOrWhiteSpace(stock) || string.IsNullOrWhiteSpace(desc))
                {
                    MessageBox.Show("Не все поля заполнены");
                    return;
                }

                if (!decimal.TryParse(price, out decimal resPrice))
                {
                    MessageBox.Show("Цена введена некорректно");
                    return;
                }
                if (!double.TryParse(discount, out double resDiscount))
                {
                    MessageBox.Show("Скидка введена некорректно");
                    return;
                }
                if (!int.TryParse(stock, out int resStock))
                {
                    MessageBox.Show("Количество введено некорректно");
                    return;
                }
                AddProd(art, name, unit, resPrice, supp, manufac, category, resDiscount, resStock, desc);
                MessageBox.Show("Товар добавлен");
            }
            else if (mainForm.Action == "Редактировать товар")
            {
                string art = textBox1.Text;
                string name = textBox2.Text;
                string price = textBox3.Text;
                string supp = textBox4.Text;
                string manufac = textBox5.Text;
                string category = textBox6.Text;
                string discount = textBox7.Text;
                string stock = textBox8.Text;
                string desc = textBox9.Text;
                string id = textBox10.Text;

                if (string.IsNullOrWhiteSpace(art) || string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(price))
                {
                    MessageBox.Show("Не все поля заполнены");
                    return;
                }
                if (string.IsNullOrWhiteSpace(supp) || string.IsNullOrWhiteSpace(manufac) || string.IsNullOrWhiteSpace(category))
                {
                    MessageBox.Show("Не все поля заполнены");
                    return;
                }
                if (string.IsNullOrWhiteSpace(discount) || string.IsNullOrWhiteSpace(stock) || string.IsNullOrWhiteSpace(desc))
                {
                    MessageBox.Show("Не все поля заполнены");
                    return;
                }

                if (!decimal.TryParse(price, out decimal resPrice))
                {
                    MessageBox.Show("Цена введена некорректно");
                    return;
                }
                if (!double.TryParse(discount, out double resDiscount))
                {
                    MessageBox.Show("Скидка введена некорректно");
                    return;
                }
                if (!int.TryParse(stock, out int resStock))
                {
                    MessageBox.Show("Количество введено некорректно");
                    return;
                }
                if(!int.TryParse(id, out int resId))
                {
                    MessageBox.Show("Некорректный ввод id");
                    return;
                }
                EditProd(resId, art, name, resPrice, supp, manufac, category, resDiscount, resStock, desc);
                MessageBox.Show("Товар изменен");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string id = textBox10.Text;

            if(!int.TryParse(id, out int resId))
            {
                MessageBox.Show("Некорректный ввод");
                return;
            }
            NpgsqlConnection connection = new NpgsqlConnection(mainForm.con);
            connection.Open();
            string query = $"SELECT * FROM products WHERE product_id = {resId}";
            using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
            {
                NpgsqlDataReader reader = command.ExecuteReader();               
                bool ExistProd = false;

                while(reader.Read())
                {
                    if (reader.HasRows)
                    {
                        ExistProd = true;

                        textBox1.Text = reader["article"].ToString();
                        textBox2.Text = reader["name"].ToString();
                        textBox3.Text = reader["price"].ToString();
                        textBox4.Text = reader["supplier"].ToString();
                        textBox5.Text = reader["manufacturer"].ToString();
                        textBox6.Text = reader["category"].ToString();
                        textBox7.Text = reader["discount_percent"].ToString();
                        textBox8.Text = reader["stock_quantity"].ToString();
                        textBox9.Text = reader["description"].ToString();
                    }                                     
                }
                if (ExistProd == false)
                {
                    MessageBox.Show("Товар не найден");
                    return;
                }
            }
        }
    }
}
