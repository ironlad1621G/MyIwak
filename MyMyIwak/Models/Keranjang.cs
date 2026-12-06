using System;

namespace MyMyIwak.Models
{
    internal class Keranjang
    {
        private int id_ikan;
        private int id_akun;
        private int jumlah;

        public int Id_keranjang { get; private set; }

        public int Id_ikan
        {
            get { return id_ikan; }
            private set { id_ikan = value; }
        }

        public int Id_akun
        {
            get { return id_akun; }
            private set { id_akun = value; }
        }

        public int Jumlah
        {
            get { return jumlah; }
            private set
            {
                if (value > 0)
                {
                    jumlah = value;
                }
                else
                {
                    throw new ArgumentException("Jumlah harus lebih dari 0");
                }
            }
        }

        public Keranjang(int id_keranjang, int id_ikan, int id_akun, int jumlah)
        {
            if (id_keranjang < 0)
            {
                throw new ArgumentException("ID tidak boleh negatif");
            }

            Id_keranjang = id_keranjang;
            Id_ikan = id_ikan;
            Id_akun = id_akun;
            Jumlah = jumlah;
        }

        public void TambahJumlah(int jumlah)
        {
            if (jumlah > 0)
            {
                Jumlah += jumlah;
            }
            else
            {
                throw new ArgumentException("Jumlah harus lebih dari 0");
            }
        }

        public void KurangiJumlah(int jumlah)
        {
            if (jumlah > 0 && Jumlah - jumlah > 0)
            {
                Jumlah -= jumlah;
            }
            else
            {
                throw new ArgumentException("Jumlah pengurangan harus lebih dari 0 dan sisa harus lebih dari 0.");
            }
        }

        public string Deskripsikan()
        {
            return $"Keranjang #{Id_keranjang}: akun #{Id_akun}, ikan #{Id_ikan} x{Jumlah}";
        }

        public override string ToString()
        {
            return Deskripsikan();
        }
    }
}