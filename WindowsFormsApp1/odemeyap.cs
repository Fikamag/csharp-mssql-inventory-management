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
    public partial class odemeyap : Form
    {
        public odemeyap()
        {
            InitializeComponent();
        }
        DataTable table = new DataTable();
        SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=StokTakip;Integrated Security=True");
        public void toplamal()
        {
            decimal iTotal = 0;
            if (dataGridView1 != null)

                if (dataGridView1.RowCount > 1)
                {


                    for (int index = 0; index <= dataGridView1.RowCount - 1; ++index)
                    {
                        iTotal += Convert.ToDecimal(dataGridView1.Rows[index].Cells[2].Value);
                    }


                };
            label6.Text = "Toplam Borç = " + iTotal.ToString();
        }
        public void griddoldur()
        {

            SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=StokTakip;Integrated Security=True");
            
            SqlDataAdapter da = new SqlDataAdapter("Select adisoyadi as [ADI SOYADI],SUM(borclar) as [BORÇ MİKTARI] from borclar Group By(adisoyadi)", con);
            SqlDataAdapter da2 = new SqlDataAdapter("Select id as [SİPARİŞ KODU], adisoyadi as [ADI SOYADI],ibanno as IBANNO,borclar as [BORÇ MİKTARI],tarih as TARİH from borclar", con);
            DataSet ds = new DataSet();
            con.Open();
            da2.Fill(ds, "borclar");
            dataGridView1.DataSource = ds.Tables["borclar"];

            con.Close();

        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            textBox3.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
            textBox4.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
            textBox1.Text = dataGridView1.CurrentRow.Cells[3].Value.ToString();
            textBox2.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
            dateTimePicker1.Text = dataGridView1.CurrentRow.Cells[4].Value.ToString();
           
        }


        private void odemeyap_Load(object sender, EventArgs e)
        {
            


            griddoldur();

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=StokTakip;Integrated Security=True");
            con.Open();
            SqlCommand cmd = new SqlCommand("Select * From toptanci where tckimlikno ='" + textBox3.Text + "'", con);
            cmd.Connection = con;
            SqlDataReader oku = cmd.ExecuteReader();
            while (oku.Read())
            {
                textBox4.Text = (oku["adi"].ToString() + " " + oku["soyadi"].ToString());
                textBox2.Text = oku["ibanno"].ToString();


            }
            oku.Close();
            con.Close();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand cmd1 = new SqlCommand("Select resmi From toptanci where ibanno like '" + textBox2.Text + "%'", con);
            cmd1.Connection = con;
            SqlDataReader oku1 = cmd1.ExecuteReader();
            
                while (oku1.Read())
                {
                    OpenFileDialog dosya = new OpenFileDialog();
                    dosya.Filter = "Resim Dosyası |*.jpg;*.nef;*.png |  Tüm Dosyalar |*.*";

                    string dosyayolu = dosya.FileName;



                    pictureBox1.ImageLocation = (oku1["resmi"].ToString());
                }

            oku1.Close();
            con.Close();
        }
        decimal a = 0, b = 0, c = 0;

        private void button2_Click(object sender, EventArgs e)
        {

            con.Open();
            SqlCommand cmd = new SqlCommand("Insert into gider(giderturu,gider,tarih) values ('" + "Ödeme Gideri" + "','" + textBox1.Text + "','" + dateTimePicker1.Text + "',con");
            SqlCommand cmd1 = new SqlCommand("Insert into gider(adisoyadi,ibanno,odemesekli,odememiktar,tarih) values ('" + textBox4.Text + "','" + textBox2.Text + "','" + "Peşin Ödeme" + "','" + textBox1.Text + "','" + dateTimePicker1.Value + "'");
            b = Convert.ToDecimal(textBox2.Text);

            SqlCommand cmd3 = new SqlCommand("Select * From borclar where ibanno = '" + textBox2.Text + "'");
            cmd1.Connection = con;

            cmd3.Connection = con;
            SqlDataReader oku = cmd3.ExecuteReader();
            while (oku.Read())
            {
                a = Convert.ToInt32(oku["borclar"].ToString());

                c = a - b;

            }
            con.Close();
            SqlCommand cmd2 = new SqlCommand();
            con.Open();
            cmd2.CommandText = "delete from borclar where id='" + textBox3.Text + "'";
            cmd2.Connection = con;
            cmd2.ExecuteNonQuery();


            cmd.Connection = con;


            cmd.CommandText = "Insert into gider(giderturu,gider,tarih) values ('" + "Ödeme Gideri" + "','" + textBox1.Text + "','" + dateTimePicker1.Text + "')";
            cmd1.CommandText = "Insert into odeme(adisoyadi,ibanno,odemesekli,odememiktar,tarih) values ('" + textBox4.Text + "','" + textBox2.Text + "','" + "Çek İle Ödeme" + "','" + textBox1.Text + "','" + dateTimePicker1.Text + "')";
            cmd.ExecuteNonQuery();
            cmd1.ExecuteNonQuery();

            con.Close();
            griddoldur();

        }
        
        private void button1_Click(object sender, EventArgs e)
        {
            DateTime zaman = dateTimePicker1.Value;
            string format = "yyyy-MM-dd";
            var zamanim = zaman.ToString(format);
            b = Convert.ToDecimal(textBox2.Text);
            con.Open();
            SqlCommand cmd = new SqlCommand("Insert into gider(giderturu,gider,tarih) values ('" + "Ödeme Gideri" + "','" + textBox1.Text + "','" +dateTimePicker1.Text + "',con");
            SqlCommand cmd1 = new SqlCommand("Insert into gider(adisoyadi,ibanno,odemesekli,odememiktar,tarih) values ('" + textBox4.Text + "','" + textBox2.Text + "','" +"Peşin Ödeme"+ "','" + textBox1.Text + "','" + dateTimePicker1.Value + "'");
            

            SqlCommand cmd3 = new SqlCommand("Select adisoyadi,SUM(borclar) as borclar From borclar group by(adisoyadi)");
            cmd1.Connection = con;
            
            cmd3.Connection = con;
            SqlDataReader oku = cmd3.ExecuteReader();
            while (oku.Read())
            {
                a = Convert.ToDecimal(oku["borclar"].ToString());
                
                
                
            }
            c = a - b;
            con.Close();
            SqlCommand cmd2 = new SqlCommand();
            con.Open();
            cmd2.CommandText = "delete from borclar where id='" + textBox3.Text + "'";
            cmd2.Connection = con;
            cmd2.ExecuteNonQuery();


            cmd.Connection = con;
            
            
            cmd.CommandText = "Insert into gider(giderturu,gider,tarih) values ('" + "Ödeme Gideri" + "','" + textBox1.Text + "','" + dateTimePicker1.Text + "')";
            cmd1.CommandText = "Insert into odeme(adisoyadi,ibanno,odemesekli,odememiktar,tarih) values ('" + textBox4.Text + "','" + textBox2.Text + "','" + "Peşin Ödeme" + "','" + textBox1.Text + "','" + dateTimePicker1.Text + "')";
            cmd.ExecuteNonQuery();
            cmd1.ExecuteNonQuery();
           
            con.Close();
            griddoldur();

        }
    }
}
