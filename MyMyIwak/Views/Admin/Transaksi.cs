using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using MyMyIwak.Models;

namespace MyMyIwak.Views.Admin
{
    public partial class Transaksi : Form
    {
        private readonly CultureInfo id = new CultureInfo("id-ID");

        public Transaksi()
        {
            InitializeComponent();
            Text = "MyIwak - Validasi Transaksi";
            StartPosition = FormStartPosition.CenterScreen;

            lblJudul.Text = "Daftar Transaksi Pembeli";
            btnTambah.Text = "Muat Ulang";
            colCustomer.HeaderText = "Customer & Total";
            colCustomer.FillWeight = 22F;

            Activated += (s, e) => IsiData();
            IsiData();
        }

        private void label1_Click(object sender, EventArgs e) { }

        private void IsiData()
        {
            dgvTransaksi.Rows.Clear();
            var daftar = new List<Models.Transaksi>();

            var custs = AppServices.AkunRepo.AmbilByRole(Role.Customer);
            foreach (var c in custs)
            {
                daftar.AddRange(AppServices.TransaksiRepo.AmbilByAkun(c.Id_akun));
            }

            daftar = daftar
                .OrderByDescending(t => t.IdTransaksi)
                .ToList();

            int no = 1;
            foreach (var t in daftar)
            {
                var akun = AppServices.AkunRepo.AmbilById(t.IdAkun);
                var kirim = AppServices.PengirimanRepo.AmbilByTransaksi(t.IdTransaksi);

                string nama = akun?.Nama_lengkap ?? "-";
                string rp = "Rp " + t.TotalPembayaran.ToString("N0", id);
                string custInfo = nama + " (" + rp + ")";

                string stBayar = t.StatusPembayaran.ToString();
                string stKirim = kirim != null
                    ? kirim.Status.ToString()
                    : "-";
                string aksi = t.StatusPembayaran == StatusPembayaran.Menunggu
                    ? "Validasi"
                    : "Selesai";

                int idx = dgvTransaksi.Rows.Add(
                    no++,
                    "TR" + t.IdTransaksi.ToString("D5"),
                    custInfo,
                    t.Tanggal.ToString("dd/MM/yyyy"),
                    stBayar,
                    stKirim,
                    aksi);
                dgvTransaksi.Rows[idx].Tag = t;
            }
            UpdateTotal();
        }

        private void UpdateTotal()
        {
            int menunggu = 0, dikirim = 0;
            foreach (DataGridViewRow row in dgvTransaksi.Rows)
            {
                string sb = Convert.ToString(row.Cells["colPembayaran"].Value) ?? "";
                string sk = Convert.ToString(row.Cells["colPengiriman"].Value) ?? "";
                if (sb == "Menunggu")
                    menunggu++;
                if (sk == "Dikirim")
                    dikirim++;
            }

            label4.Text = dgvTransaksi.Rows.Count.ToString();
            label5.Text = menunggu.ToString();
            label6.Text = dikirim.ToString();
        }

        private void btnTambah_Click(object sender, EventArgs e) => IsiData();

        private void dgvTransaksi_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;
            if (dgvTransaksi.Columns[e.ColumnIndex].Name != "colAksi")
                return;

            var t = dgvTransaksi.Rows[e.RowIndex].Tag as Models.Transaksi;
            if (t == null) return;

            if (t.StatusPembayaran != StatusPembayaran.Menunggu)
            {
                MessageBox.Show("Transaksi ini sudah diproses.");
                return;
            }

            var rincian = t.Detail.Select(d =>
            {
                var ik = AppServices.IkanRepo.AmbilById(d.IdIkan);
                return (ik?.Jenis ?? "Ikan") + " x" + d.Jumlah;
            });

            string pesan = "ID: TR"
                + t.IdTransaksi.ToString("D5")
                + "\nMetode: " + t.MetodePembayaran
                + "\nBarang: "
                + string.Join(", ", rincian)
                + "\nTotal Tagihan: Rp "
                + t.TotalPembayaran.ToString("N0", id)
                + "\n\nYes = Validasi (Lunas)"
                + "\nNo = Tolak & Kembalikan Stok";

            var hasil = MessageBox.Show(
                pesan,
                "Validasi Pembayaran",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);

            try
            {
                if (hasil == DialogResult.Yes)
                {
                    AppServices.Transaksi.ValidasiPembayaran(Role.Admin, t.IdTransaksi);
                }
                else if (hasil == DialogResult.No)
                {
                    AppServices.Transaksi.TolakPembayaran(Role.Admin, t.IdTransaksi);

                    foreach (var d in t.Detail)
                    {
                        var ik = AppServices.IkanRepo.AmbilById(d.IdIkan);
                        if (ik != null)
                        {
                            ik.TambahStok(d.Jumlah);
                            AppServices.IkanRepo.Update(ik);
                        }
                    }

                    var kr = AppServices.PengirimanRepo.AmbilByTransaksi(t.IdTransaksi);
                    if (kr != null && kr.Status == StatusPengiriman.Menunggu)
                    {
                        kr.Batalkan();
                        AppServices.PengirimanRepo.UpdateStatus(kr);
                    }
                }
                else
                {
                    return;
                }

                IsiData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Gagal");
            }
        }

        private void dgvTransaksi_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0
                || e.ColumnIndex < 0
                || e.Value == null)
                return;

            string kolom = dgvTransaksi.Columns[e.ColumnIndex].Name;
            string teks = e.Value.ToString() ?? "";
            Color warna;

            if (kolom == "colPembayaran")
            {
                warna = teks == "Lunas"
                    ? Color.FromArgb(0, 165, 0)
                    : teks == "Ditolak"
                        ? Color.FromArgb(210, 40, 40)
                        : Color.FromArgb(220, 120, 0);
            }
            else if (kolom == "colPengiriman")
            {
                warna = teks == "Dibatalkan"
                    ? Color.FromArgb(210, 40, 40)
                    : teks == "Diterima"
                        ? Color.FromArgb(0, 165, 0)
                        : Color.FromArgb(21, 90, 158);
            }
            else if (kolom == "colAksi")
            {
                warna = teks == "Validasi"
                    ? Color.FromArgb(210, 40, 40)
                    : Color.Gray;
            }
            else return;

            e.Paint(
                e.CellBounds,
                DataGridViewPaintParts.Background | DataGridViewPaintParts.Border);

            int w = 88, h = 24;
            var rect = new Rectangle(
                e.CellBounds.X + (e.CellBounds.Width - w) / 2,
                e.CellBounds.Y + (e.CellBounds.Height - h) / 2,
                w,
                h);

            if (e.Graphics != null)
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var path = BuatPill(rect);
                using var pen = new Pen(warna, 1.3F);
                e.Graphics.DrawPath(pen, path);

                using var font = new Font("Segoe UI", 8.5F);
                TextRenderer.DrawText(
                    e.Graphics,
                    teks,
                    font,
                    rect,
                    warna,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
            e.Handled = true;
        }

        private GraphicsPath BuatPill(Rectangle r)
        {
            int d = r.Height;
            var path = new GraphicsPath();
            path.AddArc(r.X, r.Y, d, d, 90, 180);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 180);
            path.CloseFigure();
            return path;
        }
    }
}