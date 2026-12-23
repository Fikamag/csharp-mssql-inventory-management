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
using System.Data.SqlTypes;

namespace WindowsFormsApp1
{
    public partial class siparisekle : Form
    {
        public siparisekle()
        {
            InitializeComponent();
        }
        SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=StokTakip;Integrated Security=True");
        public void griddoldur()
        {
            SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=StokTakip;Integrated Security=True");
            SqlDataAdapter da = new SqlDataAdapter("Select barkodno AS [BARKOD NUMARASI],kategori AS KATEGORİ,cinsi AS CİNSİ,rafno AS [RAF NUMARASI],kilo AS KİLO,alisfiyat AS [ALIŞ FİYATI],satisfiyat AS [SATIŞ FİYATI] From urun", con);
            DataSet ds = new DataSet();
            con.Open();
            da.Fill(ds, "urun");
            dataGridView1.DataSource = ds.Tables["urun"];
            con.Close();
        }
        private void siparisekle_Load(object sender, EventArgs e)
        {
            griddoldur();

        }
        
        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            griddoldur();
            SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=StokTakip;Integrated Security=True");
            con.Open();
            SqlCommand cmd = new SqlCommand("Select * From toptanci where tckimlikno = '" + textBox3.Text + "'", con);
            cmd.Connection = con;
            SqlDataReader oku = cmd.ExecuteReader();
            while (oku.Read())
            {
                textBox1.Text = oku["adi"].ToString();
                textBox2.Text = oku["soyadi"].ToString();
                textBox11.Text = oku["ibanno"].ToString();
                if ("Türkiye" == oku["ulke"].ToString())
                {
                    h = 2;
                    label15.Text = h + " " + " \\5";
                }
                if ("Türkiye" == oku["ulke"].ToString() && "Iğdır" == oku["il"].ToString())
                {
                    h = 3;
                    label15.Text = h + " " + " \\5";
                }
                if ("Türkiye" == oku["ulke"].ToString() && "Iğdır" == oku["il"].ToString() && "Merkez" == oku["ilce"].ToString())
                {
                    h = 4;
                    label15.Text = h + " " + " \\5";
                }
                if ("Türkiye" == oku["ulke"].ToString() && "Iğdır" == oku["il"].ToString() && "Merkez" == oku["ilce"].ToString() && "Bağlar" == oku["mahalle"].ToString())
                {
                    h = 5;
                    label15.Text = h + " " + " \\5";
                }
                

            }
            
            
            
            con.Close();
            
        }

        private void textBox8_TextChanged(object sender, EventArgs e)
        {
            griddoldur();
            SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=StokTakip;Integrated Security=True");
            con.Open();
            SqlCommand cmd = new SqlCommand("Select * From urun where barkodno = '" + textBox8.Text + "'", con);
            cmd.Connection = con;
            SqlDataReader oku = cmd.ExecuteReader();
            while (oku.Read())
            {
                textBox7.Text = oku["kategori"].ToString();
                textBox6.Text = oku["cinsi"].ToString();
                textBox4.Text = oku["rafno"].ToString();
                
            }
            con.Close();
        }
        double a, b, c, d, f, g, h = 1, t, y;

       

        private void Ekle_Click(object sender, EventArgs e)
        {

            griddoldur();
            if (textBox3.Text != "" && textBox8.Text != "" && textBox5.Text != "" && textBox10.Text != "" && textBox9.Text != "" ) 
            {
               
            
                a = Convert.ToDouble(textBox5.Text);
                con.Open();

                SqlCommand cmd1 = new SqlCommand("Select * From urun where barkodno = '" + textBox8.Text + "'", con);
                cmd1.Connection = con;
                SqlDataReader oku = cmd1.ExecuteReader();
                while (oku.Read())
                {
                    b = Convert.ToUInt32(oku["kilo"].ToString());
                    c = b + a;
                }
                con.Close();
                SqlCommand cmd2 = new SqlCommand();
                con.Open();
                cmd2.Connection = con;
                cmd2.CommandText = "update urun set alisfiyat = '" + textBox10.Text + "' , satisfiyat = '" + textBox9.Text + "', kilo = '" + c + "' where barkodno = '" + textBox8.Text + "'";
                cmd2.ExecuteNonQuery();
                con.Close();
                griddoldur();
                SqlCommand cmd = new SqlCommand();
                
                con.Open();
                cmd.Connection = con;
               
                d = Convert.ToDouble(textBox5.Text);

                f = Convert.ToDouble(textBox10.Text);
                double g = d * f;

                cmd.CommandText = "INSERT INTO siparis(adisoyadi,kilo,cinsi,alisfiyat,toplamsiparis,tarih,odemetarihi) values ('" + textBox1.Text + " " + textBox2.Text + "','" + textBox5.Text + "','" + textBox6.Text + "','" + textBox10.Text + "','" + g + "','" + dateTimePicker1.Text + "','" + dateTimePicker2.Text + "')";
                cmd.ExecuteNonQuery();
               
                SqlCommand cmd3 = new SqlCommand();
               
                
                cmd3.Connection = con;
                cmd3.CommandText = "INSERT INTO borclar(adisoyadi,ibanno,borclar,tarih) values ('" + textBox1.Text + " " + textBox2.Text + "','" + textBox11.Text + "','" + g + "','" + dateTimePicker1.Text + "')";
                cmd3.ExecuteNonQuery();




               







                con.Close();
                MessageBox.Show("Sipariş Başarıyla Gerçekleşmiştir");
                
            }
            else { MessageBox.Show("Lütfen Tüm Bilgileri doldurunuz");
            }
        }
    }
}
