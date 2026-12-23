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
    public partial class siparislerigoruntule : Form
    {
        public siparislerigoruntule()
        {
            InitializeComponent();
        }
        DataTable table;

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
            label2.Text = "_______Toplam Sipariş Gideri_______________________________" + iTotal.ToString() + "_____ + ";
        }
        public void griddoldur()
        {
            SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=StokTakip;Integrated Security=True");
            SqlDataAdapter da = new SqlDataAdapter("Select adisoyadi AS [ADI SOYADI],cinsi AS CİNSİ,toplamsiparis AS [TOPLAM SİPARİŞ],tarih AS [ALIŞ TARİHİ],odemetarihi AS [SON ÖDEME TARİHİ] From siparis", con);
            con.Open();
            SqlCommand cmd = new SqlCommand("Select isnull(alisfiyat,'Genel Toplam'),SUM(toplamsiparis) from siparis GROUP BY CUBE(alisfiyat)");
            cmd.Connection = con;
            DataSet ds = new DataSet();
            table = new DataTable();

           

            da.Fill(table);
            dataGridView1.DataSource = table;

            con.Close();
        }

        private void siparislerigoruntule_Load(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=StokTakip;Integrated Security=True");
            con.Open();
            SqlCommand cmd = new SqlCommand("Select * From toptanci left join siparis on toptanci.adres=siparis.odemetarihi");
            cmd.Connection = con;
            SqlDataReader oku = cmd.ExecuteReader();
            while (oku.Read())
            {
                comboBox1.Items.Add(oku["adi"].ToString() + " " + oku["soyadi"].ToString());

                if (Convert.ToDateTime(oku["odemetarihi"]) <= dateTimePicker2.Value)
                {

                    MessageBox.Show("");
                }

            }
            
            con.Close();
            griddoldur();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DataView dv = table.DefaultView;
            dv.RowFilter = string.Format("[ALIŞ TARİHİ] >= '{0}' AND [ALIŞ TARİHİ] <= '{1}'", dateTimePicker1.Value, dateTimePicker2.Value);
            dataGridView1.DataSource = dv;
            toplamal();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=StokTakip;Integrated Security=True");
            SqlDataAdapter da = new SqlDataAdapter("Select adisoyadi AS [ADI SOYADI],cinsi AS CİNSİ,toplamsiparis AS [TOPLAM SİPARİŞ],tarih AS [ALIŞ TARİHİ],odemetarihi AS [SON ÖDEME TARİHİ] From siparis where cinsi like '" + textBox1.Text + "%'", con);
            con.Open();
            SqlCommand cmd = new SqlCommand("Select isnull(alisfiyat,'Genel Toplam'),SUM(toplamsiparis) from siparis GROUP BY CUBE(alisfiyat)");
            cmd.Connection = con;
            DataSet ds = new DataSet();
            table = new DataTable();



            da.Fill(table);
            dataGridView1.DataSource = table;

            con.Close();
            toplamal();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=StokTakip;Integrated Security=True");
            SqlDataAdapter da = new SqlDataAdapter("Select adisoyadi AS [ADI SOYADI],cinsi AS CİNSİ,toplamsiparis AS [TOPLAM SİPARİŞ],tarih AS [ALIŞ TARİHİ],odemetarihi AS [SON ÖDEME TARİHİ] From siparis where adisoyadi like '" + comboBox1.Text + "%'", con);
            con.Open();
            SqlCommand cmd = new SqlCommand("Select isnull(alisfiyat,'Genel Toplam'),SUM(toplamsiparis) from siparis GROUP BY CUBE(alisfiyat)");
            cmd.Connection = con;
            DataSet ds = new DataSet();
            table = new DataTable();



            da.Fill(table);
            dataGridView1.DataSource = table;

            con.Close();
            toplamal();
        }
    }
}
