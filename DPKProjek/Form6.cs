using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DPKProjek
{
    public partial class Form6 : Form
    {
        public Form6()
        {
            InitializeComponent();
        }

        private void btnHitung_Click(object sender, EventArgs e)
        {
            DateTime now = DateTime.Now;
            TimeSpan usia = now.Subtract(dateTimePicker1.Value);

            string s = null;
            s += "Tanggal Lahir\t : " + dateTimePicker1.Value.ToShortDateString();
            s += "\nTanggal Sekarang\t : " + now.ToShortDateString();
            s += "\nUmur Anda\t : " + ((int)(usia.TotalDays) / 365).ToString();
            s += " tahun";

            MessageBox.Show(s, "Informasi");
        }

        private void Form6_FormClosed(object sender, FormClosedEventArgs e)
        {

            FormMenu form3 = new FormMenu();
            form3.Show();
        }
    }
}
