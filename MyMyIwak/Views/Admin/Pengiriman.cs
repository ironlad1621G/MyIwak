using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using MyMyIwak.Models;

namespace MyMyIwak.Views.Admin
{
    public partial class Pengiriman : Form
    {
        public Pengiriman()
        {
            InitializeComponent();
            VisibleChanged += (s, e) =>
            {
                if (Visible) IsiData();
            };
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

            int no = 1;
            foreach (var p in semua)
            {
                var t = AppServices.TransaksiRepo.AmbilById(p.IdTransaksi);
                if (t == null || t.StatusPembayaran != StatusPembayaran.Lunas)
                    continue;

                var akun = AppServices.AkunRepo.AmbilById(t.IdAkun);
                string nama = akun?.Nama_lengkap ?? p.NamaPenerima;

                int i = dgvPengiriman.Rows.Add(
                    no++,
                    "TR" + p.IdTransaksi.ToString("D5"),
                    nama,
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

            var cell = dgvPengiriman.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, false);
            var pos = dgvPengiriman.PointToClient(Cursor.Position);
            var pills = PillAksi(cell);

            try
            {
                if (pills[0].Contains(pos) && p.Status == StatusPengiriman.Menunggu)
                {
                    if (MessageBox.Show("Kemas pesanan ini?", "Konfirmasi", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        AppServices.Pengiriman.KemasPesanan(Role.Admin, p.IdTransaksi);
                        IsiData();
                    }
                }
                else if (pills[1].Contains(pos) && p.Status == StatusPengiriman.Dikemas)
                {
                    if (MessageBox.Show("Kirim pesanan ini?", "Konfirmasi", MessageBoxButtons.YesNo) == DialogResult.Yes)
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

            e.Paint(e.CellBounds,
                DataGridViewPaintParts.Background | DataGridViewPaintParts.Border);
            if (e.Graphics == null) return;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            var p = dgvPengiriman.Rows[e.RowIndex].Tag as Models.Pengiriman;

            if (kolom == "colStatus")
            {
                string teks = Convert.ToString(e.Value) ?? "";
                Color warna = (teks == "Dikirim" || teks == "Diterima")
                    ? Color.FromArgb(0, 170, 0)
                    : Color.FromArgb(30, 30, 255);
                var rect = new Rectangle(
                    e.CellBounds.X + (e.CellBounds.Width - 90) / 2,
                    e.CellBounds.Y + (e.CellBounds.Height - 24) / 2,
                    90, 24);
                GambarPill(e.Graphics, rect, teks, warna);
            }
            else if (p != null)
            {
                var pills = PillAksi(e.CellBounds);
                Color abu = Color.FromArgb(180, 180, 180);
                GambarPill(e.Graphics, pills[0], "Kemas",
                    p.Status == StatusPengiriman.Menunggu ? Color.FromArgb(255, 140, 0) : abu);
                GambarPill(e.Graphics, pills[1], "Kirim",
                    p.Status == StatusPengiriman.Dikemas ? Color.FromArgb(0, 170, 0) : abu);
            }
            e.Handled = true;
        }

        private void GambarPill(Graphics g, Rectangle r, string teks, Color warna)
        {
            int d = r.Height;
            using var path = new GraphicsPath();
            using var pen = new Pen(warna, 1.2F);
            using var font = new Font("Segoe UI", 8F);
            path.AddArc(r.X, r.Y, d, d, 90, 180);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 180);
            path.CloseFigure();
            g.DrawPath(pen, path);
            TextRenderer.DrawText(
                g, teks, font, r, warna,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }
}