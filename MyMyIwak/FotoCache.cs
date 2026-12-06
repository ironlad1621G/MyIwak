using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyMyIwak
{
    /// <summary>
    /// Satu-satunya tempat mengambil foto ikan (dari database).
    /// Dipakai dashboard, keranjang, dan detail produk supaya fotonya selalu sama.
    /// </summary>
    public static class FotoCache
    {
        // id ikan -> (token versi foto, gambar)
        private static readonly Dictionary<int, (string Token, Image Gambar)> cache = new();

        /// <summary>Ambil foto: muat ulang dari database hanya kalau fotonya berganti.</summary>
        public static async Task<Image?> AmbilAsync(int idIkan)
        {
            try
            {
                string? token = await Task.Run(() => AppServices.FotoIkanRepo.AmbilLinkUtama(idIkan));
                if (string.IsNullOrWhiteSpace(token))
                {
                    cache.Remove(idIkan);
                    return null;
                }

                if (cache.TryGetValue(idIkan, out var ada) && ada.Token == token)
                    return ada.Gambar;

                byte[]? data = await Task.Run(() => AppServices.FotoIkanRepo.AmbilGambar(idIkan));
                if (data == null || data.Length == 0)
                    return null;

                using var ms = new MemoryStream(data);
                using var img = Image.FromStream(ms);
                var gambar = new Bitmap(img);   // salinan, aman setelah stream ditutup

                cache[idIkan] = (token, gambar);
                return gambar;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("FotoCache gagal id " + idIkan + ": " + ex);
                return cache.TryGetValue(idIkan, out var lama) ? lama.Gambar : null;
            }
        }

        /// <summary>Ambil dari cache saja (tanpa ke database), null kalau belum pernah dimuat.</summary>
        public static Image? AmbilDariCache(int idIkan)
        {
            return cache.TryGetValue(idIkan, out var ada) ? ada.Gambar : null;
        }

        /// <summary>
        /// Isi BackgroundImage sebuah kontrol dengan foto ikan.
        /// masihValid dipakai untuk membatalkan kalau kontrol sudah dipakai ikan lain.
        /// </summary>
        public static async Task IsiAsync(Control target, int idIkan, Func<bool>? masihValid = null)
        {
            target.BackgroundImageLayout = ImageLayout.Zoom;

            // tampilkan dari cache dulu supaya langsung muncul
            target.BackgroundImage = AmbilDariCache(idIkan);

            Image? gambar = await AmbilAsync(idIkan);

            if (target.IsDisposed) return;
            if (masihValid != null && !masihValid()) return;
            target.BackgroundImage = gambar;
        }
    }
}