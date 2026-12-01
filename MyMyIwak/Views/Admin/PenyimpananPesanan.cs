using System.Collections.Generic;

namespace MyMyIwak.Views.Admin
{
    public class DataPesanan
    {
        public string Id { get; set; } =
        "";
        public string Customer
        {
            get; set;
        } = "";
        public string Tanggal { get; set; }
        = "";
        public string Status { get; set; }
        = "";
    }

    internal class PenyimpananPesanan
    {
        public static List<DataPesanan>
        Daftar
        { get; } = new
        List<DataPesanan>();
    }
}