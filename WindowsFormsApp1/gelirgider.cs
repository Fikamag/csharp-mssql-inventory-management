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
    public partial class gelirgider : Form
    {
        public gelirgider()
        {
            InitializeComponent();
        }
        SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=StokTakip;Integrated Security=True");
        DataTable table = new DataTable();
        DataTable table1 = new DataTable();
        public void toplamal()
        {
            
            decimal gelir = 0;
            

                if (dataGridView1.RowCount >= 1)
                {


                    for (int index = 0; index <= dataGridView1.RowCount - 1; ++index)
                    {
                       gelir += Convert.ToDecimal(dataGridView1.Rows[index].Cells[1].Value);
                    }


                };
            label6.Text = "_______Toplam Gelir________" + gelir.ToString() + "_____ + ";
            
                decimal gider = 0;
                

                    if (dataGridView2.RowCount >= 1)
                    {


                        for (int index = 0; index <= dataGridView2.RowCount - 1; ++index)
                        {
                            gider += Convert.ToDecimal(dataGridView2.Rows[index].Cells[1].Value);
                        }


                    };

            label7.Text = "_______Toplam Gider________" + gider.ToString() + "_____ - ";

            label8.Text = "NET PARA MİKTARI    " + (gelir - gider).ToString();

            }
        public void griddoldur()
        {
            SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=StokTakip;Integrated Security=True");
            SqlDataAdapter da = new SqlDataAdapter("Select gelirturu as [GELİR TÜRÜ],gelir as [GELİR MİKTARI],tarih as TARİH From gelir", con);
            DataSet ds = new DataSet();
            table = new DataTable();
            con.Open();
            da.Fill(table);
            dataGridView1.DataSource = table;
            con.Close();
        }
        public void griddoldur1()
        {
            SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=StokTakip;Integrated Security=True");
            SqlDataAdapter da = new SqlDataAdapter("Select giderturu as [GİDER TÜRÜ],gider as [GİDER MİKTARI],tarih as TARİH From gider", con);
            DataSet ds = new DataSet();
            table1 = new DataTable();
            con.Open();
            da.Fill(table1);
            dataGridView2.DataSource = table1;
            con.Close();
        }

        private void gelirgider_Load(object datagridview1, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=StokTakip;Integrated Security=True");
            con.Open();
            SqlCommand cmd = new SqlCommand("Select gelirturu From gelir group by (gelirturu)");
            cmd.Connection = con;
            SqlDataReader oku = cmd.ExecuteReader();
            while (oku.Read())
            {
                comboBox1.Items.Add(oku["gelirturu"].ToString());
                

            }
            comboBox1.Items.Add("Hepsi");
            con.Close();
            oku.Close();
            
            con.Open();
            SqlCommand cmd1 = new SqlCommand("Select giderturu From gider group by(giderturu)");
            cmd1.Connection = con;
            SqlDataReader oku1 = cmd1.ExecuteReader();
            while (oku1.Read())
            {
                comboBox2.Items.Add(oku1["giderturu"].ToString());


            }
            comboBox2.Items.Add("Hepsi");
            con.Close();
            oku.Close();
            griddoldur();
            griddoldur1();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DataView dv = table.DefaultView;
            DataView dv1 = table1.DefaultView;
            dv.RowFilter = string.Format("[TARİH] >= '{0}' AND [TARİH] <= '{1}'", dateTimePicker1.Value, dateTimePicker2.Value);
            dv1.RowFilter = string.Format("[TARİH] >= '{0}' AND [TARİH] <= '{1}'", dateTimePicker1.Value, dateTimePicker2.Value);
            dataGridView1.DataSource = dv;
            dataGridView2.DataSource = dv1;
            toplamal();
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=StokTakip;Integrated Security=True");
            SqlDataAdapter da = new SqlDataAdapter("Select giderturu as [GİDER TÜRÜ],gider as [GİDER MİKTARI],tarih as TARİH From gider  where giderturu = '" + comboBox2.Text + "'", con);
            DataSet ds = new DataSet();
            table1 = new DataTable();
            con.Open();
            da.Fill(table1);
            dataGridView2.DataSource = table1;
            con.Close();
            if(comboBox2.Text == "Hepsi")
            {
                griddoldur1();
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=StokTakip;Integrated Security=True");
            SqlDataAdapter da = new SqlDataAdapter("Select gelirturu as [GELİR TÜRÜ],gelir as [GELİR MİKTARI],tarih as TARİH From gelir where gelirturu like '" + comboBox1.Text +"%'", con);
            DataSet ds = new DataSet();
            table = new DataTable();
            con.Open();
            da.Fill(ds,"gelir");
            dataGridView1.DataSource = ds.Tables["gelir"];
            con.Close();
            if (comboBox1.Text == "Hepsi")
            {
                griddoldur();
            }
        }
    }

    }

