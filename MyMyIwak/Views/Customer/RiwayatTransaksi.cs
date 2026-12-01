using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using MyMyIwak.Models;

namespace MyMyIwak.Views.Customer
{
    public partial class RiwayatTransaksi : Form
    {
        private readonly CultureInfo id = new CultureInfo("id-ID");

        public RiwayatTransaksi()
        {
            InitializeComponent();
            this.Activated += (s, e) => IsiData();
            IsiData();
        }

        private void IsiData()
        {
            dgvRiwayat.Rows.Clear();
            if (AppServices.Auth.AkunLogin is not Models.Customer cust)
                return;

            var riwayat = AppServices.Transaksi.RiwayatSaya(Role.Customer, cust.Id_akun);
            int no = 1;

            foreach (var t in riwayat)
            {
                var kirim = AppServices.PengirimanRepo.AmbilByTransaksi(t.IdTransaksi);
                string barang = "Pesanan #" + t.IdTransaksi;
                if (t.Detail.Count > 0)
                {
                    var ikan = AppServices.IkanRepo.AmbilById(t.Detail[0].IdIkan);
                    if (ikan != null)
                        barang = ikan.Jenis;
                }

                string status = t.StatusPembayaran
                    == StatusPembayaran.Ditolak
                    ? "Ditolak"
                    : (kirim != null
                        ? kirim.Status.ToString()
                        : t.StatusPembayaran.ToString());

                int idx = dgvRiwayat.Rows.Add(
                    no++,
                    barang,
                    t.Tanggal.ToString("dd/MM/yyyy"),
                    "Rp " + t.TotalPembayaran.ToString("N0", id),
                    status);
                dgvRiwayat.Rows[idx].Tag = t;
            }

            UpdateRingkasan();
        }

        private void UpdateRingkasan()
        {
            int menunggu = 0, dikemas = 0, dikirim = 0, diterima = 0;

            foreach (DataGridViewRow row in dgvRiwayat.Rows)
            {
                string st = Convert.ToString(row.Cells["Status"].Value) ?? "";
                if (st == "Menunggu") menunggu++;
                else if (st == "Dikemas") dikemas++;
                else if (st == "Dikirim") dikirim++;
                else if (st == "Diterima") diterima++;
            }

            label3.Text = menunggu.ToString();
            label5.Text = dikemas.ToString();
            label7.Text = dikirim.ToString();
            label9.Text = diterima.ToString();
        }

        private void dgvRiwayat_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != Status.Index)
                return;

            string? st = e.Value?.ToString();
            if (st == "Dikirim")
                e.CellStyle.ForeColor = Color.Red;
            else if (st == "Diterima")
                e.CellStyle.ForeColor = Color.Green;
        }

        private void dgvRiwayat_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (AppServices.Auth.AkunLogin is not Models.Customer cust)
                return;

            var row = dgvRiwayat.Rows[e.RowIndex];
            var trx = row.Tag as Models.Transaksi;
            if (trx == null) return;

            string barang = Convert.ToString(row.Cells[1].Value) ?? "";
            string status = Convert.ToString(row.Cells["Status"].Value) ?? "";

            if (e.ColumnIndex == konfirmasi.Index)
            {
                if (status != "Dikirim")
                {
                    MessageBox.Show("Konfirmasi hanya bisa saat status Dikirim.");
                    return;
                }

                try
                {
                    AppServices.Pengiriman.KonfirmasiSudahSampai(Role.Customer, cust.Id_akun, trx.IdTransaksi);
                    MessageBox.Show("Pesanan dikonfirmasi diterima!", "Berhasil");
                    IsiData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Gagal");
                }
            }
            else if (e.ColumnIndex == aksi.Index)
            {
                if (status != "Diterima")
                {
                    MessageBox.Show("Komentar hanya bisa setelah pesanan diterima.");
                    return;
                }

                int idIkan = trx.Detail.Count > 0 ? trx.Detail[0].IdIkan : 1;

                using var dlg = new KomentarDialog(barang);
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    try
                    {
                        AppServices.Komentar.TulisKomentar(cust, idIkan, dlg.Isi);
                        MessageBox.Show("Komentar terkirim!", "Berhasil");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "Gagal");
                    }
                }
            }
        }
    }
}