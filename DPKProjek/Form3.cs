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
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        } 
        private enum JenisOperasi { tambah, kurang, kali, bagi };

        private double Hitung(JenisOperasi op)
        {
            double a, b;
            double c = 0;

            // Supaya tidak error kalau kosong atau huruf
            bool cekA = double.TryParse(txtBilangan1.Text, out a);
            bool cekB = double.TryParse(txtBilangan2.Text, out b);

            if (!cekA || !cekB)
            {
                MessageBox.Show("Input harus berupa angka dan tidak boleh kosong!", "Peringatan");
                return 0;
            }

            // bagian menghitung
            switch (op)
            {
                case JenisOperasi.tambah: c = a + b; break;
                case JenisOperasi.kurang: c = a - b; break;
                case JenisOperasi.kali: c = a * b; break;
                case JenisOperasi.bagi:
                    if (a == 0 && b == 0)
                    {
                        MessageBox.Show("hasil nya tak tentu atau indeterminate form");
                    }
                    else if (a == 0)
                    {
                        MessageBox.Show("Tidak bisa membagi dengan nol!");
                    }
                    else if (b == 0)
                    {
                        MessageBox.Show("Tidak bisa membagi dengan nol!");
                    }
                    else
                    {
                        c = a / b;
                    }
                    break;
            }
            return c;
        }

        /* sebelum nya seperi ini 
        private double Hitung(JenisOperasi op)
        {
            double a = Double.Parse(txtBilangan1.Text);
            double b = Double.Parse(txtBilangan2.Text);
            double c = 0;
            switch (op)
            {
                case JenisOperasi.tambah: c = a + b; break;
                case JenisOperasi.kurang: c = a - b; break;
                case JenisOperasi.kali: c = a * b; break;
                case JenisOperasi.bagi: c = a / b; break;
            }
            return c;
        }
        */

        private void btnTambah_Click(object sender, EventArgs e)
        {
            txtHasil.Text = Hitung(JenisOperasi.tambah).ToString();
        }

        private void btnKurang_Click(object sender, EventArgs e)
        {
            txtHasil.Text = Hitung(JenisOperasi.kurang).ToString();
        }

        private void btnKali_Click(object sender, EventArgs e)
        {
            txtHasil.Text = Hitung(JenisOperasi.kali).ToString();
        }

        private void btnBagi_Click(object sender, EventArgs e)
        {
            txtHasil.Text = Hitung(JenisOperasi.bagi).ToString();   
        }
        private void From_FormClosed(object sender, FormClosedEventArgs e)
        {
            FormMenu form3 = new FormMenu();
            form3.Show();
        }
    }
}
