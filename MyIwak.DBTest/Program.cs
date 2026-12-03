using System;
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

                string fileId = await GdriveFoto.UploadAsync(@"C:\\Users\\Ushanka\\OneDrive\\Pictures\\Screenshots 1\\Screenshot 2026-11-13 102356.png");

                Console.WriteLine("P Sukses!");
                Console.WriteLine("FileID: " + fileId);
                Console.WriteLine("Cek di: https://drive.google.com/file/d/" + fileId + "/view");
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