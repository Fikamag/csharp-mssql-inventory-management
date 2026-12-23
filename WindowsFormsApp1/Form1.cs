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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=StokTakip;Integrated Security=True");

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
       

        private void button1_Click(object sender, EventArgs e)
        {

            if (kuladı.Text == "" && sif.Text == "")
            {
                MessageBox.Show("Lütfen giriş bilgilerini doldurunuz");
            }
            else if (kuladı.Text == "")
            {
                MessageBox.Show("Lütfen ID giriniz");
            }
            else if (sif.Text == "")
            {
                MessageBox.Show("Lütfen şifreyi giriniz");
            }
            else
            {
                con.Open();
                SqlCommand komut2 = new SqlCommand("select * from panel where kullaniciadi='" + kuladı.Text + "'", con);
                SqlDataReader okuyucu1 = komut2.ExecuteReader();


                if (okuyucu1.Read() == true)
                {

                    if ( "1" == okuyucu1["yetki"].ToString() )
                    {

                        if (kuladı.Text == okuyucu1["kullaniciadi"].ToString() && sif.Text == okuyucu1["sifre"].ToString())
                        {
                            MessageBox.Show("Hoşgeldin Sayın " + okuyucu1["adi"].ToString() + " " + okuyucu1["soyadi"]);
                            Form frm1 = new anamenu1();
                            frm1.Show();
                            this.Hide();
                        }
                        else { MessageBox.Show("Lütfen girş bilgilerinizi kontrol ediniz"); }
                    }
                    else if ("0" == okuyucu1["yetki"].ToString())
                    {
                        MessageBox.Show("Hoşgeldin Sayın " + okuyucu1["adi"].ToString() + " " + okuyucu1["soyadi"]);
                        Form frm2 = new deposorumlupanel();
                        frm2.Show();
                        this.Hide();
                    }

                else
                   { MessageBox.Show("Lütfen girş bilgilerinizi kontrol ediniz");
                    }
            

                }


                else
                {
                    MessageBox.Show("Lütfen girş bilgilerinizi kontrol ediniz");
                    
                }
                con.Close();


            }
            
        }
    

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        
    }
}
