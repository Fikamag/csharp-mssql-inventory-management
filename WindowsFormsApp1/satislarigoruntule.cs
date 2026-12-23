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
    public partial class satislarigoruntule : Form
    {
        public satislarigoruntule()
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
                        iTotal += Convert.ToDecimal(dataGridView1.Rows[index].Cells[4].Value);
                    }


                };
            label2.Text = "_______Toplam Satışlar_______________________________" + iTotal.ToString() + "_____ + ";
        }
        public void griddoldur()
        {
            SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=StokTakip;Integrated Security=True");
            SqlDataAdapter da = new SqlDataAdapter("Select adisoyadi AS [ADI SOYADI],cinsi AS CİNSİ, kilosu AS KİLOSU,tarih AS [SATIŞ TARİHİ],toplamgelir AS [TOPLAM GELİR],deposorumluadi [DEPO SORUMLUSUNUN ADI] From satis", con);
            DataSet ds = new DataSet();
            table = new DataTable();
            con.Open();
            da.Fill(table);
            dataGridView1.DataSource = table;
            con.Close();
            toplamal();
        }
        private void satislarigoruntule_Load(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=StokTakip;Integrated Security=True");
            con.Open();
            SqlCommand cmd = new SqlCommand("Select * From deposorumlu");
            cmd.Connection = con;
            SqlDataReader oku = cmd.ExecuteReader();
            while (oku.Read())
            {
                comboBox1.Items.Add(oku["adi"].ToString() + " " + oku["soyadi"].ToString());

            }
            con.Close();
            griddoldur();
        
        }
        
        private void button1_Click(object sender, EventArgs e)
        {
            
            DataView dv = table.DefaultView;
            dv.RowFilter = string.Format("[SATIŞ TARİHİ] >= '{0}' AND [SATIŞ TARİHİ] <= '{1}'", dateTimePicker1.Value, dateTimePicker2.Value);
            dataGridView1.DataSource = dv;
            toplamal();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=StokTakip;Integrated Security=True");
            SqlDataAdapter da = new SqlDataAdapter("Select adisoyadi AS [ADI SOYADI],cinsi AS CİNSİ, kilosu AS KİLOSU,tarih AS [SATIŞ TARİHİ],toplamgelir AS [TOPLAM GELİR],deposorumluadi [DEPO SORUMLUSUNUN ADI] From satis where adisoyadi like '" + textBox1.Text+"%'", con);
            DataSet ds = new DataSet();
            con.Open();
            da.Fill(ds, "satis");
            dataGridView1.DataSource = ds.Tables["satis"];
            con.Close();
            toplamal();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=StokTakip;Integrated Security=True");
            SqlDataAdapter da = new SqlDataAdapter("Select adisoyadi AS [ADI SOYADI],cinsi AS CİNSİ, kilosu AS KİLOSU,tarih AS [SATIŞ TARİHİ],toplamgelir AS [TOPLAM GELİR],deposorumluadi [DEPO SORUMLUSUNUN ADI] From satis where deposorumluadi like '" + comboBox1.Text + "%'", con);
            DataSet ds = new DataSet();
            con.Open();
            da.Fill(ds, "satis");
            dataGridView1.DataSource = ds.Tables["satis"];
            con.Close();
            toplamal();
        }
    }
}
