using System;
using System.Windows.Forms;

namespace MyMyIwak.Views
{
    public partial class FormDaftar : Form
    {
        public FormDaftar()
        {
            InitializeComponent();
            Text = "MyIwak - Daftar Akun";
            StartPosition = FormStartPosition.CenterScreen;
            AcceptButton = btnDaftar;

            tbNama.TabIndex = 0;
            tbUsername.TabIndex = 1;
            tbNoTelepon.TabIndex = 2;
            tbAlamat.TabIndex = 3;
            tbPassword.TabIndex = 4;
            tbKonfirmasiPassword.TabIndex = 5;
            btnDaftar.TabIndex = 6;
            btnKeluar.TabIndex = 7;

            tbPassword.UseSystemPasswordChar = true;
            tbKonfirmasiPassword.UseSystemPasswordChar = true;
        }

        private void btnKeluar_Click(object sender, EventArgs e)
        {
            AppServices.GantiHalaman(new FormTampilanAwal());
        }

        private void tbNama_TextChanged(object sender, EventArgs e) { }
        private void tbUsername_TextChanged(object sender, EventArgs e) { }
        private void tbNoTelepon_TextChanged(object sender, EventArgs e) { }
        private void tbAlamat_TextChanged(object sender, EventArgs e) { }
        private void tbPassword_TextChanged(object sender, EventArgs e) { }
        private void tbKonfirmasiPassword_TextChanged(object sender, EventArgs e) { }

        private void btnDatar_Click(object sender, EventArgs e)
        {
            string nama = tbNama.Text.Trim();
            string user = tbUsername.Text.Trim();
            string telp = tbNoTelepon.Text.Trim();
            string alamat = tbAlamat.Text.Trim();
            string pass = tbPassword.Text;
            string konf = tbKonfirmasiPassword.Text;

            if (nama == "" || user == "" || telp == ""
                || alamat == "" || pass == "")
            {
                MessageBox.Show(
                    "Semua data wajib diisi.",
                    "Peringatan");
                return;
            }

            if (telp.Length < 9)
            {
                MessageBox.Show(
                    "No. Telepon minimal 9 digit.",
                    "Peringatan");
                tbNoTelepon.Focus();
                return;
            }
            for (int i = 0; i < telp.Length; i++)
            {
                char c = telp[i];
                if (!char.IsDigit(c) && !(i == 0 && c == '+'))
                {
                    MessageBox.Show(
                        "No. Telepon hanya boleh angka.",
                        "Peringatan");
                    tbNoTelepon.Focus();
                    return;
                }
            }

            if (pass.Length < 6)
            {
                MessageBox.Show(
                    "Password minimal 6 karakter.",
                    "Peringatan");
                tbPassword.Focus();
                return;
            }

            if (pass != konf)
            {
                MessageBox.Show(
                    "Konfirmasi password tidak sama.",
                    "Peringatan");
                return;
            }

            try
            {
                AppServices.Auth.Register(
                    user, nama, pass, telp, alamat);
                MessageBox.Show(
                    "Pendaftaran berhasil! Silakan login.",
                    "Berhasil");
                AppServices.GantiHalaman(new FormLogin());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Daftar Gagal");
            }
        }
    }
}