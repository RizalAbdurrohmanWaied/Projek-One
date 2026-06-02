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
    public partial class FormMenu : Form
    {
        public FormMenu()
        {
            InitializeComponent();
        }

        private void btnApk1_Click(object sender, EventArgs e)
        {
            // membuat object dari kelas Form4 
            Form3 form3 = new Form3();
            // menampilkan form4 
            form3.Show();
            // menyembunyikan form3 
            this.Hide();
        }

        private void btnApk2_Click(object sender, EventArgs e)
        {
            // membuat object dari kelas Form5 
            Form5 form5 = new Form5();
            // menampilkan form5 
            form5.Show();
            // menyembunyikan form3 
            this.Hide();
        }

        private void btnApk3_Click(object sender, EventArgs e)
        {
            // membuat object dari kelas Form6 
            Form6 form6 = new Form6();
            // menampilkan form6 
            form6.Show();
            // menyembunyikan form3 
            this.Hide();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }
    }
}
