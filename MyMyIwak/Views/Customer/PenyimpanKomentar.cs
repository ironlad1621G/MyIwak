using System.Collections.Generic;

namespace MyMyIwak.Views.Customer
{
    public class DataKomentar
    {
        public string Nama { get; set; } = "";
        public string Isi { get; set; } = "";
    }

    public static class PenyimpanKomentar
    {
        public static List<DataKomentar> Daftar = new List<DataKomentar>();
    }
}