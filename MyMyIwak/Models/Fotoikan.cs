using System;

namespace MyMyIwak.Models
{
    internal class FotoIkan
    {
        private int id_ikan;
        private string gambar = "";

        public int Id_foto_ikan { get; private set; }

        public int Id_ikan
        {
            get { return id_ikan; }
            private set { id_ikan = value; }
        }

        public string Gambar
        {
            get { return gambar; }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    throw new ArgumentException("Gambar tidak boleh kosong");
                }
                gambar = value;
            }
        }

        public FotoIkan(int id_foto_ikan, int id_ikan, string gambar)
        {
            if (id_foto_ikan < 0)
            {
                throw new ArgumentException("ID tidak boleh negatif");
            }

            Id_foto_ikan = id_foto_ikan;
            Id_ikan = id_ikan;
            Gambar = gambar;
        }

        public string Deskripsikan()
        {
            return $"Foto #{Id_foto_ikan} untuk ikan #{Id_ikan}: {Gambar}";
        }

        public override string ToString()
        {
            return Deskripsikan();
        }
    }
}