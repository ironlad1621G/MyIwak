using System;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using MyMyIwak.Models;

namespace MyMyIwak.Views.Owner
{
    public partial class FormKelolaInventarisIkan : Form
    {
        private readonly CultureInfo budaya = new CultureInfo("id-ID");
        private List<Ikan> katalog = new();

        public FormKelolaInventarisIkan()
        {
            InitializeComponent();
            Text = "MyIwak - Inventaris Ikan (Owner)";
            StartPosition = FormStartPosition.CenterScreen;

            dgvIkan.AllowUserToAddRows = false;
            dgvIkan.AllowUserToDeleteRows = false;
            dgvIkan.ReadOnly = true;

            btnTambahData.Click += btnTambahData_Click;
            dgvIkan.CellContentClick += dgvIkan_CellContentClick;
            MuatData();
        }

        private Role PeranAktif()
        {
            return AppServices.Auth.AkunLogin?.Role ?? Role.Owner;
        }

        private void MuatData()
        {
            dgvIkan.Rows.Clear();
            katalog = AppServices.Ikan.Katalog();
            int no = 1;
            int totalStok = 0;

            foreach (Ikan i in katalog)
            {
                totalStok += i.Stok;
                int idx = dgvIkan.Rows.Add(
                    no++,
                    i.Jenis,
                    i.Warna,
                    i.Stok,
                    "Rp " + i.Harga.ToString("N0", budaya),
                    "Edit",
                    "Hapus");
                dgvIkan.Rows[idx].Tag = i;
            }

            int keluar = FormDataIkan.HitungBarangKeluar();
            label2.Text = katalog.Count.ToString();
            label4.Text = totalStok.ToString();
            label7.Text = (totalStok + keluar).ToString();
            label8.Text = keluar.ToString();
        }

        private void btnTambahData_Click(object? sender, EventArgs e)
        {
            if (FormDataIkan.TampilkanFormInventaris(this, PeranAktif(), null, katalog))
                MuatData();
        }

        private void dgvIkan_CellContentClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            var ikan = dgvIkan.Rows[e.RowIndex].Tag as Ikan;
            if (ikan == null) return;

            string kolom = dgvIkan.Columns[e.ColumnIndex].Name;

            if (kolom == "Edit")
            {
                if (FormDataIkan.TampilkanFormInventaris(this, PeranAktif(), ikan, katalog))
                    MuatData();
            }
            else if (kolom == "Hapus")
            {
                var konf = MessageBox.Show(
                    "Yakin ingin menghapus ikan ini?",
                    "Konfirmasi Hapus",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (konf != DialogResult.Yes) return;

                try
                {
                    AppServices.Ikan.HapusIkan(PeranAktif(), ikan.Id_ikan);
                    MuatData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Gagal");
                }
            }
        }
    }
}
