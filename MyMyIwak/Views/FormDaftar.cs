using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MyMyIwak.Views
{
    public partial class FormDaftar : Form
    {
        public FormDaftar()
        {
            InitializeComponent();
            tbPassword.UseSystemPasswordChar = true;
            tbKonfirmasiPassword
                .UseSystemPasswordChar = true;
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

        private void tbNama_TextChanged(object sender, EventArgs e)
        {

        }

        private void tbUsername_TextChanged(object sender, EventArgs e)
        {

        }

        private void tbNoTelepon_TextChanged(object sender, EventArgs e)
        {

        }

        private void tbAlamat_TextChanged(object sender, EventArgs e)
        {

        }

        private void tbPassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void tbKonfirmasiPassword_TextChanged(object sender, EventArgs e)
        {

        }
        private void btnDatar_Click(object sender, EventArgs e)
        {
            string nama = tbNama.Text.Trim();
            string user = tbUsername.Text.Trim();
            string telp = tbNoTelepon.Text.Trim();
            string alamat = tbAlamat.Text.Trim();
            string pass = tbPassword.Text;
            string konf = tbKonfirmasiPassword.Text;

            if (nama == "" || user == "" || telp == "" || alamat == "" || pass == "")
            {
                MessageBox.Show("Semua data wajib diisi.", "Peringatan");
                return;
            }

            if (pass != konf)
            {
                MessageBox.Show("Konfirmasi password tidak sama.", "Peringatan");
                return;
            }

            try
            {
                AppServices.Auth.Register(user, nama, pass, telp, alamat);

                MessageBox.Show("Pendaftaran berhasil! Silakan login.", "Berhasil");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Daftar Gagal");
            }
        }
    }
}
