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
    public partial class deposorumlupanel : Form
    {
        public deposorumlupanel()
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
            Form satis = new satis();
            satis.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form satislarigoruntule = new satislarigoruntule();
            satislarigoruntule.Show();
        }
    }
}
