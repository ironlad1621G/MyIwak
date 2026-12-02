using System;
using System.Drawing;
using System.Windows.Forms;

namespace MyMyIwak.Views.Customer
{
    public partial class ProfilSaya : Form
    {
        public ProfilSaya()
        {
            InitializeComponent();
            Text = "MyIwak - Profil Saya";
            StartPosition = FormStartPosition.CenterScreen;

            btnUbah.ForeColor = Color.White;
            btnUbah.FlatStyle = FlatStyle.Flat;
            btnUbah.FlatAppearance.BorderSize = 0;

            Activated += (s, e) => MuatProfil();
            MuatProfil();
        }

        private void MuatProfil()
        {
            var akun = AppServices.Auth.AkunLogin;
            if (akun == null) return;

            TampilkanProfil(
                akun.Nama_lengkap,
                akun.Username,
                akun.No_telepon,
                akun.Alamat);
        }

        public void TampilkanProfil(
            string namaLengkap,
            string username,
            string noTelepon,
            string alamat)
        {
            lblNamaLengkap.Text = namaLengkap;
            lblUsername.Text = username;
            lblNoTelepon.Text = noTelepon;
            lblAlamat.Text = alamat;
        }

        private void btnUbah_Click(object sender, EventArgs e)
        {
            var akun = AppServices.Auth.AkunLogin;
            if (akun == null) return;

            using var dlg = new ProfilCustomer(
                akun.Nama_lengkap,
                akun.Username,
                akun.No_telepon,
                akun.Alamat);

            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                MuatProfil();
            }
        }

        private void label5_Click(object sender, EventArgs e) { }
        private void lblNamaLengkap_Click(object sender, EventArgs e) { }
        private void lblUsername_Click(object sender, EventArgs e) { }
        private void lblNoTelepon_Click(object sender, EventArgs e) { }
        private void lblAlamat_Click(object sender, EventArgs e) { }
        private void label5_Click_1(object sender, EventArgs e) { }
    }
}