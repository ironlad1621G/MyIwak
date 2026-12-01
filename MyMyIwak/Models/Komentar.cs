using System;

namespace MyMyIwak.Models
{
    internal class Komentar
    {
        private int id_akun;
        private int id_ikan;
        private string isi = "";
        private DateTime waktu_komentar;

        public int Id_komentar { get; private set; }

        public bool Is_active { get; private set; }

        public int Id_akun
        {
            get { return id_akun; }
            private set { id_akun = value; }
        }

        public int Id_ikan
        {
            get { return id_ikan; }
            private set { id_ikan = value; }
        }

        public string Isi
        {
            get { return isi; }
            private set
            {
                if (string.IsNullOrEmpty(value))
                {
                    throw new ArgumentException("Komentar tidak boleh kosong");
                }
                isi = value;
            }
        }

        public DateTime Waktu_komentar
        {
            get { return waktu_komentar; }
            private set { waktu_komentar = value; }
        }

        public Komentar(int id_komentar, int id_akun, int id_ikan, string komentar, DateTime waktu_komentar, bool is_active)
        {
            if (id_komentar < 0)
            {
                throw new ArgumentException("ID tidak boleh negatif");
            }

            Id_komentar = id_komentar;
            Is_active = is_active;
            Id_akun = id_akun;
            Id_ikan = id_ikan;
            Isi = komentar;
            Waktu_komentar = waktu_komentar;
        }

        public void Nonaktifkan()
        {
            Is_active = false;
        }

        public void Aktifkan()
        {
            Is_active = true;
        }

        public void UpdateKomentar(string komentar)
        {
            Isi = komentar;
            Waktu_komentar = DateTime.Now;
        }

        public void HapusKomentar()
        {
            Nonaktifkan();
        }

        public string Deskripsikan()
        {
            return $"Komentar #{Id_komentar} oleh akun #{Id_akun} ({Waktu_komentar:dd/MM/yyyy HH:mm}): {Isi}";
        }

        public override string ToString()
        {
            return Deskripsikan();
        }
    }
}