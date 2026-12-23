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
    public partial class kullaniciekle : Form
    {
        public kullaniciekle()
        {
            InitializeComponent();
        }
        SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=StokTakip;Integrated Security=True");
        public void griddoldur()
        {
            SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=StokTakip;Integrated Security=True");
            SqlDataAdapter da = new SqlDataAdapter("Select kullaniciadi as [KULLANICI ADI],sifre AS ŞİFRE,adi AS ADI,soyadi AS SOYADI,yetki AS YETKİ From panel", con);
            DataSet ds = new DataSet();
            con.Open();
            da.Fill(ds, "panel");
            dataGridView1.DataSource = ds.Tables["panel"];
            con.Close();
        }
        private void kullaniciekle_Load(object sender, EventArgs e)
        {
            griddoldur();
        }
        private void textBox5_TextChanged(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=StokTakip;Integrated Security=True");
            SqlDataAdapter da = new SqlDataAdapter("Select * From panel where adi like '" + textBox5.Text + "%'", con);

            DataSet ds = new DataSet();
            con.Open();
            da.Fill(ds, "panel");
            dataGridView1.DataSource = ds.Tables["panel"];
            con.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand();
            con.Open();
            cmd.Connection = con;
            cmd.CommandText = "insert into panel (kullaniciadi,sifre,adi,soyadi,yetki) values ('" + textBox1.Text + "','" + textBox2.Text + "','" + textBox3.Text + "','" + textBox4.Text + "','" + comboBox1.Text + "')";
            cmd.ExecuteNonQuery();
            con.Close();
            griddoldur();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand();
            con.Open();
            cmd.Connection = con;
            cmd.CommandText = "delete from panel where kullaniciadi='" + textBox1.Text + "' AND sifre = '" + textBox2.Text + "'";
            cmd.ExecuteNonQuery();
            con.Close();
            griddoldur();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand();
            con.Open();
            cmd.Connection = con;
            cmd.CommandText = "update panel set yetki='" + comboBox1.Text + "',adi='" + textBox3.Text + "',soyadi='" + textBox4.Text + "',sifre='" + textBox2.Text + "' where kullaniciadi='" + textBox1.Text + "'";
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
            comboBox1.Text = dataGridView1.CurrentRow.Cells[4].Value.ToString();
            
        }
    }
}
