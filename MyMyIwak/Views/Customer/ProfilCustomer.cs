using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MyMyIwak.Views.Customer
{
    public partial class ProfilCustomer : Form
    {
        // Hasil setelah profil disimpan (bisa dibaca form pemanggil)
        public string NamaBaru { get; private set; } = "";
        public string EmailBaru { get; private set; } = "";
        public string HpBaru { get; private set; } = "";
        public string AlamatBaru { get; private set; } = "";

        // Dibutuhkan agar Designer bisa membuka form ini
        public ProfilCustomer()
        {
            InitializeComponent();
        }

        public ProfilCustomer(string nama, string email, string hp, string alamat) : this()
        {
            txtPNama.Text = nama;
            txtPEmail.Text = email;
            txtPHp.Text = hp;
            txtPAlamat.Text = alamat;
        }

        // ===== TAB UBAH PROFIL =====
        private void btnSimpanProfil_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPNama.Text))
            {
                MessageBox.Show("Nama tidak boleh kosong.");
                txtPNama.Focus();
                return;
            }

            string email = txtPEmail.Text.Trim();
            if (email.Length == 0 || !email.Contains("@") || !email.Contains("."))
            {
                MessageBox.Show("Format email tidak valid.");
                txtPEmail.Focus();
                return;
            }

            string hp = txtPHp.Text.Trim();
            if (hp.Length < 9)
            {
                MessageBox.Show("No. HP minimal 9 digit.");
                txtPHp.Focus();
                return;
            }
            foreach (char c in hp)
            {
                if (!char.IsDigit(c) && c != '+')
                {
                    MessageBox.Show("No. HP hanya boleh berisi angka.");
                    txtPHp.Focus();
                    return;
                }
            }

            if (string.IsNullOrWhiteSpace(txtPAlamat.Text))
            {
                MessageBox.Show("Alamat tidak boleh kosong.");
                txtPAlamat.Focus();
                return;
            }

            // TODO: UPDATE data customer di database
            var akun = AppServices.Auth.AkunLogin;
            if (akun != null)
            {
                AppServices.Akun.UbahProfil(
                    akun, 
                    txtPNama.Text.Trim(),
                    hp,
                    txtPAlamat.Text.Trim());

            }

            NamaBaru = txtPNama.Text.Trim();
            EmailBaru = email;
            HpBaru = hp;
            AlamatBaru = txtPAlamat.Text.Trim();

            MessageBox.Show("Profil berhasil diperbarui.", "Berhasil",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            Close();
        }

        // ===== TAB GANTI PASSWORD =====
        private void chkLihat_CheckedChanged(object sender, EventArgs e)
        {
            bool tampil = chkLihat.Checked;
            txtLama.UseSystemPasswordChar = !tampil;
            txtBaru.UseSystemPasswordChar = !tampil;
            txtKonf.UseSystemPasswordChar = !tampil;
        }

        private bool PasswordLamaBenar(string passwordLama)
        {
            // TODO: bandingkan dengan password di database (sebaiknya hash).
            // Sementara selalu true supaya bisa dicoba.
            return true;
        }

        private void btnGanti_Click(object sender, EventArgs e)
        {
            if (txtLama.Text.Length == 0)
            {
                MessageBox.Show("Masukkan password lama.");
                txtLama.Focus();
                return;
            }
            if (!PasswordLamaBenar(txtLama.Text))
            {
                MessageBox.Show("Password lama salah.");
                txtLama.Focus();
                return;
            }
            if (txtBaru.Text.Length < 6)
            {
                MessageBox.Show("Password baru minimal 6 karakter.");
                txtBaru.Focus();
                return;
            }
            if (txtBaru.Text == txtLama.Text)
            {
                MessageBox.Show("Password baru harus berbeda dari password lama.");
                txtBaru.Focus();
                return;
            }
            if (txtBaru.Text != txtKonf.Text)
            {
                MessageBox.Show("Konfirmasi password tidak sama.");
                txtKonf.Focus();
                return;
            }

            // TODO: UPDATE password di database (simpan dalam bentuk hash)

            var akun = AppServices.Auth.AkunLogin;
            if (akun == null) return;

            try
            {
                AppServices.Akun.GantiPassword(akun, txtLama.Text, txtBaru.Text);
                txtLama.Clear();
                txtBaru.Clear();
                txtKonf.Clear();
                MessageBox.Show("Password berhasil diganti.", "Berhasil");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Gagal");
            }
        }
    }
}