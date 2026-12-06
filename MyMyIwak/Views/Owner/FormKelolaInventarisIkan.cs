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
            Activated += (s, e) => MuatData();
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

            int keluar = HitungBarangKeluar();
            label2.Text = katalog.Count.ToString();
            label4.Text = totalStok.ToString();
            label7.Text = (totalStok + keluar).ToString();
            label8.Text = keluar.ToString();
        }

        private int HitungBarangKeluar()
        {
            int keluar = 0;
            var custs = AppServices.AkunRepo.AmbilByRole(Role.Customer);
            foreach (var c in custs)
            {
                var trxs = AppServices.TransaksiRepo.AmbilByAkun(c.Id_akun);
                foreach (var t in trxs)
                {
                    if (t.StatusPembayaran == StatusPembayaran.Ditolak)
                        continue;
                    keluar += t.Detail.Sum(d => d.Jumlah);
                }
            }
            return keluar;
        }

        private async void btnTambahData_Click(object? sender, EventArgs e)
        {
            var (baru, pathFoto) = TampilkanFormData(null);
            if (baru == null) return;

            UseWaitCursor = true;
            btnTambahData.Enabled = false;
            try
            {
                AppServices.Ikan.TambahIkan(PeranAktif(), baru);
                await FormDataIkan.SimpanFotoJikaDipilihAsync(this, PeranAktif(), baru.Id_ikan, pathFoto);
                MuatData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Gagal");
            }
            finally
            {
                btnTambahData.Enabled = true;
                UseWaitCursor = false;
            }
        }

        private async void dgvIkan_CellContentClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            var ikan = dgvIkan.Rows[e.RowIndex].Tag as Ikan;
            if (ikan == null) return;

            string kolom = dgvIkan.Columns[e.ColumnIndex].Name;

            if (kolom == "Edit")
            {
                var (hasil, pathFoto) = TampilkanFormData(ikan);
                if (hasil == null) return;

                UseWaitCursor = true;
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
                    {
                        AppServices.Ikan.UbahHarga(
                            peran,
                            ikan.Id_ikan,
                            hasil.Harga);
                    }

                    int selisih = hasil.Stok - ikan.Stok;
                    if (selisih > 0)
                    {
                        AppServices.Ikan.TambahStok(
                            peran,
                            ikan.Id_ikan,
                            selisih);
                    }
                    else if (selisih < 0)
                    {
                        AppServices.Ikan.KurangiStok(
                            peran,
                            ikan.Id_ikan,
                            -selisih);
                    }

                    await FormDataIkan.SimpanFotoJikaDipilihAsync(this, peran, ikan.Id_ikan, pathFoto);
                    MuatData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Gagal");
                }
                finally
                {
                    UseWaitCursor = false;
                }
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

        private static bool CobaParseHarga(string teks, out long harga)
        {
            harga = 0;
            string bersih = teks.Trim()
                .Replace("Rp", "")
                .Replace(" ", "");
            int idxKoma = bersih.IndexOf(',');
            if (idxKoma >= 0)
                bersih = bersih.Substring(0, idxKoma);
            bersih = bersih.Replace(".", "");
            return long.TryParse(bersih, out harga) && harga > 0;
        }

        private (Ikan? Ikan, string? PathFoto) TampilkanFormData(Ikan? lama)
        {
            using var form = new FormDataIkan();
            bool modeEdit = lama != null;
            form.Text = modeEdit
                ? "Edit Data Ikan"
                : "Tambah Data Ikan";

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
                form.lblNamaFoto.Text = FormDataIkan.TeksFotoSaatIni(lama.Id_ikan);
            }

            form.btnSimpan.Enabled = true;
            form.btnSimpan.ForeColor = Color.White;

            long hargaValid = 0;
            int stokValid = 0;

            form.btnSimpan.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(form.txtJenis.Text) ||
                    string.IsNullOrWhiteSpace(form.txtWarna.Text))
                {
                    MessageBox.Show(
                        "Jenis dan warna wajib diisi.",
                        "Peringatan");
                    return;
                }
                if (!int.TryParse(form.txtStok.Text.Trim(), out stokValid) || stokValid < 0)
                {
                    MessageBox.Show(
                        "Stok harus angka lebih dari atau sama dengan 0.",
                        "Peringatan");
                    return;
                }
                if (!CobaParseHarga(form.txtHarga.Text, out hargaValid))
                {
                    MessageBox.Show(
                        "Harga harus angka lebih dari Rp 0.",
                        "Peringatan");
                    return;
                }
                form.DialogResult = DialogResult.OK;
                form.Close();
            };

            if (form.ShowDialog(this) != DialogResult.OK)
                return (null, null);

            int idBaru = lama?.Id_ikan ?? 1;
            if (!modeEdit)
            {
                while (AppServices.IkanRepo.AmbilById(idBaru) != null)
                {
                    idBaru++;
                }
            }

            var ikan = new Ikan(
                idBaru,
                form.txtJenis.Text.Trim(),
                form.txtWarna.Text.Trim(),
                (int)form.numUmur.Value,
                stokValid,
                hargaValid,
                form.txtDeskripsi.Text.Trim(),
                true);

            return (ikan, form.PathFotoLokal);
        }
    }
}
