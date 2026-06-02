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
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();

            txtPassword.PasswordChar = '*';
            txtPassword.UseSystemPasswordChar = false;

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;
   
            for (int i = 0; i < Program.userCount; i++)
            {
                if (Program.usernames[i] == username && Program.passwords[i] == password)
                {
                    FormMenu form3 = new FormMenu();
                    form3.Show();
                    this.Hide();
                    return;
                }
            }
            MessageBox.Show("Login Gagal! Username atau password salah.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            Register Form2 = new Register();
            Form2.Show();
            this.Hide();
        }
    }
}
