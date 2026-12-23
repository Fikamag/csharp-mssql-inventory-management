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
    public partial class kategoriekle : Form
    {
        public kategoriekle()
        {
            InitializeComponent();
        }

        
        SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=StokTakip;Integrated Security=True");



        private void kategoriekle_Load(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=StokTakip;Integrated Security=True");
            con.Open();
            SqlCommand cmd = new SqlCommand("Select * From kategori ");
            cmd.Connection = con;
            SqlDataReader oku = cmd.ExecuteReader();
            while (oku.Read())
            {
                comboBox1.Items.Add(oku["kategori"]);
            }
            con.Close();
        }

       

        private void button1_Click_1(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand();
            con.Open();
            cmd.Connection = con;
            cmd.CommandText = "insert into kategori (kategori) values ('" + textBox1.Text + "')";
            cmd.ExecuteNonQuery();
            con.Close();
            comboBox1.Items.Add(textBox1.Text);

            label4.Text = textBox1.Text + "  kategorisi eklenmiştir";
            textBox1.Clear();

        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand();
            con.Open();
            cmd.Connection = con;
            cmd.CommandText = "delete from kategori where kategori='" + comboBox1.Text + "'";
            cmd.ExecuteNonQuery();
            con.Close();

            label3.Text = comboBox1.Text + " kategorisi silinmiştir";
            comboBox1.Items.Remove(comboBox1.Text);
        }
    }
}
