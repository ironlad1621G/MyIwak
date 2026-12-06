using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using MyMyIwak.Models;

namespace MyMyIwak.Views.Admin
{
    public partial class Pengiriman : Form
    {
        public Pengiriman()
        {
            InitializeComponent();
            Text = "MyIwak - Kelola Pengiriman";
            StartPosition = FormStartPosition.CenterScreen;

            colCustomer.HeaderText = "Penerima, Kurir & Alamat";
            colCustomer.FillWeight = 32F;
            dgvPengiriman.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgvPengiriman.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvPengiriman.RowTemplate.MinimumHeight = 52;
            dgvPengiriman.DefaultCellStyle.Padding = new Padding(6);

            IsiData();
        }

        private void IsiData()
        {
            dgvPengiriman.Rows.Clear();
            var semua = new List<Models.Pengiriman>();
            semua.AddRange(AppServices.PengirimanRepo.AmbilByStatus(StatusPengiriman.Menunggu));
            semua.AddRange(AppServices.PengirimanRepo.AmbilByStatus(StatusPengiriman.Dikemas));
            semua.AddRange(AppServices.PengirimanRepo.AmbilByStatus(StatusPengiriman.Dikirim));
            semua.AddRange(AppServices.PengirimanRepo.AmbilByStatus(StatusPengiriman.Diterima));

            semua = semua
                .OrderByDescending(p => p.IdTransaksi)
                .ToList();

            var daftarLay = AppServices.Keranjang.DaftarLayananKirim();
            var trxCache = new Dictionary<int, Models.Transaksi?>();

            int no = 1;
            foreach (var p in semua)
            {
                if (!trxCache.TryGetValue(p.IdTransaksi, out var t))
                {
                    t = AppServices.TransaksiRepo.AmbilById(p.IdTransaksi);
                    trxCache[p.IdTransaksi] = t;
                }
                if (t == null || t.StatusPembayaran != StatusPembayaran.Lunas)
                    continue;

                var lay = daftarLay.FirstOrDefault(l => l.IdLayanan == p.IdLayanan);
                string kurir = lay?.NamaLayanan ?? "Kurir";

                string detailTujuan = p.NamaPenerima
                    + " (" + p.NoTelepon + ") - ["
                    + kurir + "]\n"
                    + p.AlamatTujuan;

                int i = dgvPengiriman.Rows.Add(
                    no++,
                    "TR" + p.IdTransaksi.ToString("D5"),
                    detailTujuan,
                    t.Tanggal.ToString("dd/MM/yyyy"),
                    p.Status.ToString(),
                    "");
                dgvPengiriman.Rows[i].Tag = p;
            }
        }

        private Rectangle[] PillAksi(Rectangle cell)
        {
            int w = 76, h = 24, gap = 8;
            int x = cell.X + (cell.Width - (w * 2 + gap)) / 2;
            int y = cell.Y + (cell.Height - h) / 2;
            return new[]
            {
                new Rectangle(x, y, w, h),
                new Rectangle(x + w + gap, y, w, h)
            };
        }

        private void dgvPengiriman_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;
            if (dgvPengiriman.Columns[e.ColumnIndex].Name != "colAksi")
                return;

            var p = dgvPengiriman.Rows[e.RowIndex].Tag as Models.Pengiriman;
            if (p == null) return;

            var cell = dgvPengiriman.GetCellDisplayRectangle(
                e.ColumnIndex,
                e.RowIndex,
                false);
            var pos = dgvPengiriman.PointToClient(Cursor.Position);
            var pills = PillAksi(cell);

            string info = "Penerima: " + p.NamaPenerima
                + "\nTujuan: " + p.AlamatTujuan;

            try
            {
                if (pills[0].Contains(pos) && p.Status == StatusPengiriman.Menunggu)
                {
                    var jb = MessageBox.Show(
                        "Kemas pesanan ini?\n\n" + info,
                        "Konfirmasi Kemas",
                        MessageBoxButtons.YesNo);
                    if (jb == DialogResult.Yes)
                    {
                        AppServices.Pengiriman.KemasPesanan(Role.Admin, p.IdTransaksi);
                        IsiData();
                    }
                }
                else if (pills[1].Contains(pos) && p.Status == StatusPengiriman.Dikemas)
                {
                    var jb = MessageBox.Show(
                        "Kirim pesanan ini?\n\n" + info,
                        "Konfirmasi Kirim",
                        MessageBoxButtons.YesNo);
                    if (jb == DialogResult.Yes)
                    {
                        AppServices.Pengiriman.KirimPesanan(Role.Admin, p.IdTransaksi);
                        IsiData();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Gagal");
            }
        }

        private void dgvPengiriman_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;
            string kolom = dgvPengiriman.Columns[e.ColumnIndex].Name;
            if (kolom != "colStatus" && kolom != "colAksi")
                return;

            e.Paint(
                e.CellBounds,
                DataGridViewPaintParts.Background | DataGridViewPaintParts.Border);
            if (e.Graphics == null) return;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            var p = dgvPengiriman.Rows[e.RowIndex].Tag as Models.Pengiriman;

            if (kolom == "colStatus")
            {
                string teks = Convert.ToString(e.Value) ?? "";
                Color warna = teks == "Diterima"
                    ? Color.FromArgb(0, 165, 0)
                    : teks == "Dikirim"
                        ? Color.DarkOrange
                        : Color.FromArgb(21, 90, 158);
                var rect = new Rectangle(
                    e.CellBounds.X + (e.CellBounds.Width - 90) / 2,
                    e.CellBounds.Y + (e.CellBounds.Height - 24) / 2,
                    90,
                    24);
                GambarPill(e.Graphics, rect, teks, warna);
            }
            else if (p != null)
            {
                var pills = PillAksi(e.CellBounds);
                Color abu = Color.FromArgb(180, 180, 180);
                GambarPill(
                    e.Graphics,
                    pills[0],
                    "Kemas",
                    p.Status == StatusPengiriman.Menunggu
                        ? Color.FromArgb(255, 140, 0)
                        : abu);
                GambarPill(
                    e.Graphics,
                    pills[1],
                    "Kirim",
                    p.Status == StatusPengiriman.Dikemas
                        ? Color.FromArgb(0, 165, 0)
                        : abu);
            }
            e.Handled = true;
        }

        private void GambarPill(
            Graphics g,
            Rectangle r,
            string teks,
            Color warna)
        {
            int d = r.Height;
            using var path = new GraphicsPath();
            using var pen = new Pen(warna, 1.3F);
            using var font = new Font("Segoe UI", 8.5F);
            path.AddArc(r.X, r.Y, d, d, 90, 180);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 180);
            path.CloseFigure();
            g.DrawPath(pen, path);
            TextRenderer.DrawText(
                g,
                teks,
                font,
                r,
                warna,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }
}