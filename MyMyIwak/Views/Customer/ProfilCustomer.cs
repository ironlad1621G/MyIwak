using System;
using System.Drawing;
using System.Windows.Forms;

namespace MyMyIwak.Views.Customer
{
    public partial class ProfilCustomer : Form
    {
        public string NamaBaru { get; private set; } = "";
        public string EmailBaru { get; private set; } = "";
        public string HpBaru { get; private set; } = "";
        public string AlamatBaru { get; private set; } = "";

        public ProfilCustomer()
        {
            InitializeComponent();
            ShowInTaskbar = false;
            lblPEmail.Text = "Username (Tidak dapat diubah)";
            txtPEmail.ReadOnly = true;
            txtPEmail.BackColor = Color.FromArgb(242, 244, 247);
        }

        public ProfilCustomer(
            string nama,
            string username,
            string hp,
            string alamat) : this()
        {
            txtPNama.Text = nama;
            txtPEmail.Text = username;
            txtPHp.Text = hp;
            txtPAlamat.Text = alamat;
        }

        private void btnSimpanProfil_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPNama.Text))
            {
                MessageBox.Show("Nama tidak boleh kosong.");
                txtPNama.Focus();
                return;
            }

            string hp = txtPHp.Text.Trim();
            if (hp.Length < 9)
            {
                MessageBox.Show("No. HP minimal 9 digit.");
                txtPHp.Focus();
                return;
            }
            for (int i = 0; i < hp.Length; i++)
            {
                char c = hp[i];
                if (!char.IsDigit(c) && !(i == 0 && c == '+'))
                {
                    MessageBox.Show("No. HP hanya boleh angka.");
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

            var akun = AppServices.Auth.AkunLogin;
            if (akun == null) return;

            try
            {
                AppServices.Akun.UbahProfil(
                    akun,
                    txtPNama.Text.Trim(),
                    hp,
                    txtPAlamat.Text.Trim());

                NamaBaru = txtPNama.Text.Trim();
                EmailBaru = txtPEmail.Text.Trim();
                HpBaru = hp;
                AlamatBaru = txtPAlamat.Text.Trim();

                MessageBox.Show(
                    "Profil berhasil diperbarui.",
                    "Berhasil",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Gagal");
            }
        }

        private void chkLihat_CheckedChanged(object sender, EventArgs e)
        {
            bool tampil = chkLihat.Checked;
            txtLama.UseSystemPasswordChar = !tampil;
            txtBaru.UseSystemPasswordChar = !tampil;
            txtKonf.UseSystemPasswordChar = !tampil;
        }

        private bool PasswordLamaBenar(string passwordLama)
        {
            var akun = AppServices.Auth.AkunLogin;
            return akun != null && akun.CekPassword(passwordLama);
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
                MessageBox.Show("Password baru harus berbeda.");
                txtBaru.Focus();
                return;
            }
            if (txtBaru.Text != txtKonf.Text)
            {
                MessageBox.Show("Konfirmasi password tidak sama.");
                txtKonf.Focus();
                return;
            }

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