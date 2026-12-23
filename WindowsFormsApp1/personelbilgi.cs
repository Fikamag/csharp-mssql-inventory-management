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
    public partial class personelbilgi : Form
    {
        public personelbilgi()
        {
            InitializeComponent();
        }
        SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=StokTakip;Integrated Security=True");
        public void griddoldur()
        {
            SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=StokTakip;Integrated Security=True");
            SqlDataAdapter da = new SqlDataAdapter("Select tckimlikno AS [TC KİMLİK NUMARASI],adisoyadi AS [ADI SOYADI],gorevi AS [GÖREVİ],maasi AS [MAAŞI],tarih as [İŞE ALINMA TARİHİ],resmi as RESİM From elemanmaas", con);
            DataSet ds = new DataSet();
            con.Open();
            da.Fill(ds, "elemanmaas");
            dataGridView1.DataSource = ds.Tables["elemanmaas"];
            con.Close();
        }
        

        private void personelbilgi_Load(object sender, EventArgs e)
        {
            griddoldur();
            con.Open();
            
            SqlCommand cmd1 = new SqlCommand("Select * From gorevbilgi ");
            cmd1.Connection = con;
            SqlDataReader oku1 = cmd1.ExecuteReader();
            while (oku1.Read())
            {
                comboBox1.Items.Add(oku1["gorev"].ToString());
            }
            con.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand();
            SqlCommand cmd1 = new SqlCommand();
            con.Open();
            cmd.Connection = con;
            cmd1.Connection = con;
            cmd.CommandText = "insert into elemanmaas (tckimlikno,adisoyadi,gorevi,maasi,tarih,resmi) values ('" + textBox1.Text + "','" + textBox2.Text + "','" + comboBox1.Text + "','" + textBox3.Text + "','" + dateTimePicker1.Text + "','" + textBox12.Text + "')";
            cmd1.CommandText = "insert into gider (giderturu,gider,tarih) values ('" + "Personel Gideri" + "','" + textBox3.Text + "','" + dateTimePicker1.Text + "')";
            cmd.ExecuteNonQuery();
            cmd1.ExecuteNonQuery();
            con.Close();
            griddoldur();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand();
           
            con.Open();
            
            cmd.Connection = con;
           
            
            cmd.CommandText = "delete from elemanmaas where tckimlikno='" + textBox1.Text + "'";
            cmd.ExecuteNonQuery();
            con.Close();
            griddoldur();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand();
            SqlCommand cmd1 = new SqlCommand();
            con.Open();
            cmd1.Connection = con;
            cmd1.CommandText = "update gider set gider='" + textBox3.Text + "' where giderturu ='" + "Personel Gideri" + "'";
            cmd1.ExecuteNonQuery();
            cmd.Connection = con;
            cmd.CommandText = "update elemanmaas set adisoyadi='" + textBox2.Text + "',gorevi='" + comboBox1.Text + "',maasi='" + textBox3.Text + "',tarih='" + dateTimePicker1.Value + "',resmi='" + textBox12.Text + "' where tckimlikno='" + textBox1.Text + "'";
            cmd.ExecuteNonQuery();
            con.Close();
            griddoldur();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            textBox1.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
            textBox2.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
            comboBox1.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
            textBox3.Text = dataGridView1.CurrentRow.Cells[3].Value.ToString();
         
            pictureBox1.ImageLocation = dataGridView1.CurrentRow.Cells[5].Value.ToString();
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=StokTakip;Integrated Security=True");
            SqlDataAdapter da = new SqlDataAdapter("Select tckimlikno AS [TC KİMLİK NUMARASI],adisoyadi AS [ADI SOYADI],gorevi AS [GÖREVİ],maasi AS [MAAŞI],resmi AS RESİM From elemanmaas where adisoyadi like '" + textBox4.Text + "%'", con);

            DataSet ds = new DataSet();
            con.Open();
            da.Fill(ds, "elemanmaas");
            dataGridView1.DataSource = ds.Tables["elemanmaas"];
            con.Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            OpenFileDialog dosya = new OpenFileDialog();
            dosya.Filter = "Resim Dosyası |*.jpg;*.nef;*.png |  Tüm Dosyalar |*.*";
            dosya.ShowDialog();
            string dosyayolu = dosya.FileName;
            textBox12.Text = dosyayolu;
            pictureBox1.ImageLocation = dosyayolu;
        }
    }
}
