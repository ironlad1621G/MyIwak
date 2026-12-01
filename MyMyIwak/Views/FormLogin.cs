using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using MyMyIwak.Models;
using MyMyIwak.Views.Admin;
using MyMyIwak.Views.Customer;
using MyMyIwak.Views.Owner;

namespace MyMyIwak.Views
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        private void PindahHalaman(Form formTujuan)
        {
            using (formTujuan)
            {
                formTujuan.ShowDialog(this);
            }
        }
        private void btnKeluar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void tbUsername_TextChanged(object sender, EventArgs e)
        {

        }

        private void tbPassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void FormLogin_Load(
            object sender, EventArgs e)
        {
            tbPassword.UseSystemPasswordChar =
            true;
        }
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string user = tbUsername.Text.Trim();
            string pass = tbPassword.Text;

            if (user == "" || pass == "")
            {
                MessageBox.Show("Username dan password wajib diisi.", "Peringatan");
                return;
            }

            try
            {
                Akun akun = AppServices.Auth.Login(user, pass);

                Form tujuan;
                if (akun.Role == Role.Owner)
                    tujuan = new FormDashboardOwner();
                else if (akun.Role == Role.Admin)
                    tujuan = new DashboardAdmin();
                else
                    tujuan = new dashboardcustomer();

                this.Hide();
                using (tujuan)
                {
                    tujuan.ShowDialog(this);
                }

                if (AppServices.Auth.SudahLogin)
                    AppServices.Auth.Logout();

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Login Gagal");
            }
        }
    }
}
