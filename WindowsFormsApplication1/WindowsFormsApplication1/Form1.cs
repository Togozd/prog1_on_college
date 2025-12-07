using MySql.Data.MySqlClient;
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

namespace WindowsFormsApplication1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)

        {
            string log = loginField.Text;
            string pas = passField.Text;


            BD db = new BD();

            DataTable table = new DataTable();

            MySqlDataAdapter adapter = new MySqlDataAdapter();

            MySqlCommand command = new MySqlCommand("SELECT * FROM `users` WHERE `login` = @uL AND `password` = @uP", db.getConnection()); 
            command.Parameters.Add("@uL", MySqlDbType.VarChar).Value = log;
            command.Parameters.Add("@uP", MySqlDbType.VarChar).Value = pas;

            adapter.SelectCommand = command;
            adapter.Fill(table);

            if (table.Rows.Count > 0)
            {
                this.Hide();
                Form4 newForm = new Form4();
                newForm.Show();
            }
            else
                MessageBox.Show("Вы не вошли!");


         


        }

            private void button2_Click(object sender, EventArgs e)
            {
                Form2 newForm= new Form2();
                newForm.Show();
                this.Hide();
            }

        }
    }


