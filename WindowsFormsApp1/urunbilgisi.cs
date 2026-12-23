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
    public partial class urunbilgisi : Form
    {
        public urunbilgisi()
        {
            InitializeComponent();
        }
        SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=StokTakip;Integrated Security=True");
        public void griddoldur()
        {
            SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=StokTakip;Integrated Security=True");
            SqlDataAdapter da = new SqlDataAdapter("Select barkodno AS [BARKOD NUMARASI],kategori AS KATEGORİ,cinsi AS CİNSİ,rafno AS [RAF NUMARASI],kilo AS KİLO,satisfiyat AS [SATIŞ FİYATI] From urun", con);
            DataSet ds = new DataSet();
            con.Open();
            da.Fill(ds, "urun");
            dataGridView1.DataSource = ds.Tables["urun"];
            con.Close();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            textBox1.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
            comboBox1.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
            comboBox2.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
            textBox5.Text = dataGridView1.CurrentRow.Cells[3].Value.ToString();
            textBox4.Text = dataGridView1.CurrentRow.Cells[4].Value.ToString();
            
        }

        private void urunbilgisi_Load(object sender, EventArgs e)
        {
            griddoldur();
            SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=StokTakip;Integrated Security=True");
            con.Open();
            SqlCommand cmd = new SqlCommand("Select * From kategori");
            cmd.Connection = con;
            SqlDataReader oku = cmd.ExecuteReader();
            while (oku.Read())
            {
                comboBox1.Items.Add(oku["kategori"]);
                
            }
            con.Close();
            SqlConnection con1 = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=StokTakip;Integrated Security=True");
            con1.Open();
            SqlCommand cmd1 = new SqlCommand("Select * From cinsi");
            cmd1.Connection = con1;
            SqlDataReader oku1 = cmd1.ExecuteReader();
            while (oku1.Read())
            {
                comboBox2.Items.Add(oku1["cinsi"]);

            }
            con1.Close();


        }

        private void button1_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand();
            con.Open();
            cmd.Connection = con;
            cmd.CommandText = "insert into urun (barkodno,kategori,cinsi,rafno,kilo,satisfiyat) values ('" + textBox1.Text + "','" + comboBox1.Text + "','" + comboBox2.Text + "','" + textBox5.Text + "','" + textBox4.Text + "','" + textBox2.Text + "')";
            cmd.ExecuteNonQuery();
            con.Close();
            griddoldur();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand();
            con.Open();
            cmd.Connection = con;
            cmd.CommandText = "delete from urun where barkodno='" + textBox1.Text + "'";
            cmd.ExecuteNonQuery();
            con.Close();
            griddoldur();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand();
            con.Open();
            cmd.Connection = con;
            cmd.CommandText = "update urun set kategori='" + comboBox1.Text + "',cinsi='" + comboBox2.Text + "',rafno='" + textBox5.Text + "',kilo='" + textBox4.Text + "',satisfiyat='" + textBox2.Text + "' where barkodno='" + textBox1.Text + "'";
            cmd.ExecuteNonQuery();
            con.Close();
            griddoldur();
        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=StokTakip;Integrated Security=True");
            SqlDataAdapter da = new SqlDataAdapter("Select barkodno AS [BARKOD NUMARASI],kategori AS KATEGORİ,cinsi AS CİNSİ,rafno AS [RAF NUMARASI],kilo AS KİLO,satisfiyat AS [SATIŞ FİYATI] From urun where cinsi like '" + textBox7.Text + "%'", con);

            DataSet ds = new DataSet();
            con.Open();
            da.Fill(ds, "urun");
            dataGridView1.DataSource = ds.Tables["urun"];
            con.Close();
        }
    }
}
