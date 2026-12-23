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
namespace WindowsFormsApp1
{
    public partial class gorevbilgi : Form
    {
        public gorevbilgi()
        {
            InitializeComponent();
        }
        SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=StokTakip;Integrated Security=True");
        private void gorevbilgi_Load(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=StokTakip;Integrated Security=True");
            con.Open();
            SqlCommand cmd = new SqlCommand("Select * From gorevbilgi");
            cmd.Connection = con;
            SqlDataReader oku = cmd.ExecuteReader();
            while (oku.Read())
            {
                comboBox1.Items.Add(oku["gorev"]);
            }
            con.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand();
            con.Open();
            cmd.Connection = con;
            cmd.CommandText = "insert into gorevbilgi (gorev) values ('" + textBox1.Text + "')";
            cmd.ExecuteNonQuery();
            con.Close();
            comboBox1.Items.Add(textBox1.Text);

            label4.Text = textBox1.Text + "  görevi eklenmiştir";
            textBox1.Clear();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand();
            con.Open();
            cmd.Connection = con;
            cmd.CommandText = "delete from gorevbilgi where gorev='" + comboBox1.Text + "'";
            cmd.ExecuteNonQuery();
            con.Close();

            label3.Text = comboBox1.Text + " görevi silinmiştir";
            comboBox1.Items.Remove(comboBox1.Text);
        }
    }
}
