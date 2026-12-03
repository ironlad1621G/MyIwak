using System;
using System.Drawing;
using MyMyIwak.Database;

namespace MyIwak.DatabaseTest
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            try
            {
                //DbInit.CreateTables();
                //DbSeeder.Seed();

                string link = await GdriveFoto.UploadAsync(@"C:\Users\lenovo\OneDrive\Pictures\Screenshot 2026-10-01 200002.png");
                Image gambar = await GdriveFoto.AmbilGambarAsync(link);
                Console.WriteLine($"Download Berhasil:  {gambar.Width}x{gambar.Height} piksel");

                Console.WriteLine("P Sukses!");
                Console.WriteLine("FileID: " + link);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Gagal membuat tabel:");
                Console.WriteLine(ex.Message);
            }

            Console.ReadKey();
        }
    }
}