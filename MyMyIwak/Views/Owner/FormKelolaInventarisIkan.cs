using System;
using System.Globalization;
using System.Windows.Forms;
using MyMyIwak.Models;

namespace MyMyIwak.Views.Owner
{
    public partial class FormKelolaInventarisIkan : Form
    {
        private readonly CultureInfo budaya = new CultureInfo("id-ID");

        public FormKelolaInventarisIkan()
        {
            InitializeComponent();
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
            var katalog = AppServices.Ikan.Katalog();
            int no = 1;
            foreach (Ikan i in katalog)
            {
                int idx = dgvIkan.Rows.Add(
                    no++,
                    i.Jenis,
                    i.Warna,
                    i.Stok,
                    "Rp. " + i.Harga.ToString("N0", budaya),
                    "Edit",
                    "Hapus"
                );
                dgvIkan.Rows[idx].Tag = i;
            }
        }

        private void btnTambahData_Click(object? sender, EventArgs e)
        {
            Ikan? baru = TampilkanFormData(null);
            if (baru == null) return;

            try
            {
                AppServices.Ikan.TambahIkan(PeranAktif(), baru);
                MuatData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Gagal");
            }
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
                Ikan? hasil = TampilkanFormData(ikan);
                if (hasil == null) return;

                try
                {
                    Role peran = PeranAktif();
                    AppServices.Ikan.UbahIkan(
                        peran,
                        ikan.Id_ikan,
                        hasil.Jenis,
                        hasil.Warna,
                        hasil.Umur_bulan,
                        hasil.Deskripsi);

                    if (hasil.Harga != ikan.Harga)
                        AppServices.Ikan.UbahHarga(
                            peran,
                            ikan.Id_ikan,
                            hasil.Harga);

                    int selisih = hasil.Stok - ikan.Stok;
                    if (selisih > 0)
                        AppServices.Ikan.TambahStok(
                            peran,
                            ikan.Id_ikan,
                            selisih);

                    MuatData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Gagal");
                }
            }
            else if (kolom == "Hapus")
            {
                var konf = MessageBox.Show(
                    "Yakin ingin menghapus data ini?",
                    "Konfirmasi Hapus",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (konf != DialogResult.Yes)
                    return;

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

        private Ikan? TampilkanFormData(Ikan? lama)
        {
            using var form = new FormDataIkan();
            bool modeEdit = lama != null;
            form.Text = modeEdit ? "Edit Data Ikan" : "Tambah Data Ikan";

            if (modeEdit && lama != null)
            {
                form.txtJenis.Text = lama.Jenis;
                form.txtWarna.Text = lama.Warna;
                form.txtStok.Text = lama.Stok.ToString();
                form.txtHarga.Text = lama.Harga.ToString();
                form.numUmur.Value = Math.Min(
                    form.numUmur.Maximum,
                    Math.Max(form.numUmur.Minimum, lama.Umur_bulan));
                form.txtDeskripsi.Text = lama.Deskripsi;
            }

            form.btnSimpan.Enabled = true;
            form.btnSimpan.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(form.txtJenis.Text) ||
                    string.IsNullOrWhiteSpace(form.txtWarna.Text) ||
                    !int.TryParse(form.txtStok.Text, out int st) ||
                    !long.TryParse(form.txtHarga.Text.Replace(".", ""), out long hg) ||
                    st < 0 || hg < 0)
                {
                    MessageBox.Show("Isi semua data dengan benar.", "Peringatan");
                    return;
                }
                form.DialogResult = DialogResult.OK;
                form.Close();
            };

            if (form.ShowDialog(this) != DialogResult.OK)
                return null;

            int idBaru = lama?.Id_ikan ?? 1;
            if (!modeEdit)
            {
                while (AppServices.IkanRepo.AmbilById(idBaru) != null)
                    idBaru++;
            }

            return new Ikan(
                idBaru,
                form.txtJenis.Text.Trim(),
                form.txtWarna.Text.Trim(),
                (int)form.numUmur.Value,
                int.Parse(form.txtStok.Text),
                long.Parse(form.txtHarga.Text.Replace(".", "")),
                form.txtDeskripsi.Text.Trim(),
                true);
        }
    }
}