using System;
using System.Drawing;
using System.Windows.Forms;
using MyMyIwak.Models;

namespace MyMyIwak.Views.Owner
{
    public partial class FormKelolaAkunAdmin : Form
    {
        public FormKelolaAkunAdmin()
        {
            InitializeComponent();
            Text = "MyIwak - Kelola Akun Admin";
            StartPosition = FormStartPosition.CenterScreen;
            BackgroundImage = Properties.Resources.AkunAdmin;

            dgvAkun.AllowUserToAddRows = false;
            dgvAkun.AllowUserToDeleteRows = false;
            dgvAkun.ReadOnly = true;
            kolomStatusAksi.UseColumnTextForButtonValue = false;

            btnTambahData.Click += btnTambahData_Click;
            dgvAkun.CellContentClick += dgvAkun_CellContentClick;
            dgvAkun.CellFormatting += dgvAkun_CellFormatting;
            MuatData();
        }

        private Models.Owner? AmbilOwner()
        {
            return AppServices.Auth.AkunLogin as Models.Owner;
        }

        private void MuatData()
        {
            dgvAkun.Rows.Clear();
            var owner = AmbilOwner();
            if (owner == null) return;

            var daftar = AppServices.Akun.DaftarAdmin(owner);
            int no = 1;
            foreach (Akun a in daftar)
            {
                int idx = dgvAkun.Rows.Add(
                    no++,
                    a.Nama_lengkap,
                    a.Username,
                    a.No_telepon,
                    a.Is_active ? "Aktif" : "Nonaktif",
                    "Edit",
                    a.Is_active ? "Nonaktifkan" : "Aktifkan");
                dgvAkun.Rows[idx].Tag = a;
            }
            lblTotalAdmin.Text = daftar.Count.ToString();
        }

        private void dgvAkun_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            string kol = dgvAkun.Columns[e.ColumnIndex].Name;
            string val = e.Value?.ToString() ?? "";

            if (kol == "Status")
            {
                e.CellStyle.ForeColor = val == "Aktif"
                    ? Color.SeaGreen
                    : Color.Crimson;
            }
            else if (kol == "StatusAksi")
            {
                e.CellStyle.ForeColor = val == "Aktifkan"
                    ? Color.SeaGreen
                    : Color.Crimson;
            }
        }

        private void btnTambahData_Click(object? sender, EventArgs e)
        {
            var owner = AmbilOwner();
            if (owner == null) return;

            if (TampilkanFormData(null, data =>
                AppServices.Akun.TambahAdmin(
                    owner,
                    data[1], data[0], data[3], data[2], data[4])))
            {
                MuatData();
            }
        }

        private void dgvAkun_CellContentClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            var owner = AmbilOwner();
            var akun = dgvAkun.Rows[e.RowIndex].Tag as Akun;
            if (owner == null || akun == null)
                return;

            string kolom = dgvAkun.Columns[e.ColumnIndex].Name;

            if (kolom == "Edit")
            {
                var awal = new string[]
                {
                    akun.Nama_lengkap,
                    akun.Username,
                    akun.No_telepon,
                    "",
                    akun.Alamat
                };

                if (TampilkanFormData(awal, data =>
                    AppServices.Akun.UbahProfil(akun, data[0], data[2], data[4])))
                {
                    MuatData();
                }
            }
            else if (kolom == "StatusAksi")
            {
                string tanya = akun.Is_active
                    ? "Nonaktifkan akun admin ini?"
                    : "Aktifkan kembali akun admin ini?";

                var hasil = MessageBox.Show(
                    tanya,
                    "Konfirmasi",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (hasil != DialogResult.Yes) return;

                try
                {
                    if (akun.Is_active)
                    {
                        AppServices.Akun.NonaktifkanAkun(owner, akun.Id_akun);
                    }
                    else
                    {
                        AppServices.Akun.AktifkanAkun(owner, akun.Id_akun);
                    }
                    MuatData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Gagal");
                }
            }
        }

        private bool TampilkanFormData(string[]? data, Action<string[]> saatSimpan)
        {
            using var form = new FormTambahAkunAdmin();
            bool modeEdit = data != null;
            form.Text = modeEdit
                ? "Edit Akun Admin"
                : "Tambah Akun Admin";

            if (modeEdit && data != null)
            {
                form.txtNamaLengkap.Text = data[0];
                form.txtUsername.Text = data[1];
                form.txtUsername.ReadOnly = true;
                form.txtTelepon.Text = data[2];
                form.txtPassword.Enabled = false;
                form.txtPassword.PlaceholderText = "(Password tidak diubah)";
                form.txtAlamat.Text = data[4];
            }

            form.btnSimpan.Enabled = true;
            form.btnSimpan.ForeColor = Color.White;
            form.btnSimpan.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(form.txtNamaLengkap.Text) ||
                    string.IsNullOrWhiteSpace(form.txtUsername.Text) ||
                    string.IsNullOrWhiteSpace(form.txtTelepon.Text) ||
                    string.IsNullOrWhiteSpace(form.txtAlamat.Text) ||
                    (!modeEdit && string.IsNullOrWhiteSpace(form.txtPassword.Text)))
                {
                    MessageBox.Show(
                        form,
                        "Isi semua data dengan benar.",
                        "Peringatan");
                    return;
                }

                var hasil = new string[]
                {
                    form.txtNamaLengkap.Text.Trim(),
                    form.txtUsername.Text.Trim(),
                    form.txtTelepon.Text.Trim(),
                    form.txtPassword.Text,
                    form.txtAlamat.Text.Trim()
                };

                try
                {
                    saatSimpan(hasil);
                    form.DialogResult = DialogResult.OK;
                    form.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(form, ex.Message, "Gagal");
                }
            };

            return form.ShowDialog(this) == DialogResult.OK;
        }

        private void label2_Click(object sender, EventArgs e) { }
        private void lblTotalAdmin_Click(object sender, EventArgs e) { }
    }
}