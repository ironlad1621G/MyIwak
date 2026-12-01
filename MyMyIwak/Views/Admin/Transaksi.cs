using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text;
using System.Windows.Forms;

namespace MyMyIwak.Views.Admin
{
    public partial class Transaksi : Form
    {
        public Transaksi()
        {
            InitializeComponent();
            IsiData();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void IsiData()
        {
            // Data contoh, nanti ganti dengan data dari database
            dgvTransaksi.Rows.Clear();
            for (int i = 1; i <= 10; i++)
            {
                dgvTransaksi.Rows.Add(i, "TR2912167", "Wicaksono", "11/12/2025", "Lunas", "Diproses", "Validasi");
            }
            UpdateTotal();
        }

        private void UpdateTotal()
        {
            int diproses = 0, dikirim = 0;
            foreach (DataGridViewRow row in dgvTransaksi.Rows)
            {
                string status = Convert.ToString(row.Cells["colPengiriman"].Value);
                if (status == "Diproses") diproses++;
                else if (status == "Dikirim") dikirim++;
            }

            label4.Text = dgvTransaksi.Rows.Count.ToString(); // Total Transaksi
            label5.Text = diproses.ToString();                // Menunggu Validasi
            label6.Text = dikirim.ToString();                 // Dikirim
        }

        private void btnTambah_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Tambah data transaksi");
            // TODO: buka form tambah data
        }

        private void dgvTransaksi_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvTransaksi.Columns[e.ColumnIndex].Name != "colAksi") return;

            var row = dgvTransaksi.Rows[e.RowIndex];
            string id = Convert.ToString(row.Cells["colId"].Value);

            var hasil = MessageBox.Show(
                "Validasi transaksi " + id + "?",
                "Konfirmasi",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (hasil == DialogResult.Yes)
            {
                row.Cells["colPengiriman"].Value = "Dikirim";
                dgvTransaksi.InvalidateRow(e.RowIndex);
                UpdateTotal();
            }
        }

        // Menggambar label berbentuk pill (bulat) untuk 3 kolom status
        private void dgvTransaksi_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.Value == null) return;

            string kolom = dgvTransaksi.Columns[e.ColumnIndex].Name;
            string teks = e.Value.ToString();
            Color warna;

            if (kolom == "colPembayaran") warna = Color.FromArgb(0, 200, 0);
            else if (kolom == "colPengiriman") warna = Color.FromArgb(30, 30, 255);
            else if (kolom == "colAksi") warna = Color.Red;
            else return;

            e.Paint(e.CellBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.Border);

            int w = 70, h = 22;
            var rect = new Rectangle(
                e.CellBounds.X + (e.CellBounds.Width - w) / 2,
                e.CellBounds.Y + (e.CellBounds.Height - h) / 2,
                w, h);

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var path = BuatPill(rect))
            using (var pen = new Pen(warna, 1.2F))
            {
                e.Graphics.DrawPath(pen, path);
            }

            using (var font = new Font("Segoe UI", 8F))
            {
                TextRenderer.DrawText(e.Graphics, teks, font, rect, warna,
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