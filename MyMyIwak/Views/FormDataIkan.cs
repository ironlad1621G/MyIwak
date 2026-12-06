using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using MyMyIwak.Models;

namespace MyMyIwak.Views
{
    public partial class FormDataIkan : Form
    {
        public string? PathFotoLokal { get; private set; }

        public FormDataIkan()
        {
            InitializeComponent();
            btnPilihFoto.Click += btnPilihFoto_Click;
        }

        private void btnPilihFoto_Click(object? sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog
            {
                Title = "Pilih Foto Ikan",
                Filter = "Foto Ikan|*.png;*.jpg;*.jpeg;*.gif"
            };

            if (ofd.ShowDialog(this) != DialogResult.OK)
                return;

            PathFotoLokal = ofd.FileName;
            lblNamaFoto.Text = Path.GetFileName(ofd.FileName);
        }

        // Simpan foto langsung ke database (tanpa Google Drive).
        // Parameter peran dipertahankan supaya pemanggil lama tidak perlu diubah.
        internal static async Task SimpanFotoJikaDipilihAsync(
            IWin32Window owner,
            Role peran,
            int idIkan,
            string? pathFoto)
        {
            if (string.IsNullOrWhiteSpace(pathFoto))
                return;

            try
            {
                string namaFile = Path.GetFileName(pathFoto);
                byte[] data = await Task.Run(() => KompresFoto(pathFoto));
                await Task.Run(() => AppServices.FotoIkanRepo.SimpanGambar(idIkan, data, namaFile));
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    owner,
                    "Data ikan sudah tersimpan, tetapi foto gagal disimpan:\n"
                        + (ex.InnerException?.Message ?? ex.Message),
                    "Peringatan Foto",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        // teks untuk label foto di form Edit: nama file foto yang sedang terpasang
        internal static string TeksFotoSaatIni(int idIkan)
        {
            try
            {
                string? nama = AppServices.FotoIkanRepo.AmbilNamaFile(idIkan);
                if (string.IsNullOrWhiteSpace(nama))
                    return "Belum ada foto";

                if (nama.Length > 30)
                    nama = nama.Substring(0, 27) + "...";
                return "Saat ini: " + nama;
            }
            catch
            {
                return "Kosongkan jika tidak ganti foto";
            }
        }

        // kecilkan foto (maks 800 px) dan simpan sebagai JPEG supaya database tetap ringan
        private static byte[] KompresFoto(string path)
        {
            const int maks = 800;

            using var sumber = Image.FromFile(path);
            double skala = Math.Min(1.0, (double)maks / Math.Max(sumber.Width, sumber.Height));
            int w = Math.Max(1, (int)(sumber.Width * skala));
            int h = Math.Max(1, (int)(sumber.Height * skala));

            using var bmp = new Bitmap(w, h);
            using (var g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.DrawImage(sumber, 0, 0, w, h);
            }

            var encoder = ImageCodecInfo.GetImageEncoders()
                .First(c => c.FormatID == ImageFormat.Jpeg.Guid);
            using var parameter = new EncoderParameters(1);
            parameter.Param[0] = new EncoderParameter(
                System.Drawing.Imaging.Encoder.Quality, 80L);

            using var ms = new MemoryStream();
            bmp.Save(ms, encoder, parameter);
            return ms.ToArray();
        }

        private void txtJenis_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {

        }

        private void btnBatal_Click(object sender, EventArgs e)
        {

        }

        private void btnPilihFoto_Click_1(object sender, EventArgs e)
        {

        }

        internal static int HitungBarangKeluar()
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

        internal static bool CobaParseHarga(string teks, out long harga)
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

        internal static int CariIdIkanBerikutnya(List<Ikan> katalog)
        {
            int idBaru = katalog.Count > 0 ? katalog.Max(i => i.Id_ikan) + 1 : 1;
            while (AppServices.IkanRepo.AmbilById(idBaru) != null)
                idBaru++;
            return idBaru;
        }

        internal static bool TampilkanFormInventaris(
            IWin32Window pemilik,
            Role peran,
            Ikan? lama,
            List<Ikan> katalog)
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
                form.lblNamaFoto.Text = TeksFotoSaatIni(lama.Id_ikan);
            }

            form.btnSimpan.Enabled = true;
            form.btnSimpan.ForeColor = Color.White;

            form.btnSimpan.Click += async (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(form.txtJenis.Text) ||
                    string.IsNullOrWhiteSpace(form.txtWarna.Text))
                {
                    MessageBox.Show(form, "Jenis dan warna wajib diisi.", "Peringatan");
                    return;
                }
                if (!int.TryParse(form.txtStok.Text.Trim(), out int stokValid) || stokValid < 0)
                {
                    MessageBox.Show(
                        form,
                        "Stok harus angka lebih dari atau sama dengan 0.",
                        "Peringatan");
                    return;
                }
                if (!CobaParseHarga(form.txtHarga.Text, out long hargaValid))
                {
                    MessageBox.Show(form, "Harga harus angka lebih dari Rp 0.", "Peringatan");
                    return;
                }

                form.btnSimpan.Enabled = false;
                form.UseWaitCursor = true;
                try
                {
                    string jenis = form.txtJenis.Text.Trim();
                    string warna = form.txtWarna.Text.Trim();
                    int umur = (int)form.numUmur.Value;
                    string deskripsi = form.txtDeskripsi.Text.Trim();
                    int idTarget;

                    if (modeEdit && lama != null)
                    {
                        idTarget = lama.Id_ikan;
                        AppServices.Ikan.UbahIkan(
                            peran, idTarget, jenis, warna, umur, deskripsi);

                        if (hargaValid != lama.Harga)
                            AppServices.Ikan.UbahHarga(peran, idTarget, hargaValid);

                        int selisih = stokValid - lama.Stok;
                        if (selisih > 0)
                            AppServices.Ikan.TambahStok(peran, idTarget, selisih);
                        else if (selisih < 0)
                            AppServices.Ikan.KurangiStok(peran, idTarget, -selisih);
                    }
                    else
                    {
                        idTarget = CariIdIkanBerikutnya(katalog);
                        var baru = new Ikan(
                            idTarget, jenis, warna, umur, stokValid, hargaValid, deskripsi, true);
                        AppServices.Ikan.TambahIkan(peran, baru);
                    }

                    await SimpanFotoJikaDipilihAsync(form, peran, idTarget, form.PathFotoLokal);
                    form.DialogResult = DialogResult.OK;
                    form.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(form, ex.Message, "Gagal");
                }
                finally
                {
                    if (!form.IsDisposed)
                    {
                        form.btnSimpan.Enabled = true;
                        form.UseWaitCursor = false;
                    }
                }
            };

            return form.ShowDialog(pemilik) == DialogResult.OK;
        }
    }
}