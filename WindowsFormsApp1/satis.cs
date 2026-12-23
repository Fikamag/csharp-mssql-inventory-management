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
    public partial class satis : Form
    {
        public satis()
        {
            InitializeComponent();
        }
        SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=StokTakip;Integrated Security=True");
       
        private void satis_Load(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=StokTakip;Integrated Security=True");
            con.Open();
            SqlCommand cmd = new SqlCommand("Select * From deposorumlu");
            cmd.Connection = con;
            SqlDataReader oku = cmd.ExecuteReader();
            while (oku.Read())
            {
                comboBox1.Items.Add(oku["adi"].ToString() +" " + oku["soyadi"].ToString());

            }
            con.Close();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=StokTakip;Integrated Security=True");
            con.Open();
            SqlCommand cmd = new SqlCommand("Select * From musteri where musterino = '" + textBox2.Text + "'", con);
            cmd.Connection = con;
            SqlDataReader oku = cmd.ExecuteReader();
            while (oku.Read())
            {
                textBox3.Text = oku["adi"].ToString();
                textBox1.Text = oku["soyadi"].ToString();

            }
            con.Close();
        }
        double h;
        private void textBox8_TextChanged(object sender, EventArgs e)
        {
           
            SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=StokTakip;Integrated Security=True");
            con.Open();
            SqlCommand cmd = new SqlCommand("Select * From urun where barkodno = '" + textBox8.Text + "'", con);
            cmd.Connection = con;
            SqlDataReader oku = cmd.ExecuteReader();
            if(textBox2.Text == "0000")
            while (oku.Read())
            {
                textBox7.Text = oku["kategori"].ToString();
                textBox6.Text = oku["cinsi"].ToString();
                textBox9.Text = oku["satisfiyat"].ToString();
            }
            else
            {
                while (oku.Read())
                {
                    textBox7.Text = oku["kategori"].ToString();
                    textBox6.Text = oku["cinsi"].ToString();
                    textBox9.Text = (Convert.ToDouble(oku["satisfiyat"]) * (0.9)).ToString();
                }

            }

            
            con.Close();
        }
        double a, b, c, d, f, g;
        private void button1_Click(object sender, EventArgs e)
        {
            
            if (textBox2.Text != "" && textBox8.Text != "" && textBox5.Text != "")
            {

                f = Convert.ToDouble(textBox9.Text);
                a = Convert.ToDouble(textBox5.Text);
                con.Open();

                SqlCommand cmd1 = new SqlCommand("Select * From urun where barkodno = '" + textBox8.Text + "'", con);
                cmd1.Connection = con;
                SqlDataReader oku = cmd1.ExecuteReader();
                while (oku.Read())
                {
                    b = Convert.ToUInt32(oku["kilo"].ToString());
                    c = b - a;
                }
                con.Close();
                SqlCommand cmd2 = new SqlCommand();
                con.Open();
                cmd2.Connection = con;
                cmd2.CommandText = "update urun set kilo = '" + c + "' where barkodno = '" + textBox8.Text + "'";
                cmd2.ExecuteNonQuery();
                con.Close();
                
                SqlCommand cmd = new SqlCommand();
                SqlCommand cmd3 = new SqlCommand();
                con.Open();
                cmd.Connection = con;
                cmd3.Connection = con;
                d = Convert.ToDouble(textBox5.Text);

                
                double g = d * f;

                cmd.CommandText = "INSERT INTO satis(adisoyadi,cinsi,kilosu,tarih,toplamgelir,deposorumluadi) values ('" + textBox3.Text + " " + textBox1.Text + "','" + textBox6.Text + "','" + textBox5.Text + "','" +dateTimePicker1.Text + "','" + g + "','" + comboBox1.Text + "')";
                cmd3.CommandText = "INSERT INTO gelir(gelirturu,gelir,tarih) values ('" + "Satış Geliri" + "','" + g + "','" + dateTimePicker1.Text+ "')";
                cmd3.ExecuteNonQuery();
                    
                cmd.ExecuteNonQuery();
                con.Close();
                MessageBox.Show("Satış Başarıyla Gerçekleşmiştir");
                
            }
            else
            {
                MessageBox.Show("Lütfen Tüm Bilgileri doldurunuz");
            }
        }
    }
}
