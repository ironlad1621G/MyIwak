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

                string fileId = await GdriveFoto.UploadAsync(@"C:\Users\lenovo\OneDrive\Pictures\Screenshot 2026-10-01 200002.png");

                Console.WriteLine("P Sukses!");
                Console.WriteLine("FileID: " + fileId);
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