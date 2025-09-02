using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Windows.Forms.DataVisualization.Charting;
using System.Data.Common;

namespace Diplomna_rabota
{
    public partial class adminform : Form
    {
        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;
AttachDbFilename=|DataDirectory|\DiplomnaRabota.mdf;
Integrated Security=True;Connect Timeout=30;";
        private SqlConnection connection;
        private SqlDataAdapter dataAdapter;
        private DataTable table;
        public adminform()
        {
            InitializeComponent();
        }

        //vrushtane kum prilojenieto
        private void label1_Click(object sender, EventArgs e)
        {
            mainform form = new mainform();
            form.Show();
            this.Close();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            mainform form = new mainform();
            form.Show();
            this.Close();
        }

        //izchislqvane obsht oborot
        private decimal GetTotalRevenue(string period)
        {
            decimal totalRevenue = 0;
            string query = "";

            if (period == "Днес")
                query = "SELECT SUM(TotalValue) FROM Orders WHERE OrderDate = CAST(GETDATE() AS DATE)";
            else if (period == "Тази седмица")
                query = "SELECT SUM(TotalValue) FROM Orders WHERE OrderDate >= DATEADD(day, -7, GETDATE())";
            else if (period == "Този месец")
                query = "SELECT SUM(TotalValue) FROM Orders WHERE MONTH(OrderDate) = MONTH(GETDATE())";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    object result = command.ExecuteScalar();
                    if (result != DBNull.Value && result != null)
                        totalRevenue = Convert.ToDecimal(result);
                }
            }
            return totalRevenue;
        }

        //nai-prodavani produkti
        private DataTable GetTopSellingProducts()
        {
            DataTable table = new DataTable();
            string query = @"
        SELECT TOP 5 ProductName, SUM(Quantity) AS TotalSold 
        FROM Orders 
        GROUP BY ProductName 
        ORDER BY TotalSold DESC";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(table);
                    }
                }
            }
            return table;
        }

        //obsht broi poruchki
        private int GetTotalOrders()
        {
            int totalOrders = 0;
            string query = "SELECT COUNT(DISTINCT OrderID) FROM Orders";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    object result = command.ExecuteScalar();
                    if (result != DBNull.Value && result != null)
                        totalOrders = Convert.ToInt32(result);
                }
            }
            return totalOrders;
        }

        //top klienti
        private DataTable GetTopCustomers()
        {
            DataTable table = new DataTable();
            string query = @"
        SELECT TOP 5 CustomerName, CustomerSurname, COUNT(OrderID) AS TotalOrders 
        FROM Orders 
        GROUP BY CustomerName, CustomerSurname
        ORDER BY TotalOrders DESC";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(table);
                    }
                }
            }
            return table;
        }

        //poslednite 5 poruchki
        private DataTable GetLastFiveOrders()
        {
            DataTable table = new DataTable();
            string query = @"
        SELECT TOP 5 OrderID, CustomerName, CustomerSurname, CustomerPhone, CustomerAddress, TotalValue, OrderDate
        FROM Orders
        ORDER BY OrderDate DESC";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(table);
                    }
                }
            }
            return table;
        }

        //refreshvane na bazata danni
        public void RefreshDataGridView()
        {
            
            string query = "SELECT * FROM admin";
            SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
            connection.Open();
            DataTable dataTable = new DataTable();
            adapter.Fill(dataTable);
            connection.Close();
            dataGridView2.DataSource = dataTable; 
        }

        //vizualizirane na formata
        private void adminform_Load(object sender, EventArgs e)
        {
            //zarejdane na statistikite
            labelRevenueToday.Text = $"Приходи днес: {GetTotalRevenue("Днес")} лв.";
            labelRevenueWeek.Text = $"Приходи тази седмица: {GetTotalRevenue("Тази седмица")} лв.";
            labelRevenueMonth.Text = $"Приходи този месец: {GetTotalRevenue("Този месец")} лв.";
            labelTotalOrders.Text = $"{GetTotalOrders()}";

            dataGridTopProducts.DataSource = GetTopSellingProducts();
            dataGridTopCustomers.DataSource = GetTopCustomers();
            dataGridView1.DataSource = GetLastFiveOrders();


            //zarejdane na profili
            connection = new SqlConnection(connectionString);
            dataAdapter = new SqlDataAdapter("SELECT * FROM admin", connection);
            table = new DataTable();
            dataAdapter.Fill(table);
            dataGridView2.DataSource = table;
            dataGridView2.ReadOnly = true;

            // zarejdane na produktite
            connection = new SqlConnection(connectionString);
            dataAdapter = new SqlDataAdapter("SELECT * FROM produkti", connection);
            table = new DataTable();
            dataAdapter.Fill(table);
            dataGridView3.DataSource = table;
            dataGridView3.ReadOnly = true;

        }

        //dobavqne na akaunt
        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "" || textBox2.Text == "" || textBox3.Text == "" || textBox4.Text == "")
            {
                MessageBox.Show("Моля попълнете всички полета!", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (!textBox1.Text.EndsWith(".bg") && !textBox1.Text.EndsWith(".com"))
            {
                MessageBox.Show("Невалиден имейл адрес!", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (!textBox1.Text.Contains("@"))
            {
                MessageBox.Show("Невалиден имейл адрес!", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                
                string query = "INSERT INTO admin (email, username, pssword, date_created, role1) VALUES (@Email, @Username, @Password, @DateCreated, @Role)";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Email", textBox1.Text);
                command.Parameters.AddWithValue("@Username", textBox2.Text);
                command.Parameters.AddWithValue("@Password", textBox3.Text);
                command.Parameters.AddWithValue("@DateCreated", DateTime.Now); 
                command.Parameters.AddWithValue("@Role", textBox4.Text);
                connection.Open();
                command.ExecuteNonQuery();
                connection.Close();
                RefreshDataGridView();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
        }

        //obnovqvane na akaunt
        private void button2_Click(object sender, EventArgs e)
        {
            if (textBox5.Text == "" || textBox6.Text == "" || textBox7.Text == "")
            {
                MessageBox.Show("Моля попълнете всички полета!", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (textBox6.Text == "email")
            {
                if (!textBox7.Text.EndsWith(".bg") && !textBox7.Text.EndsWith(".com"))
                {
                    MessageBox.Show("Невалиден имейл адрес!", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else if (!textBox7.Text.Contains("@"))
                {
                    MessageBox.Show("Невалиден имейл адрес!", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {

                string columnName = textBox6.Text;
                string newValue = textBox7.Text;

                string query = $"UPDATE admin SET {columnName} = @NewValue WHERE id = @Id";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@NewValue", newValue);
                command.Parameters.AddWithValue("@Id", textBox5.Text);
                connection.Open();
                command.ExecuteNonQuery();
                connection.Close();
                RefreshDataGridView();
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            textBox5.Text = "";
            textBox6.Text = "";
            textBox7.Text = "";
        }

        //iztrivane na akaunt
        private void button3_Click(object sender, EventArgs e)
        {
            if (textBox8.Text == "")
            {
                MessageBox.Show("Моля попълнете полето!", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                string query = "DELETE FROM admin WHERE id = @Id";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Id", textBox8.Text);
                connection.Open();
                command.ExecuteNonQuery();
                connection.Close();
                RefreshDataGridView();
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            textBox8.Text = "";
        }

        //dobavqne na kolichestvo
        private void button8_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox9.Text, out int productId))
            {
                MessageBox.Show("Моля, въведете валидно ID.");
                return;
            }

            if (!int.TryParse(textBox10.Text, out int quantityToAdd))
            {
                MessageBox.Show("Моля, въведете валидно количество.");
                return;
            }

            if (string.IsNullOrWhiteSpace(comboBox1.Text) || comboBox1.Text == "-")
            {
                MessageBox.Show("Моля, изберете размер (S, M, L, XL).", "Липсващ размер", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string selectedSize = comboBox1.Text.Trim().ToUpper(); 
            string[] validSizes = { "S", "M", "L", "XL" };

            if (!validSizes.Contains(selectedSize))
            {
                MessageBox.Show("Моля, изберете валиден размер (S, M, L, XL).");
                return;
            }

            bool productFound = false;

            foreach (DataGridViewRow row in dataGridView3.Rows)
            {
                if (row.Cells["ID"].Value != null && row.Cells["ID"].Value.ToString() == textBox9.Text)
                {
                    productFound = true;
                    string sizeColumn = $"{selectedSize}";

                    if (row.Cells[sizeColumn] != null)
                    {
                        int currentQuantity = int.Parse(row.Cells[sizeColumn].Value.ToString());
                        row.Cells[sizeColumn].Value = currentQuantity + quantityToAdd;
                        MessageBox.Show($"✅ Успешно добавени {quantityToAdd} бр. към размер {selectedSize} за продукт с ID {productId}");
                    }
                    else
                    {
                        MessageBox.Show($"❌ Колоната за размер {selectedSize} не съществува.");
                    }

                    return;
                }
            }
            if (!productFound)
            {
                MessageBox.Show($"Продукт с ID {productId} не е намерен.");
            }

        }

        private void button7_Click(object sender, EventArgs e)
        {
            textBox9.Text = "";
            textBox10.Text = "";
        }
    }
}
