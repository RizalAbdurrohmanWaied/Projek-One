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
    public partial class Register : Form
    {
        public Register()
        {
            InitializeComponent();

            txtNewPassword.PasswordChar = '*';
            txtNewPassword.UseSystemPasswordChar = false;

        }

        private void btnNewRegister_Click(object sender, EventArgs e)
        {
            if (Program.userCount >= Program.usernames.Length)
            {
                MessageBox.Show("Database penuh! Tidak bisa menambah penggunabaru.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); 
                return;
            }
            string username = txtNewUsername.Text;
            string password = txtNewPassword.Text;
            // Cek apakah username sudah ada 
            for (int i = 0; i < Program.userCount; i++)
            {
                if (Program.usernames[i] == username)
                {
                    MessageBox.Show("Username sudah terdaftar!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            // Simpan ke array 
            Program.usernames[Program.userCount] = username;
            Program.passwords[Program.userCount] = password;
            Program.userCount++;
            MessageBox.Show("Registrasi berhasil! Silakan login.", "Sukses",MessageBoxButtons.OK, MessageBoxIcon.Information);
            Login Form1 = new Login();
            Form1.Show();
            this.Hide(); // Tutup form registrasi
        }
    }
}
