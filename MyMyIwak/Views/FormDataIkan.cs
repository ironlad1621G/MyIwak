using System;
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
    }
}