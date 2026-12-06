using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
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
            Text = "MyIwak - Riwayat Transaksi";
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(245, 247, 250);
            dgvRiwayat.AllowUserToDeleteRows = false;

            foreach (var p in new[] { panel1, panel2, panel3, panel4 })
            {
                p.BackColor = Color.White;
                p.BorderStyle = BorderStyle.FixedSingle;
            }

            konfirmasi.UseColumnTextForButtonValue = false;
            aksi.UseColumnTextForButtonValue = false;

            IsiData();
        }

        private void IsiData()
        {
            dgvRiwayat.Rows.Clear();
            if (AppServices.Auth.AkunLogin is not Models.Customer cust) return;

            var riwayat = AppServices.Transaksi.RiwayatSaya(
                Role.Customer,
                cust.Id_akun);
            var ikanCache = AppServices.Ikan.Katalog()
                .ToDictionary(i => i.Id_ikan, i => (Ikan?)i);
            int no = 1;

            foreach (var t in riwayat)
            {
                var kirim = AppServices.PengirimanRepo.AmbilByTransaksi(t.IdTransaksi);

                string barang;
                if (t.Detail.Count > 0)
                {
                    var listNama = t.Detail.Select(d =>
                    {
                        if (!ikanCache.TryGetValue(d.IdIkan, out var ik))
                        {
                            ik = AppServices.IkanRepo.AmbilById(d.IdIkan);
                            ikanCache[d.IdIkan] = ik;
                        }
                        string nm = ik?.Jenis ?? "Ikan";
                        return nm + " (x" + d.Jumlah + ")";
                    });
                    barang = string.Join(", ", listNama);
                }
                else
                {
                    barang = "Pesanan #" + t.IdTransaksi;
                }

                string status;
                if (t.StatusPembayaran == StatusPembayaran.Ditolak)
                {
                    status = "Ditolak";
                }
                else if (t.StatusPembayaran == StatusPembayaran.Menunggu)
                {
                    status = "Menunggu Validasi";
                }
                else if (kirim != null && kirim.Status == StatusPengiriman.Menunggu)
                {
                    status = "Menunggu Dikemas";
                }
                else if (kirim != null)
                {
                    status = kirim.Status.ToString();
                }
                else
                {
                    status = t.StatusPembayaran.ToString();
                }

                string teksKonf = status == "Dikirim"
                    ? "Konfirmasi Diterima"
                    : "-";
                string teksAksi = status != "Diterima"
                    ? "-"
                    : t.SudahUlas
                        ? "Sudah Diulas"
                        : "Beri Komentar";

                int idx = dgvRiwayat.Rows.Add(
                    no++,
                    barang,
                    t.Tanggal.ToString("dd/MM/yyyy"),
                    "Rp " + t.TotalPembayaran.ToString("N0", id),
                    status,
                    teksKonf,
                    teksAksi);
                dgvRiwayat.Rows[idx].Tag = t;
            }

            UpdateRingkasan();
        }

        private void UpdateRingkasan()
        {
            int tunggu = 0, kemas = 0;
            int kirim = 0, terima = 0;

            foreach (DataGridViewRow row in dgvRiwayat.Rows)
            {
                string st = Convert.ToString(row.Cells["Status"].Value) ?? "";
                if (st.StartsWith("Menunggu")) tunggu++;
                else if (st == "Dikemas") kemas++;
                else if (st == "Dikirim") kirim++;
                else if (st == "Diterima") terima++;
            }

            label3.Text = tunggu.ToString();
            label5.Text = kemas.ToString();
            label7.Text = kirim.ToString();
            label9.Text = terima.ToString();
        }

        private void dgvRiwayat_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != Status.Index) return;

            string st = e.Value?.ToString() ?? "";
            if (st == "Ditolak")
                e.CellStyle.ForeColor = Color.Red;
            else if (st == "Dikirim")
                e.CellStyle.ForeColor = Color.DarkOrange;
            else if (st == "Diterima")
                e.CellStyle.ForeColor = Color.Green;
            else if (st == "Menunggu Dikemas" || st == "Dikemas")
                e.CellStyle.ForeColor = Color.FromArgb(21, 90, 158);
        }

        private void dgvRiwayat_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (AppServices.Auth.AkunLogin is not Models.Customer cust) return;

            var row = dgvRiwayat.Rows[e.RowIndex];
            var trx = row.Tag as Models.Transaksi;
            if (trx == null) return;

            string barang = Convert.ToString(row.Cells[1].Value) ?? "";
            string status = Convert.ToString(row.Cells["Status"].Value) ?? "";

            if (e.ColumnIndex == konfirmasi.Index)
            {
                if (status != "Dikirim")
                {
                    MessageBox.Show("Hanya bisa saat status Dikirim.");
                    return;
                }

                try
                {
                    AppServices.Pengiriman.KonfirmasiSudahSampai(
                        Role.Customer,
                        cust.Id_akun,
                        trx.IdTransaksi);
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
                    MessageBox.Show("Ulasan hanya setelah Diterima.");
                    return;
                }
                if (trx.SudahUlas)
                {
                    MessageBox.Show("Transaksi ini sudah diulas.");
                    return;
                }

                using var dlg = new KomentarDialog(barang);
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    try
                    {
                        var idUnik = trx.Detail
                            .Select(d => d.IdIkan)
                            .Distinct()
                            .ToList();
                        if (idUnik.Count == 0)
                            idUnik.Add(1);

                        foreach (int idIk in idUnik)
                        {
                            var cek = AppServices.IkanRepo.AmbilById(idIk);
                            if (cek != null && cek.Is_active)
                            {
                                AppServices.Komentar.TulisKomentar(
                                    cust, idIk, dlg.Isi);
                            }
                        }

                        AppServices.Transaksi.TandaiSudahUlas(
                            Role.Customer,
                            cust.Id_akun,
                            trx.IdTransaksi);
                        MessageBox.Show("Ulasan berhasil dikirim!", "Berhasil");
                        IsiData();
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