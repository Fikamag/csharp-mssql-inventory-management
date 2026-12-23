using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class anamenu1 : Form
    {
        public anamenu1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form musteribilgi = new müsteribilgisi();
            musteribilgi.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form deposorumlu = new deposorumlubilgisi();
            deposorumlu.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form toptancibilgisi = new toptancibilgisi();
            toptancibilgisi.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form urunbilgi = new urunbilgisi();
            urunbilgi.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Form kategoriekle = new kategoriekle();
            kategoriekle.Show();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Form cinsekle = new cinsekle();
            cinsekle.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Form personelbilgi = new personelbilgi();
            personelbilgi.Show();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            Form gorevbilgi = new gorevbilgi();
            gorevbilgi.Show();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            Form satislarigoruntule = new satislarigoruntule();
            satislarigoruntule.Show();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            Form siparisekle = new siparisekle();
            siparisekle.Show();
        }

        private void button11_Click(object sender, EventArgs e)
        {

        }

        private void button12_Click(object sender, EventArgs e)
        {
            Form kullaniciekle = new kullaniciekle();
            kullaniciekle.Show();
        }

        private void button13_Click(object sender, EventArgs e)
        {
            Form gelirgider = new gelirgider();
            gelirgider.Show();
        }

        private void button14_Click(object sender, EventArgs e)
        {

        }

        private void button15_Click(object sender, EventArgs e)
        {

        }

        private void button16_Click(object sender, EventArgs e)
        {
            Form goruntule = new odemelerigoruntule();
            goruntule.Show();
        }

        private void button17_Click(object sender, EventArgs e)
        {
            Form odemeyap = new odemeyap();
            odemeyap.Show();
        }

        private void button18_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
