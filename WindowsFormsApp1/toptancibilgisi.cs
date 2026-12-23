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
    public partial class toptancibilgisi : Form
    {
        public toptancibilgisi()
        {
            InitializeComponent();
        }
        SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=StokTakip;Integrated Security=True");
        public void griddoldur()
        {
            SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=StokTakip;Integrated Security=True");
            SqlDataAdapter da = new SqlDataAdapter("Select adi as ADI,soyadi as SOYADI,tckimlikno [TC KİMLİK NUMARASI],telefonno as [TELEFON NUMARASI],adres as ADRES,mail as MAİL,il AS İL,ilce AS İLÇE,mahalle AS MAHALLE,ulke AS ÜLKE,resmi AS RESİM,ibanno AS İBANNO From toptanci", con);
            DataSet ds = new DataSet();
            con.Open();
            da.Fill(ds, "toptanci");
            dataGridView1.DataSource = ds.Tables["toptanci"];
            con.Close();
        }

        private void toptancibilgisi_Load(object sender, EventArgs e)
        {
            griddoldur();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand();
            con.Open();
            cmd.Connection = con;
            cmd.CommandText = "insert into toptanci (adi,soyadi,tckimlikno,telefonno,adres,mail,il,ilce,mahalle,ulke,resmi,ibanno) values ('" + textBox1.Text + "','" + textBox2.Text + "','" + textBox3.Text + "','" + textBox4.Text + "','" + textBox5.Text + "','" + textBox6.Text + "','" + textBox7.Text + "','" + textBox8.Text + "','" + textBox9.Text + "','" + textBox10.Text + "','" + textBox12.Text + "','" + textBox13.Text + "')";
            cmd.ExecuteNonQuery();
            con.Close();
            griddoldur();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand();
            con.Open();
            cmd.Connection = con;
            cmd.CommandText = "delete from toptanci where tckimlikno='" + textBox3.Text + "'";
            cmd.ExecuteNonQuery();
            con.Close();
            griddoldur();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand();
            con.Open();
            cmd.Connection = con;
            cmd.CommandText = "update toptanci set adi='" + textBox1.Text + "', soyadi='" + textBox2.Text + "',telefonno='" + textBox4.Text + "',adres='" + textBox5.Text + "',mail='" + textBox6.Text + "',il='" + textBox7.Text + "',ilce='" + textBox8.Text + "',mahalle='" + textBox9.Text + "',ulke='" + textBox10.Text + "',resmi='" + textBox12.Text + "',ibanno='" + textBox13.Text + "' where tckimlikno='" + textBox3.Text + "'";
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
            textBox7.Text = dataGridView1.CurrentRow.Cells[6].Value.ToString();
            textBox8.Text = dataGridView1.CurrentRow.Cells[7].Value.ToString();
            textBox9.Text = dataGridView1.CurrentRow.Cells[8].Value.ToString();
            textBox10.Text = dataGridView1.CurrentRow.Cells[9].Value.ToString();
            pictureBox1.ImageLocation = dataGridView1.CurrentRow.Cells[10].Value.ToString();
            textBox12.Text = dataGridView1.CurrentRow.Cells[10].Value.ToString();
            textBox13.Text = dataGridView1.CurrentRow.Cells[11].Value.ToString();
        }

        private void textBox11_TextChanged(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=StokTakip;Integrated Security=True");
            SqlDataAdapter da = new SqlDataAdapter("Select adi as ADI,soyadi as SOYADI,tckimlikno [TC KİMLİK NUMARASI],telefonno as [TELEFON NUMARASI],adres as ADRES,mail as MAİL,il AS İL,ilce AS İLÇE,mahalle AS MAHALLE,ulke AS ÜLKE,resmi AS RESİM,ibanno AS İBANNO From toptanci where adi like '" + textBox11.Text + "%'", con);

            DataSet ds = new DataSet();
            con.Open();
            da.Fill(ds, "toptanci");
            dataGridView1.DataSource = ds.Tables["toptanci"];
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
