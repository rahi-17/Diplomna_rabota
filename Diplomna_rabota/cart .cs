using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using Microsoft.VisualBasic;
using System.Diagnostics;
using System.Collections;
using System.Data.Common;
using Word = Microsoft.Office.Interop.Word;
using System.IO;
using MySql.Data.MySqlClient;
using System.Text.RegularExpressions;


namespace Diplomna_rabota
{
    public partial class cart : Form
    {
        string proba = "SELECT COUNT(*) FROM Cart";
        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;
AttachDbFilename=|DataDirectory|\DiplomnaRabota.mdf;
Integrated Security=True;Connect Timeout=30;";
        private SqlConnection connection;
        private SqlDataAdapter dataAdapter;
        private DataTable table;
        string query = "SELECT SUM([TotalValue]) FROM cart";
        public cart()
        {
            InitializeComponent();
        }

        //izlizane ot profil
        private void pictureBox3_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Сигурни ли сте че искате да напуснтете профила си?", "Изход от профил!", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Form1 login = new Form1();
                login.Show();
                this.Hide();
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Сигурни ли сте че искате да напуснтете профила си?", "Изход от профил!", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Form1 login = new Form1();
                login.Show();
                this.Hide();
            }
        }

        //mainform
        private void label1_Click(object sender, EventArgs e)
        {
            mainform main = new mainform();
            DialogResult result = MessageBox.Show("Сигурни ли сте, че искате" + Environment.NewLine + "да се върнете към началната страница", "Връщане към начална страница", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                main.Show();
                this.Hide();
            }
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            mainform main = new mainform();
            DialogResult result = MessageBox.Show("Сигурни ли сте, че искате" + Environment.NewLine + "да се върнете към началната страница", "Връщане към начална страница", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                main.Show();
                this.Hide();
            }
        }

        //sushtata forma cart
        private void pictureBox2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Вече сте в тази страница! ", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void label8_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Вече сте в тази страница! ", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        //forma muje
        private void мъжкиТенискиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            muje muje = new muje();
            muje.Show();
            this.Hide();
        }

        private void мъжкиБлузиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            muje muje = new muje();
            muje.Show();
            this.Hide();
        }

        private void мъжкиПанталониToolStripMenuItem_Click(object sender, EventArgs e)
        {
            muje muje = new muje();
            muje.Show();
            this.Hide();
        }

        private void мъжкиДънкиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            muje muje = new muje();
            muje.Show();
            this.Hide();
        }

        private void мъжкиКъсиПанталониToolStripMenuItem_Click(object sender, EventArgs e)
        {
            muje muje = new muje();
            muje.Show();
            this.Hide();
        }

        private void мъжкиЯкетаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            muje muje = new muje();
            muje.Show();
            this.Hide();
        }

        //forma jeni
        private void дамскиТенискиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            jeni jeni = new jeni();
            jeni.Show();
            this.Hide();
        }

        private void дамскиБлузиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            jeni jeni = new jeni();
            jeni.Show();
            this.Hide();
        }

        private void дамскиПанталониToolStripMenuItem_Click(object sender, EventArgs e)
        {
            jeni jeni = new jeni();
            jeni.Show();
            this.Hide();
        }

        private void дамскиДънкиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            jeni jeni = new jeni();
            jeni.Show();
            this.Hide();
        }

        private void дамскиКлиновеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            jeni jeni = new jeni();
            jeni.Show();
            this.Hide();
        }

        private void роклиИПолиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            jeni jeni = new jeni();
            jeni.Show();
            this.Hide();
        }

        private void якетаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            jeni jeni = new jeni();
            jeni.Show();
            this.Hide();
        }


        //otvarqne na forma deca
        private void момчетаТенискиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            deca deca = new deca();
            deca.Show();
            this.Hide();
        }

        private void момчетаПанталониToolStripMenuItem_Click(object sender, EventArgs e)
        {
            deca deca = new deca();
            deca.Show();
            this.Hide();
        }

        private void момчетаКомплектиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            deca deca = new deca();
            deca.Show();
            this.Hide();
        }

        private void момичетаТенискиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            deca deca = new deca();
            deca.Show();
            this.Hide();
        }

        private void момичетаПанталониToolStripMenuItem_Click(object sender, EventArgs e)
        {
            deca deca = new deca();
            deca.Show();
            this.Hide();
        }

        private void момичетаКомплектиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            deca deca = new deca();
            deca.Show();
            this.Hide();
        }

        //Pokazvane na artikulite v kolichkata pri zarejdane na stranicata
        private void cart_Load(object sender, EventArgs e)
        {
            try
            {
                connection = new SqlConnection(connectionString);
                dataAdapter = new SqlDataAdapter("SELECT * FROM cart", connection);

                table = new DataTable();
                dataAdapter.Fill(table);

                dataGridView1.DataSource = table;
                dataGridView1.ReadOnly = false;

                string query = "SELECT SUM(TotalValue) FROM cart";
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand command = new SqlCommand(query, conn))
                    {
                        object result = command.ExecuteScalar();
                        label14.Text = result != DBNull.Value && result != null ? $"{Convert.ToDecimal(result)}" : "0";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Грешка при зареждане на количката: " + ex.Message, "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //word dokument
        private void SaveToWord(string fullName, string email, string phone, string address, DataTable cartData)
        {
            try
            {
                string filePath = @"D:\Visual studio\Diplomna_rabota\Diplomna_rabota\bin\Debug\Поръчки.docx";

                if (!File.Exists(filePath))
                {
                    MessageBox.Show("Файлът 'Поръчки.docx' не е намерен.", "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                Word.Application wordApp = new Word.Application();
                Word.Document doc = wordApp.Documents.Open(filePath);

                Word.Paragraph para = doc.Content.Paragraphs.Add();
                para.Range.InsertParagraphAfter();
                para.Range.Text = $"📌 Нова поръчка - {DateTime.Now}\n";
                para.Range.Font.Size = 14;
                para.Range.Font.Bold = 1;
                
                Word.Paragraph customerInfo = doc.Paragraphs.Add();
                customerInfo.Range.Text = $"Име: {fullName}\nФамилия: {email}\nТелефон: {phone}\nАдрес: {address}\n";
                customerInfo.Range.Font.Size = 12;
                customerInfo.Range.InsertParagraphAfter();

                Word.Table table = doc.Tables.Add(doc.Range(doc.Content.End - 1), cartData.Rows.Count + 1, cartData.Columns.Count);
                table.Borders.Enable = 1;

                table.Cell(1, 1).Range.Text = "Сериен №";
                table.Cell(1, 2).Range.Text = "Продукт";
                table.Cell(1, 3).Range.Text = "Размер";
                table.Cell(1, 4).Range.Text = "Цена";
                table.Cell(1, 5).Range.Text = "Количество";
                table.Cell(1, 6).Range.Text = "Обща цена";

                decimal totalOrderValue = 0; // Променлива за общата стойност

                for (int i = 0; i < cartData.Rows.Count; i++)
                {
                    table.Cell(i + 2, 1).Range.Text = cartData.Rows[i]["SerialNumber"].ToString();
                    table.Cell(i + 2, 2).Range.Text = cartData.Rows[i]["Name"].ToString();
                    table.Cell(i + 2, 3).Range.Text = cartData.Rows[i]["Size"].ToString();
                    table.Cell(i + 2, 4).Range.Text = cartData.Rows[i]["Price"].ToString();
                    table.Cell(i + 2, 5).Range.Text = cartData.Rows[i]["Quantity"].ToString();
                    table.Cell(i + 2, 6).Range.Text = cartData.Rows[i]["TotalValue"].ToString();

                    // Добавяме стойността към общата сума
                    totalOrderValue += Convert.ToDecimal(cartData.Rows[i]["TotalValue"]);
                }

                // Добавяне на общата стойност под таблицата
                Word.Paragraph totalAmountPara = doc.Paragraphs.Add();
                totalAmountPara.Range.Text = $"\n💰 Обща стойност на поръчката: {totalOrderValue} лв.";
                totalAmountPara.Range.Font.Size = 14;
                totalAmountPara.Range.Font.Bold = 1;
                totalAmountPara.Range.InsertParagraphAfter();
                para.Range.InsertParagraphAfter();


                doc.Save();
                doc.Close();
                wordApp.Quit();

                MessageBox.Show("Поръчката е приета! ✅"+Environment.NewLine+"Ще бъдете върнати в началната страница.", "Успешно", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Грешка при записването в Word файла: " + ex.Message, "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //zapazvane na poruchkite v tablicata orders
        private void SaveOrderToDatabase(string fullName, string surname, string phone, string address, DataTable cartData)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                foreach (DataRow row in cartData.Rows)
                {
                    string query = @"INSERT INTO Orders (CustomerName, CustomerSurname, CustomerPhone, CustomerAddress, SerialNumber, ProductName, Size, Price, Quantity, TotalValue, OrderDate)
                             VALUES (@CustomerName, @CustomerSurname, @CustomerPhone, @CustomerAddress, @SerialNumber, @ProductName, @Size, @Price, @Quantity, @TotalValue, GETDATE())";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@CustomerName", fullName);
                        command.Parameters.AddWithValue("@CustomerSurname", surname);
                        command.Parameters.AddWithValue("@CustomerPhone", phone);
                        command.Parameters.AddWithValue("@CustomerAddress", address);
                        command.Parameters.AddWithValue("@SerialNumber", row["SerialNumber"]);
                        command.Parameters.AddWithValue("@ProductName", row["Name"]);
                        command.Parameters.AddWithValue("@Size", row["Size"]);
                        command.Parameters.AddWithValue("@Price", Convert.ToDecimal(row["Price"]));
                        command.Parameters.AddWithValue("@Quantity", Convert.ToInt32(row["Quantity"]));
                        command.Parameters.AddWithValue("@TotalValue", Convert.ToDecimal(row["TotalValue"]));

                        command.ExecuteNonQuery();
                    }
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string name = textBox8.Text.Trim();
            string surname = textBox1.Text.Trim();
            string phone = textBox2.Text.Trim();
            string address = textBox3.Text.Trim();

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(surname) || string.IsNullOrEmpty(phone) || string.IsNullOrEmpty(address))
            {
                MessageBox.Show("Моля, попълнете всички полета.", "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!Regex.IsMatch(phone, @"^08[7-9]\d{7}$"))
            {
                MessageBox.Show("Невалиден телефонен номер.", "Невалиден вход", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DataTable cartData = new DataTable();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query = "SELECT SerialNumber, Name, Size, Price, Quantity, TotalValue FROM cart";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                        {
                            adapter.Fill(cartData);
                        }
                    }

                    if (cartData.Rows.Count == 0)
                    {
                        MessageBox.Show("Количката е празна.", "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Запазване на поръчката в базата данни
                    SaveOrderToDatabase(name, surname, phone, address, cartData);

                    // Запазване в Word файла
                    SaveToWord(name, surname, phone, address, cartData);

                    // Изчистване на количката след записване на поръчката
                    string deleteQuery = "DELETE FROM cart";
                    using (SqlCommand deleteCommand = new SqlCommand(deleteQuery, connection))
                    {
                        deleteCommand.ExecuteNonQuery();
                    }

                    mainform mainform = new mainform();
                    mainform.Show();
                    this.Hide();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Грешка при обработката: " + ex.Message, "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}

