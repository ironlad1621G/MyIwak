using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using MyMyIwak.Models;

namespace MyMyIwak.Views.Admin
{
    public partial class Transaksi : Form
    {
        public Transaksi()
        {
            InitializeComponent();
            this.Activated += (s, e) => IsiData();
            IsiData();
        }

        private void label1_Click(object sender, EventArgs e) { }

        private void IsiData()
        {
            dgvTransaksi.Rows.Clear();
            var daftar = new List<Models.Transaksi>();

            var customers = AppServices.AkunRepo.AmbilByRole(Role.Customer);
            foreach (var c in customers)
            {
                daftar.AddRange(AppServices.TransaksiRepo.AmbilByAkun(c.Id_akun));
            }

            int no = 1;
            foreach (var t in daftar)
            {
                var akun = AppServices.AkunRepo.AmbilById(t.IdAkun);
                var kirim = AppServices.PengirimanRepo.AmbilByTransaksi(t.IdTransaksi);

                string nama = akun?.Nama_lengkap ?? "-";
                string stBayar = t.StatusPembayaran.ToString();
                string stKirim = kirim != null ? kirim.Status.ToString() : "-";
                string aksi = t.StatusPembayaran == StatusPembayaran.Menunggu
                    ? "Validasi"
                    : "Selesai";

                int idx = dgvTransaksi.Rows.Add(
                    no++,
                    "TR" + t.IdTransaksi.ToString("D5"),
                    nama,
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
                if (sb == "Menunggu") menunggu++;
                if (sk == "Dikirim") dikirim++;
            }

            label4.Text = dgvTransaksi.Rows.Count.ToString();
            label5.Text = menunggu.ToString();
            label6.Text = dikirim.ToString();
        }

        private void btnTambah_Click(object sender, EventArgs e)
        {
            IsiData();
        }

        private void dgvTransaksi_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvTransaksi.Columns[e.ColumnIndex].Name != "colAksi")
                return;

            var t = dgvTransaksi.Rows[e.RowIndex].Tag as Models.Transaksi;
            if (t == null) return;

            if (t.StatusPembayaran != StatusPembayaran.Menunggu)
            {
                MessageBox.Show("Transaksi ini sudah diproses.");
                return;
            }

            var hasil = MessageBox.Show(
                "Validasi transaksi TR" + t.IdTransaksi.ToString("D5")
                + "?\nYes = Validasi (Lunas)"
                + "\nNo = Tolak Pembayaran",
                "Konfirmasi",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);

            try
            {
                if (hasil == DialogResult.Yes)
                    AppServices.Transaksi.ValidasiPembayaran(Role.Admin, t.IdTransaksi);
                else if (hasil == DialogResult.No)
                    AppServices.Transaksi.TolakPembayaran(Role.Admin, t.IdTransaksi);
                else
                    return;

                IsiData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Gagal");
            }
        }

        private void dgvTransaksi_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.Value == null)
                return;

            string kolom = dgvTransaksi.Columns[e.ColumnIndex].Name;
            string teks = e.Value.ToString() ?? "";
            Color warna;

            if (kolom == "colPembayaran")
                warna = teks == "Lunas"
                    ? Color.FromArgb(0, 180, 0)
                    : Color.FromArgb(220, 120, 0);
            else if (kolom == "colPengiriman")
                warna = Color.FromArgb(30, 30, 255);
            else if (kolom == "colAksi")
                warna = teks == "Validasi" ? Color.Red : Color.Gray;
            else return;

            e.Paint(e.CellBounds,
                DataGridViewPaintParts.Background | DataGridViewPaintParts.Border);

            int w = 74, h = 22;
            var rect = new Rectangle(
                e.CellBounds.X + (e.CellBounds.Width - w) / 2,
                e.CellBounds.Y + (e.CellBounds.Height - h) / 2,
                w, h);

            if (e.Graphics != null)
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var path = BuatPill(rect);
                using var pen = new Pen(warna, 1.2F);
                e.Graphics.DrawPath(pen, path);

                using var font = new Font("Segoe UI", 8F);
                TextRenderer.DrawText(
                    e.Graphics, teks, font, rect, warna,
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