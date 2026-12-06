using System;
using System.Windows.Forms;
using MyMyIwak.Models;
using MyMyIwak.Views.Admin;
using MyMyIwak.Views.Customer;

namespace MyMyIwak.Views
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
            Text = "MyIwak - Login";
            StartPosition = FormStartPosition.CenterScreen;
            AcceptButton = btnLogin;
        }

        private void btnKeluar_Click(object sender, EventArgs e)
        {
            AppServices.GantiHalaman(new FormTampilanAwal());
        }

        private void tbUsername_TextChanged(object sender, EventArgs e) { }

        private void tbPassword_TextChanged(object sender, EventArgs e) { }

        private void FormLogin_Load(object sender, EventArgs e)
        {
            tbPassword.UseSystemPasswordChar = true;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string user = tbUsername.Text.Trim();
            string pass = tbPassword.Text;

            if (user == "" || pass == "")
            {
                MessageBox.Show(
                    "Username dan password wajib diisi.",
                    "Peringatan");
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

                AppServices.GantiHalaman(tujuan);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.InnerException?.Message ?? ex.Message, "Login Gagal");
            }
        }
    }
}