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
    public partial class Form2 : Form
    {
        public Form1 mainForm;
        public string ClientId;

        private Color mainBackground = ColorTranslator.FromHtml("#1E1E1E");
        private Color panelColor = ColorTranslator.FromHtml("#2D2D2D");
        private Color accentColor = ColorTranslator.FromHtml("#0078D4");
        private Color accentColorHover = ColorTranslator.FromHtml("#1E90FF");
        private Color textDark = ColorTranslator.FromHtml("#FFFFFF");
        private Color textLight = ColorTranslator.FromHtml("#000000");
        private Color sectionHeader = ColorTranslator.FromHtml("#0087FF");
        public Form2(Form1 form)
        {
            mainForm = form;
            InitializeComponent();
            ApplyStyles();
            dataGridView1.CellFormatting += dataGridView1_CellFormatting;          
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

        private void ApplyDataGridViewStyles()
        {
            dataGridView1.BackgroundColor = panelColor;  
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.EnableHeadersVisualStyles = false;

            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = accentColor;
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = textDark;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Consolas", 10, FontStyle.Bold);
            dataGridView1.ColumnHeadersHeight = 40;

            dataGridView1.DefaultCellStyle.BackColor = Color.FromArgb(45, 45, 48); 
            dataGridView1.DefaultCellStyle.ForeColor = textDark;
            dataGridView1.DefaultCellStyle.Font = new Font("Consolas", 9);
            dataGridView1.DefaultCellStyle.SelectionBackColor = accentColor;
            dataGridView1.DefaultCellStyle.SelectionForeColor = textDark;
            

            dataGridView1.GridColor = Color.FromArgb(60, 60, 65);
            dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            dataGridView1.RowHeadersVisible = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.Single;

            dataGridView1.GridColor = Color.FromArgb(80, 80, 85);

            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.Width = this.ClientSize.Width - 40; 
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }
        public void Select(string nameTable, string field = "", string value = "", string sort = "")
        {
            NpgsqlConnection connection = new NpgsqlConnection(mainForm.con);
            connection.Open();
            string query = "";

            if (field != "")
            {
                query = $"SELECT * FROM {nameTable} WHERE {field} = '{value}';";
            }
            else if(sort != "")
            {
                query = $"SELECT * FROM {nameTable} ORDER BY {sort};";
            }
            else
                query = $"SELECT * FROM {nameTable};";

            using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
            {
                NpgsqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    DataTable table = new DataTable();
                    table.Load(reader);
                    dataGridView1.DataSource = table;
                }
            }
            connection.Close();
            ApplyDataGridViewStyles();
        }

        public void WatchProducts()
        {
            label1.Text = "Каталог товаров";           
            dataGridView1.Size = new Size(1160, 387);

            NpgsqlConnection connection = new NpgsqlConnection(mainForm.con);
            connection.Open();
            string query = "SELECT product_id, article, name, unit, supplier, manufacturer, category, discount_percent, stock_quantity, description, price," +
                " ROUND(price - (price * discount_percent / 100.0), 2) AS new_price FROM products ORDER BY product_id;";
            using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
            {
                NpgsqlDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                {
                    DataTable table = new DataTable();
                    table.Load(reader);
                    dataGridView1.DataSource = table;
                }
            }
           
            ApplyDataGridViewStyles();
        }

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
            bool hasStockColumn = dataGridView1.Columns.Contains("stock_quantity");
            bool hasStatusColumn = dataGridView1.Columns.Contains("status");


            if (hasStockColumn)
            {
                int stockQty = -1;
                if (row.Cells["stock_quantity"].Value != null)
                    int.TryParse(row.Cells["stock_quantity"].Value.ToString(), out stockQty);

                double discount = 0;
                if (row.Cells["discount_percent"].Value != null)
                    double.TryParse(row.Cells["discount_percent"].Value.ToString(), out discount);

                if (stockQty == 0)
                {
                    row.DefaultCellStyle.BackColor = ColorTranslator.FromHtml("#4A0404");
                    row.DefaultCellStyle.ForeColor = Color.White;
                }
                else if (discount >= 30.00)
                {
                    row.DefaultCellStyle.BackColor = ColorTranslator.FromHtml("#FF8C00");
                    row.DefaultCellStyle.ForeColor = Color.White;
                }
                else if (discount >= 20.00)
                {
                    row.DefaultCellStyle.BackColor = ColorTranslator.FromHtml("#006400");
                    row.DefaultCellStyle.ForeColor = Color.White;
                }
                else if (discount >= 10.00)
                {
                    row.DefaultCellStyle.BackColor = ColorTranslator.FromHtml("#2E4D2E");
                    row.DefaultCellStyle.ForeColor = Color.White;
                }

                if (discount > 0)
                {
                    if (dataGridView1.Columns[e.ColumnIndex].Name == "price")
                    {
                        e.CellStyle.ForeColor = Color.Red;
                        e.CellStyle.Font = new Font(dataGridView1.Font, FontStyle.Strikeout);
                    }

                    if (dataGridView1.Columns[e.ColumnIndex].Name == "new_price")
                    {
                        e.CellStyle.ForeColor = ColorTranslator.FromHtml("#32CD32");
                        e.CellStyle.Font = new Font(dataGridView1.Font, FontStyle.Bold);
                    }
                }
            }
            else if(hasStatusColumn)
            {
                string status = "";
                var cellValue = row.Cells["status"].Value;
                if (cellValue != null && cellValue != DBNull.Value)
                {
                    status = cellValue.ToString();
                }
                else
                {
                    status = "";
                }

                if (status == "Неактивен")
                {
                    row.DefaultCellStyle.BackColor = ColorTranslator.FromHtml("#4A0404");
                    row.DefaultCellStyle.ForeColor = Color.White;
                }
            }
            else
            {
                return;
            }
        }
        public void Info(string role, string id = "")
        {
            if(role == "Гость")
            {
                textBox1.Dispose();
                textBox2.Dispose();
                label2.Dispose();
                label3.Dispose();
                label4.Dispose();
                button4.Dispose();
                button3.Dispose();
                button2.Dispose();
                button5.Dispose();
                button7.Dispose();
                button6.Dispose();
                button9.Dispose();
                button10.Dispose();
                button11.Dispose();
                button8.Dispose();
                WatchProducts();
            }
            else if(role == "Авторизованный клиент")
            {
                textBox1.Dispose();
                textBox2.Dispose();
                label2.Dispose();
                label3.Dispose();
                label4.Dispose();
                button4.Dispose();
                button3.Dispose();
                button7.Dispose();
                button6.Dispose();
                button9.Dispose();
                button10.Dispose();
                button11.Dispose();
                button8.Dispose();
                WatchProducts();
                button2.Text = "История заказов";
                ClientId = id;
            }
            else if(role == "Менеджер")
            {
                button2.Dispose();
                button7.Dispose();
                button6.Dispose();
                button11.Dispose();
                button8.Dispose();
                WatchProducts();
                button9.Location = new Point(191, 434);
                button9.Text = "Добавить товар";
                button10.Location = new Point(368, 434);
                button10.Text = "Редактировать товар";
                button3.Text = "Посмотреть заказы";
                button3.Location = new Point(12, 434);
            }
            else if(role == "Администратор")
            {
                textBox1.Dispose();
                textBox2.Dispose();
                label2.Dispose();
                label3.Dispose();
                label4.Dispose();
                button4.Dispose();
                button3.Dispose();
                button2.Dispose();
                button9.Dispose();
                button10.Dispose();
                WatchProducts();
                button8.Location = new Point(191, 490);
                button8.Text = "Отчет по завершенным заказам";
                button6.Text = "Добавить пользователя";
                button6.Location = new Point(191, 434);
                button7.Text = "Пользователи";
                button7.Location = new Point(12, 434);
                button11.Location = new Point(191, 556);
                button11.Text = "Редактировать пользователя";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            mainForm.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            label1.Text = "История заказов";
            Select("orders", "client_id", ClientId);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            label1.Text = "Заказы";
            Select("orders", "", "", "order_id");
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string id = textBox2.Text;
            string status = textBox1.Text;
            
            if(status == "Новый" || status == "Обработка" || status == "Завершен" || status == "В пути")
            {
                NpgsqlConnection connection = new NpgsqlConnection(mainForm.con);
                connection.Open();
                string query = $"SELECT order_id FROM orders WHERE order_id = '{id}';";
                using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
                {
                    NpgsqlDataReader reader = command.ExecuteReader();

                    if (!reader.HasRows)
                    {
                        MessageBox.Show("Такого заказа не существует");
                        textBox1.Clear();
                        textBox2.Clear();
                        return;
                    }
                    reader.Close();
                }
                query = $"UPDATE orders SET status = '{status}' WHERE order_id = '{id}';";
                using (NpgsqlCommand command1 = new NpgsqlCommand(query, connection))
                {
                    command1.ExecuteNonQuery();
                    Select("orders");
                    MessageBox.Show("Статус успешно изменен");
                    textBox1.Clear();
                    textBox2.Clear();
                }
                connection.Close();
            }
            else
            {
                MessageBox.Show("Некорректный статус");
                return;
            }
        }

        public void GetDiscount()
        {
            
        }

        private void button5_Click(object sender, EventArgs e)
        {
            WatchProducts();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            mainForm.Action = "Добавить юзера";
            Form3 form = new Form3(mainForm);
            form.Info();
            form.ShowDialog();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            label1.Text = "Пользователи";
            Select("users", "", "", "user_id");
        }


        private void button9_Click(object sender, EventArgs e)
        {
            mainForm.Action = "Добавить товар";
            Form4 form = new Form4(mainForm);
            form.Info();
            form.ShowDialog();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            mainForm.Action = "Редактировать товар";
            Form4 form = new Form4(mainForm);
            form.Info();
            form.ShowDialog();
        }

        private void button11_Click(object sender, EventArgs e)
        {
            mainForm.Action = "Редактировать юзера";
            Form3 form = new Form3(mainForm);
            form.Info();
            form.ShowDialog();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            label1.Text = "Отчет по завершенным заказам";           
            NpgsqlConnection connection = new NpgsqlConnection(mainForm.con);
            connection.Open();
            string query = "SELECT o.order_number AS \"Номер заказа\", " +
                       "o.order_date AS \"Дата заказа\", " +
                       "p.name AS \"Товар\", " +
                       "oi.quantity AS \"Количество\", " +
                       "p.price AS \"Цена за ед.\", " +
                       "(oi.quantity * p.price) AS \"Итого сумма\" " +
                       "FROM public.order_items oi " +
                       "JOIN public.orders o ON oi.order_id = o.order_id " +
                       "JOIN public.products p ON oi.product_id = p.product_id " +
                       "WHERE o.status = 'Завершен' " + 
                       "ORDER BY o.order_date DESC;";

            using (NpgsqlCommand command = new NpgsqlCommand(query, connection))
            {
                NpgsqlDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                {
                    DataTable dataTable = new DataTable();
                    dataTable.Load(reader);
                    dataGridView1.DataSource = dataTable;
                }
            }
        }
    }
}
