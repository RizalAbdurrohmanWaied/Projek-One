using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace DPKProjek
{
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
        }
        private void Form5_Load(object sender, EventArgs e)
        {
            mtbNIP.Mask = "LLL-000";
            mtbNama.Mask = "??????????????????????????????";
            mtbTglLahir.Mask = "00/00/0000";
            mtbJenisKelamin.Mask = "&";
            mtbTinggiBadan.Mask = "000";
            mtbNoTelp.Mask = "(999) 000-0000";
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            string s = null;
            s += "NIP\t\t: " + mtbNIP.Text;
            s += "\nNama\t\t: " + mtbNama.Text;
            s += "\nTgl. Lahir\t: " + mtbTglLahir.Text;
            s += "\nJenis Kelamin\t: " + mtbJenisKelamin.Text;
            s += "\nTinggi Badan\t: " + mtbTinggiBadan.Text;
            s += "\nNo. Telp\t: " + mtbNoTelp.Text;

            MessageBox.Show(s, "Informasi");
        }

        private void Form5_FormClosed(object sender, FormClosedEventArgs e)
        {
            FormMenu form3 = new FormMenu();
            form3.Show();
        }
    }
}
