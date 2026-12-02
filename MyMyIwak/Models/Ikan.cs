using System;

namespace MyMyIwak.Models
{
    public class Ikan
    {
        private bool is_active;
        private string jenis = "";
        private string warna = "";
        private int umur_bulan;
        private int stok;
        private long harga;
        private string deskripsi = "";

        public int Id_ikan { get; private set; }

        public bool Is_active
        {
            get { return is_active; }
            private set { is_active = value; }
        }

        public string Jenis
        {
            get { return jenis; }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    throw new ArgumentException("Jenis ikan tidak boleh kosong");
                }
                jenis = value;
            }
        }

        public string Warna
        {
            get { return warna; }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    throw new ArgumentException("Warna ikan tidak boleh kosong");
                }
                warna = value;
            }
        }

        public int Umur_bulan
        {
            get { return umur_bulan; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Umur tidak mungkin kurang dari 0");
                }
                umur_bulan = value;
            }
        }

        public int Stok
        {
            get { return stok; }
            private set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Stok tidak boleh kurang dari 0");
                }
                stok = value;
            }
        }

        public long Harga
        {
            get { return harga; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Harga tidak boleh kurang dari 0");
                }
                harga = value;
            }
        }

        public string Deskripsi
        {
            get { return deskripsi; }
            set { deskripsi = value; }
        }

        public Ikan(int id_ikan, string jenis, string warna, int umur_bulan, int stok, long harga, string deskripsi, bool is_active)
        {
            if (id_ikan < 0)
            {
                throw new ArgumentException("ID tidak boleh negatif");
            }

            Id_ikan = id_ikan;
            Is_active = is_active;
            Jenis = jenis;
            Warna = warna;
            Umur_bulan = umur_bulan;
            Stok = stok;
            Harga = harga;
            Deskripsi = deskripsi;
        }

        public void TambahStok(int jumlah)
        {
            if (jumlah <= 0)
            {
                throw new ArgumentException("Jumlah yang ditambahkan harus lebih besar dari 0");
            }
            Stok += jumlah;
        }

        public void KurangiStok(int jumlah)
        {
            if (jumlah <= 0)
            {
                throw new ArgumentException("Jumlah yang dikurangi harus lebih besar dari 0");
            }
            if (Stok - jumlah < 0)
            {
                throw new ArgumentException("Stok tidak boleh kurang dari 0");
            }
            Stok -= jumlah;
        }

        public void Nonaktifkan()
        {
            if (!Is_active)
            {
                throw new InvalidOperationException("Ikan ini sudah dihapus.");
            }
            Is_active = false;
        }

        public void Aktifkan()
        {
            Is_active = true;
        }

        public string Deskripsikan()
        {
            return $"Ikan {Jenis} ({Warna}, {Umur_bulan} bln) - Rp {Harga:N0} - stok {Stok}";
        }

        public override string ToString()
        {
            return Deskripsikan();
        }
    }
}