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
    public partial class anamenu : Form
    {
        public anamenu()
        {
            InitializeComponent();
        }
        DataTable table = new DataTable();
        SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=StokTakip;Integrated Security=True");
       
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
            decimal iTotal = 0;
           

                if (dataGridView1.RowCount > 1)
                {


                    for (int index = 0; index <= dataGridView1.RowCount - 1; ++index)
                    {
                        iTotal += Convert.ToDecimal(dataGridView1.Rows[index].Cells[4].Value);
                    }


                };
            label4.Text = "_______Toplam Satışlar_______________________________" + iTotal.ToString() + "_____ + ";

        }
        public void griddoldur2()
        {
            SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=StokTakip;Integrated Security=True");
            SqlDataAdapter da = new SqlDataAdapter("Select adisoyadi AS [ADI SOYADI],cinsi AS CİNSİ, kilo AS KİLOSU,alisfiyat AS [ALIŞ FİYATI],toplamsiparis AS [TOPLAM SİPARİŞ],tarih AS [ALIŞ TARİHİ] From siparis", con);
            con.Open();
            SqlCommand cmd = new SqlCommand("Select isnull(alisfiyat,'Genel Toplam'),SUM(toplamsiparis) from siparis GROUP BY CUBE(alisfiyat)");
            cmd.Connection = con;
            

            DataSet ds = new DataSet();
            
            da.Fill(ds, "siparis");
            dataGridView2.DataSource = ds.Tables["siparis"];
            
            con.Close();
            decimal iTotal = 0;
            if (dataGridView2 != null)
            
            if (dataGridView2.RowCount > 1)
            {


                for (int index = 0; index <= dataGridView2.RowCount - 1; ++index)
                {
                    iTotal += Convert.ToDecimal(dataGridView2.Rows[index].Cells[4].Value); 
                }


            };
            label3.Text = "______________________________________" + iTotal.ToString() + "_____ + ";
        }

        private void anamenu_Load(object sender, EventArgs e)
        {

            griddoldur();
            griddoldur2();
        }

        private void Kategori_Opening(object sender, CancelEventArgs e)
        {

        }

        
        

        private void ürünBilgileriToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form urunbilgi = new urunbilgisi();
            urunbilgi.Show();
        }

        private void toptancibilgi_Click(object sender, EventArgs e)
        {
            Form toptancibilgisi = new toptancibilgisi();
            toptancibilgisi.Show();        }

        private void musteribilgi_Click(object sender, EventArgs e)
        {
            Form musteribilgi = new müsteribilgisi();
            musteribilgi.Show();
        }

        private void dsbilgi_Click(object sender, EventArgs e)
        {
            Form deposorumlu = new deposorumlubilgisi();
            deposorumlu.Show();

        }

        private void müşteriToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void müşteriEkleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form siparisekle = new siparisekle();
            siparisekle.Show();
            griddoldur2();
        }

        private void kategoriToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Form kategoriekle = new kategoriekle();
            kategoriekle.Show();
        }

        private void cinsBilgisiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form cinsekle = new cinsekle();
            cinsekle.Show();
        }

        private void görevBilgisiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form gorevbilgi = new gorevbilgi();
            gorevbilgi.Show();
        }

        private void çıkışToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
          
        }

        private void kategoriToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void personelBilgileriToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form personelbilgi = new personelbilgi();
            personelbilgi.Show();
        }

        private void satışlarıGörüntüleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form satislarigoruntule = new satislarigoruntule();
            satislarigoruntule.Show();
        }

        private void kullanıcıEkleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form kullaniciekle = new kullaniciekle();
            kullaniciekle.Show();

        }
        
        private void button1_Click(object sender, EventArgs e)
        {
            decimal iTotal = 0;
            if (dataGridView2.RowCount > 1)
            {
                

                for (int index = 0; index <= dataGridView2.RowCount-1 ; ++index) {
                    iTotal += Convert.ToDecimal(dataGridView2.Rows[index].Cells[4].Value); // toplam? istenen column indexi numaras?
                }
                

            };
            label4.Text = iTotal.ToString();
            
        }

        private void gelirGiderTablolarıToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form gelirgider = new gelirgider();
            gelirgider.Show();
        }

        private void ödemeYapToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form odemeyap = new odemeyap();
            odemeyap.Show();
        }

        private void ödemeleriGörüntüleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form goruntule = new odemelerigoruntule();
            goruntule.Show();
        }
    }
}
