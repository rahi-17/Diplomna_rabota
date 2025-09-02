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
using System.Windows.Forms;
using System.Runtime.Remoting.Contexts;

namespace Diplomna_rabota
{
   
    public partial class mainform : Form
    {
        string proba = "SELECT COUNT(*) FROM Cart";
        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;
AttachDbFilename=|DataDirectory|\DiplomnaRabota.mdf;
Integrated Security=True;Connect Timeout=30;";

        public mainform()
        {
            InitializeComponent();
        }


        //Izhod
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


        //Forma muje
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

        //Forma jeni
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


        //Forma deca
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

        //Forma kolichka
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
    }
}
