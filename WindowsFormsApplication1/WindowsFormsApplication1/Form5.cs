using MySql.Data.MySqlClient;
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

namespace WindowsFormsApplication1
{
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form4 newForm= new Form4();
            newForm.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            

            String isp = userMusic.Text;
            String naz = textBox1.Text;
            String janr = textBox2.Text;

            BDML db = new BDML();
            MySqlCommand command = new MySqlCommand("INSERT INTO `music` (`ispolnitel`, `nazvanie_treka`, `janr`) VALUES (@is, @naz, @janr)", db.getConnection());
            
            command.Parameters.Add("@is", MySqlDbType.VarChar).Value = isp;
            command.Parameters.Add("@naz", MySqlDbType.VarChar).Value = naz;
            command.Parameters.Add("@janr", MySqlDbType.VarChar).Value = janr;

            db.openConnection();

            if (command.ExecuteNonQuery() == 1)
                MessageBox.Show("Вы дабавили песню");

            db.closeConnection();


        }
    }
}
