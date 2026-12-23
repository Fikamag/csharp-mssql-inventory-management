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
    public partial class deposorumlubilgisi : Form
    {
        public deposorumlubilgisi()
        {
            InitializeComponent();
        }
        SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=StokTakip;Integrated Security=True");
        public void griddoldur()
        {
            SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=StokTakip;Integrated Security=True");
            SqlDataAdapter da = new SqlDataAdapter("Select adi as ADI,soyadi as SOYADI,tckimlikno [TC KİMLİK NUMARASI],telefonno as [TELEFON NUMARASI],adres as ADRES,mail as MAİL,resmi AS RESİM From deposorumlu", con);
            DataSet ds = new DataSet();
            con.Open();
            da.Fill(ds, "deposorumlu");
            dataGridView1.DataSource = ds.Tables["deposorumlu"];
            con.Close();
        }


        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void deposorumlubilgisi_Load(object sender, EventArgs e)
        {
            griddoldur();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand();
            con.Open();
            cmd.Connection = con;
            cmd.CommandText = "insert into deposorumlu (adi,soyadi,tckimlikno,telefonno,adres,mail,resmi) values ('" + textBox1.Text + "','" + textBox2.Text + "','" + textBox3.Text + "','" + textBox4.Text + "','" + textBox5.Text + "','" + textBox6.Text + "','" + textBox8.Text + "')";
            cmd.ExecuteNonQuery();
            con.Close();
            griddoldur();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand();
            con.Open();
            cmd.Connection = con;
            cmd.CommandText = "delete from deposorumlu where tckimlikno='" + textBox3.Text + "'";
            cmd.ExecuteNonQuery();
            con.Close();
            griddoldur();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand();
            con.Open();
            cmd.Connection = con;
            cmd.CommandText = "update deposorumlu set adi='" + textBox1.Text + "', soyadi='" + textBox2.Text + "',telefonno='" + textBox4.Text + "',adres='" + textBox5.Text + "',mail='" + textBox6.Text + "',resmi='" + textBox8.Text + "' where tckimlikno='" + textBox3.Text + "'";
            cmd.ExecuteNonQuery();
            con.Close();
            griddoldur();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            textBox1.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
            textBox2.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
            textBox3.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
            textBox4.Text = dataGridView1.CurrentRow.Cells[3].Value.ToString();
            textBox5.Text = dataGridView1.CurrentRow.Cells[4].Value.ToString();
            textBox6.Text = dataGridView1.CurrentRow.Cells[5].Value.ToString();
            
                pictureBox1.ImageLocation = dataGridView1.CurrentRow.Cells[6].Value.ToString();
            
           
        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=StokTakip;Integrated Security=True");
            SqlDataAdapter da = new SqlDataAdapter("Select adi as ADI,soyadi as SOYADI,tckimlikno [TC KİMLİK NUMARASI],telefonno as [TELEFON NUMARASI],adres as ADRES,mail as MAİL,resmi AS RESİM From deposorumlu where adi like '" + textBox7.Text + "%'", con);
            
            DataSet ds = new DataSet();
            con.Open();
            da.Fill(ds, "deposorumlu");
            dataGridView1.DataSource = ds.Tables["deposorumlu"];
            con.Close();
           
        }

        private void button4_Click(object sender, EventArgs e)
        {
            OpenFileDialog dosya = new OpenFileDialog();
            dosya.Filter = "Resim Dosyası |*.jpg;*.nef;*.png |  Tüm Dosyalar |*.*";
            dosya.ShowDialog();
            string dosyayolu = dosya.FileName;
            textBox8.Text = dosyayolu;
            pictureBox1.ImageLocation = dosyayolu;
        }
    }
}
