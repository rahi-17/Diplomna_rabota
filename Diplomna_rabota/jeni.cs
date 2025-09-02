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

namespace Diplomna_rabota
{
    public partial class jeni : Form
    {
        string proba = "SELECT COUNT(*) FROM Cart";
        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;
AttachDbFilename=|DataDirectory|\DiplomnaRabota.mdf;
Integrated Security=True;Connect Timeout=30;";
        public jeni()
        {
            InitializeComponent();
        }

        private void label65_Click(object sender, EventArgs e)
        {

        }


        private void AddProductToCart(int productId, ComboBox comboBox)
        {
            if (comboBox.SelectedItem == null || comboBox.Text == "Изберете размер")
            {
                MessageBox.Show("Моля, изберете размер на дрехата.", "Избор на размер", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string selectedSize = comboBox.SelectedItem.ToString();
            string sizeColumn = "";

            switch (selectedSize)
            {
                case "S":
                    sizeColumn = "S";
                    break;
                case "M":
                    sizeColumn = "M";
                    break;
                case "L":
                    sizeColumn = "L";
                    break;
                case "XL":
                    sizeColumn = "XL";
                    break;
                default:
                    MessageBox.Show("Невалиден размер.", "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string selectQuery = $"SELECT Id, produkti, price, {sizeColumn} FROM produkti WHERE Id = @Id";
                    using (SqlCommand command = new SqlCommand(selectQuery, connection))
                    {
                        command.Parameters.AddWithValue("@Id", productId);
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                MessageBox.Show("Продуктът не е намерен.", "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }

                            int id = reader.GetInt32(0);
                            string productName = reader.GetString(1);
                            decimal price = reader.GetDecimal(2);
                            int availableQuantity = reader.GetInt32(3);
                            reader.Close();

                            // Проверка дали продуктът вече е добавен в кошницата
                            string checkCartQuery = "SELECT COUNT(*) FROM cart WHERE [SerialNumber] = @SerialNumber AND Size = @Size";
                            using (SqlCommand checkCartCommand = new SqlCommand(checkCartQuery, connection))
                            {
                                checkCartCommand.Parameters.AddWithValue("@SerialNumber", id);
                                checkCartCommand.Parameters.AddWithValue("@Size", selectedSize);
                                int cartItemCount = (int)checkCartCommand.ExecuteScalar();

                                if (cartItemCount > 0)
                                {
                                    MessageBox.Show("Продуктът вече е добавен в кошницата.", "Вече добавен продукт", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    return; // Излизаме от метода, тъй като продуктът вече е добавен
                                }
                            }

                            // Отваряне на новата форма за избор на количество
                            QuantityForm quantityForm = new QuantityForm(availableQuantity);
                            if (quantityForm.ShowDialog() != DialogResult.OK)
                            {
                                return;
                            }

                            int quantity = quantityForm.SelectedQuantity;

                            if (quantity > availableQuantity)
                            {
                                MessageBox.Show($"Няма достатъчно количество от продукта {productName} в наличност за размер {selectedSize}.", "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }

                            string insertQuery = "INSERT INTO cart ([SerialNumber], Name, Size, Price, Quantity, TotalValue) VALUES (@SerialNumber, @Name, @Size, @Price, @Quantity, @TotalValue)";
                            using (SqlCommand insertCommand = new SqlCommand(insertQuery, connection))
                            {
                                insertCommand.Parameters.AddWithValue("@SerialNumber", id);
                                insertCommand.Parameters.AddWithValue("@Name", productName);
                                insertCommand.Parameters.AddWithValue("@Size", selectedSize);
                                insertCommand.Parameters.AddWithValue("@Price", price);
                                insertCommand.Parameters.AddWithValue("@Quantity", quantity);
                                insertCommand.Parameters.AddWithValue("@TotalValue", price * quantity);
                                insertCommand.ExecuteNonQuery();
                            }

                            // Актуализиране на наличното количество в таблицата produkti
                            string updateQuery = $"UPDATE produkti SET {sizeColumn} = {sizeColumn} - @Quantity WHERE Id = @Id";
                            using (SqlCommand updateCommand = new SqlCommand(updateQuery, connection))
                            {
                                updateCommand.Parameters.AddWithValue("@Quantity", quantity);
                                updateCommand.Parameters.AddWithValue("@Id", id);
                                updateCommand.ExecuteNonQuery();
                            }

                            MessageBox.Show("Продуктът е успешно добавен в кошницата.", "Добавен продукт", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Грешка: " + ex.Message, "Грешка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        //produkti
        private void button11_Click(object sender, EventArgs e)
        {
            AddProductToCart(37, comboBox5);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AddProductToCart(38, comboBox6);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            AddProductToCart(39, comboBox7);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            AddProductToCart(40, comboBox40);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            AddProductToCart(41, comboBox8);
        }


        private void button7_Click(object sender, EventArgs e)
        {
            AddProductToCart(42, comboBox9);
        }

        private void button12_Click(object sender, EventArgs e)
        {
            AddProductToCart(43, comboBox29);
        }

        private void button10_Click(object sender, EventArgs e)
        {
            AddProductToCart(44, comboBox30);
        }

        private void button9_Click(object sender, EventArgs e)
        {
            AddProductToCart(45, comboBox31);
        }

        private void button8_Click(object sender, EventArgs e)
        {
            AddProductToCart(46, comboBox32);
        }

        private void button15_Click(object sender, EventArgs e)
        {
            AddProductToCart(47, comboBox12);
        }

        private void button14_Click(object sender, EventArgs e)
        {
            AddProductToCart(48, comboBox13);
        }

        private void button19_Click(object sender, EventArgs e)
        {
            AddProductToCart(49, comboBox15);
        }

        private void button18_Click(object sender, EventArgs e)
        {
            AddProductToCart(50, comboBox16);
        }

        private void button17_Click(object sender, EventArgs e)
        {
            AddProductToCart(51, comboBox17);
        }

        private void button16_Click(object sender, EventArgs e)
        {
            AddProductToCart(52, comboBox18);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            AddProductToCart(53, comboBox11);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            AddProductToCart(54, comboBox10);
        }

        private void button23_Click(object sender, EventArgs e)
        {
            AddProductToCart(55, comboBox19);
        }

        private void button22_Click(object sender, EventArgs e)
        {
            AddProductToCart(56, comboBox20);
        }

        private void button21_Click(object sender, EventArgs e)
        {
            AddProductToCart(57, comboBox21);
        }

        private void button20_Click(object sender, EventArgs e)
        {
            AddProductToCart(58, comboBox22);
        }

        private void button27_Click(object sender, EventArgs e)
        {
            AddProductToCart(59, comboBox26);
        }

        private void button26_Click(object sender, EventArgs e)
        {
            AddProductToCart(60, comboBox25);
        }

        private void button25_Click(object sender, EventArgs e)
        {
            AddProductToCart(61, comboBox24);
        }

        private void button24_Click(object sender, EventArgs e)
        {
            AddProductToCart(62, comboBox23);
        }

        private void button29_Click(object sender, EventArgs e)
        {
            AddProductToCart(63, comboBox28);
        }

        private void button28_Click(object sender, EventArgs e)
        {
            AddProductToCart(64, comboBox27);
        }

        private void button33_Click(object sender, EventArgs e)
        {
            AddProductToCart(65, comboBox4);
        }

        private void button32_Click(object sender, EventArgs e)
        {
            AddProductToCart(66, comboBox3);
        }

        private void button31_Click(object sender, EventArgs e)
        {
            AddProductToCart(67, comboBox2);
        }

        private void button30_Click(object sender, EventArgs e)
        {
            AddProductToCart(68, comboBox1);
        }

        private void button36_Click(object sender, EventArgs e)
        {
            AddProductToCart(69, comboBox35);
        }

        private void button35_Click(object sender, EventArgs e)
        {
            AddProductToCart(70, comboBox34);
        }

        private void button34_Click(object sender, EventArgs e)
        {
            AddProductToCart(71, comboBox33);
        }

        private void button13_Click(object sender, EventArgs e)
        {
            AddProductToCart(72, comboBox14);
        }

        private void button40_Click(object sender, EventArgs e)
        {
            AddProductToCart(73, comboBox39);
        }

        private void button39_Click(object sender, EventArgs e)
        {
            AddProductToCart(74, comboBox38);
        }

        private void button38_Click(object sender, EventArgs e)
        {
            AddProductToCart(75, comboBox37);
        }

        private void button37_Click(object sender, EventArgs e)
        {
            AddProductToCart(76, comboBox36);
        }



        //otvarqne na forma muje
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


        //proba za otvarqne na sushtata forma
        private void дамскиТенискиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Вече сте в тази страница! ", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void дамскиБлузиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Вече сте в тази страница! ", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void дамскиПанталониToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Вече сте в тази страница! ", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void дамскиДънкиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Вече сте в тази страница! ", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void дамскиКлиновеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Вече сте в тази страница! ", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void роклиИПолиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Вече сте в тази страница! ", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void якетаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Вече сте в тази страница! ", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }


        //otvarqne na forma kolichka
        private void pictureBox2_Click(object sender, EventArgs e)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(proba, connection);
                try
                {
                    connection.Open();
                    int count = (int)command.ExecuteScalar();
                    if (count == 0)
                    {
                        MessageBox.Show("Все още нямате добавени продукти към кошницата!" + Environment.NewLine + "Моля първо добавете продукти в кошницата, за да преминете към тази страница.", "Празна количка", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        cart cart = new cart();
                        cart.Show();
                        this.Hide();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Възникна грешка: {ex.Message}", "Грешка");
                }
            }
        }

        private void label8_Click(object sender, EventArgs e)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(proba, connection);
                try
                {
                    connection.Open();
                    int count = (int)command.ExecuteScalar();
                    if (count == 0)
                    {
                        MessageBox.Show("Все още нямате добавени продукти към кошницата!" + Environment.NewLine + "Моля първо добавете продукти в кошницата, за да преминете към тази страница.", "Празна количка", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        cart cart = new cart();
                        cart.Show();
                        this.Hide();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Възникна грешка: {ex.Message}", "Грешка");
                }
            }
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
    }
}
