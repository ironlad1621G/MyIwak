using System;
using System.Drawing;
using System.Windows.Forms;

namespace MyMyIwak.Views.Owner
{
    public partial class FormKelolaAkunAdmin : Form
    {
        public FormKelolaAkunAdmin()
        {
            InitializeComponent();

            IsiDataAwal();
            PerbaruiTotal();

            btnTambahData.Click += btnTambahData_Click;
            dgvAkun.CellContentClick += dgvAkun_CellContentClick;
        }

        // DATA AWAL
        private void IsiDataAwal()
        {
            TambahBaris("Budi Santoso", "budis", "081234567890", true);
            TambahBaris("Siti Rahayu", "sitir", "081234567891", true);
            TambahBaris("Ahmad Fauzi", "ahmadf", "081234567892", false);
        }

        private void TambahBaris(string nama, string username, string telepon, bool aktif)
        {
            int nomor = dgvAkun.Rows.Count + 1;

            dgvAkun.Rows.Add(
                nomor,
                nama,
                username,
                telepon,
                aktif ? "Aktif" : "Nonaktif",
                "Edit",
                aktif ? "Nonaktifkan" : "Aktifkan"
            );
        }

        private void PerbaruiTotal()
        {
            lblTotalAdmin.Text = dgvAkun.Rows.Count.ToString();
        }

        // BUTTON TAMBAH
        private void btnTambahData_Click(object sender, EventArgs e)
        {
            string[] data = TampilkanFormData();

            if (data != null)
            {
                TambahBaris(data[0], data[1], data[2], true);
                PerbaruiTotal();
            }
        }

        // EDIT DAN AKTIF / NONAKTIF
        private void dgvAkun_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            string kolom = dgvAkun.Columns[e.ColumnIndex].Name;
            DataGridViewRow baris = dgvAkun.Rows[e.RowIndex];

            if (kolom == "Edit")
            {
                string[] data = TampilkanFormData(new string[]
                {
                    baris.Cells["NamaLengkap"].Value.ToString(),
                    baris.Cells["Username"].Value.ToString(),
                    baris.Cells["NoTelepon"].Value.ToString()
                });

                if (data != null)
                {
                    baris.Cells["NamaLengkap"].Value = data[0];
                    baris.Cells["Username"].Value = data[1];
                    baris.Cells["NoTelepon"].Value = data[2];
                }
            }
            else if (kolom == "StatusAksi")
            {
                bool aktif = baris.Cells["Status"].Value.ToString() == "Aktif";

                string pertanyaan = aktif
                    ? "Yakin ingin menonaktifkan akun ini?"
                    : "Yakin ingin mengaktifkan akun ini?";

                DialogResult hasil = MessageBox.Show(
                    pertanyaan,
                    "Konfirmasi",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (hasil == DialogResult.Yes)
                {
                    bool aktifBaru = !aktif;
                    baris.Cells["Status"].Value = aktifBaru ? "Aktif" : "Nonaktif";
                    baris.Cells["StatusAksi"].Value = aktifBaru ? "Nonaktifkan" : "Aktifkan";
                }
            }
        }

        // FORM TAMBAH DAN EDIT
        private string[] TampilkanFormData(string[] data = null)
        {
            using var form = new FormTambahAkunAdmin();
            form.Text = data == null ? "Tambah Akun Admin" : "Edit Akun Admin";
            TextBox[] input = { form.txtNamaLengkap, form.txtUsername, form.txtTelepon };
            if (data != null)
                for (int i = 0; i < input.Length; i++)
                    input[i].Text = data[i];

            Button simpan = form.btnSimpan;
            simpan.Enabled = true;

            simpan.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(input[0].Text) ||
                    string.IsNullOrWhiteSpace(input[1].Text) ||
                    string.IsNullOrWhiteSpace(input[2].Text))
                {
                    MessageBox.Show(
                        "Isi semua data dengan benar.",
                        "Peringatan",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                form.DialogResult = DialogResult.OK;
                form.Close();
            };

            if (form.ShowDialog(this) == DialogResult.OK)
            {
                return new string[]
                {
                    input[0].Text.Trim(),
                    input[1].Text.Trim(),
                    input[2].Text.Trim()
                };
            }

            return null;
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void lblTotalAdmin_Click(object sender, EventArgs e)
        {
        }
    }
}
