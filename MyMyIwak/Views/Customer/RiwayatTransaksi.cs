using System;
using System.Drawing;
using System.Windows.Forms;

namespace MyMyIwak.Views.Customer
{
    public partial class RiwayatTransaksi : Form
    {
        // Nama customer yang sedang login (ganti dengan data login Anda)
        private string namaCustomer = "Customer";

        public RiwayatTransaksi()
        {
            InitializeComponent();
            IsiData();
        }

        private void IsiData()
        {
            // Data contoh, nanti ganti dengan data dari database
            dgvRiwayat.Rows.Clear();
            dgvRiwayat.Rows.Add(1, "Ikan Cupang Biru", "11/12/2025", "Rp 25.000", "Menunggu");
            dgvRiwayat.Rows.Add(2, "Ikan Cupang Hijau", "10/12/2025", "Rp 35.000", "Dikemas");
            dgvRiwayat.Rows.Add(3, "Ikan Cupang Orange", "09/12/2025", "Rp 45.000", "Dikirim");
            dgvRiwayat.Rows.Add(4, "Ikan Cupang Hitam", "05/12/2025", "Rp 25.000", "Diterima");
            dgvRiwayat.Rows.Add(5, "Ikan Cupang Biru", "01/12/2025", "Rp 25.000", "Diterima");

            UpdateRingkasan();
        }

        private void UpdateRingkasan()
        {
            int menunggu = 0, dikemas = 0, dikirim = 0, diterima = 0;

            foreach (DataGridViewRow row in dgvRiwayat.Rows)
            {
                switch (Convert.ToString(row.Cells[4].Value))
                {
                    case "Menunggu": menunggu++; break;
                    case "Dikemas": dikemas++; break;
                    case "Dikirim": dikirim++; break;
                    case "Diterima": diterima++; break;
                }
            }

            label3.Text = menunggu.ToString();
            label5.Text = dikemas.ToString();
            label7.Text = dikirim.ToString();
            label9.Text = diterima.ToString();
        }

        // MENGATUR WARNA STATUS
        private void dgvRiwayat_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != dataGridViewTextBoxColumn5.Index) return;

            string status = e.Value == null ? null : e.Value.ToString();

            if (status == "Dikirim")
                e.CellStyle.ForeColor = Color.Red;
            else if (status == "Diterima")
                e.CellStyle.ForeColor = Color.Green;
        }

        // TOMBOL "BERI KOMENTAR"
        private void dgvRiwayat_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != aksi.Index) return;

            var row = dgvRiwayat.Rows[e.RowIndex];
            string barang = Convert.ToString(row.Cells[1].Value);
            string status = Convert.ToString(row.Cells[4].Value);

            if (status != "Diterima")
            {
                MessageBox.Show("Komentar hanya bisa diberikan setelah pesanan diterima.",
                    "Belum bisa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (row.Tag != null)
            {
                MessageBox.Show("Anda sudah memberi komentar untuk transaksi ini.",
                    "Sudah dikomentari", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var dlg = new KomentarDialog(barang))
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    PenyimpanKomentar.Daftar.Add(new DataKomentar { Nama = namaCustomer, Isi = dlg.Isi });
                    row.Tag = dlg.Isi; // tandai sudah dikomentari

                    // TODO: simpan juga ke database

                    MessageBox.Show("Terima kasih, komentar Anda terkirim.");
                }
            }
        }
    }
}