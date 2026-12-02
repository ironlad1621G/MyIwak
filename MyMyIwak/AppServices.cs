using MyMyIwak.Controllers;
using MyMyIwak.Models;
using MyMyIwak.Repositories;
using MyMyIwak.Database;

namespace MyMyIwak
{
    internal static class AppServices
    {
        public static IAkunRepository AkunRepo { get; }
        public static IIkanRepository IkanRepo { get; }
        public static IKeranjangRepository KeranjangRepo { get; }
        public static IKomentarRepository KomentarRepo { get; }
        public static ILayananPengirimanRepository LayananRepo { get; }
        public static ITransaksiRepository TransaksiRepo { get; }
        public static IPengirimanRepository PengirimanRepo { get; }

        public static SetupController Setup { get; }
        public static AuthController Auth { get; }
        public static AkunController Akun { get; }
        public static IkanController Ikan { get; }
        public static KeranjangController Keranjang { get; }
        public static KomentarController Komentar { get; }
        public static TransaksiController Transaksi { get; }
        public static PengirimanController Pengiriman { get; }

        static AppServices()
        {
            // Siapkan tabel (termasuk migrasi ringan) sebelum repository digunakan.
            DbInit.CreateTables();

            var db = new DbConn();
            AkunRepo = new AkunRepositoryPostgres(db);
            IkanRepo = new IkanRepositoryPostgres(db);
            KeranjangRepo = new KeranjangRepositoryPostgres(db);
            KomentarRepo = new KomentarRepositoryPostgres(db);
            LayananRepo = new LayananPengirimanRepositoryPostgres(db);
            TransaksiRepo = new TransaksiRepositoryPostgres(db);
            PengirimanRepo = new PengirimanRepositoryPostgres(db);

            Setup = new SetupController(AkunRepo);
            Auth = new AuthController(AkunRepo);
            Akun = new AkunController(AkunRepo);
            Ikan = new IkanController(IkanRepo);
            Keranjang = new KeranjangController(KeranjangRepo, IkanRepo, LayananRepo);
            Komentar = new KomentarController(KomentarRepo, IkanRepo);
            Transaksi = new TransaksiController(TransaksiRepo);
            Pengiriman = new PengirimanController(PengirimanRepo, TransaksiRepo);

            IsiDataAwal();
        }

        private static void IsiDataAwal()
        {
            // Akun contoh hanya dibuat ketika database belum memiliki Owner.
            if (Setup.PerluSetup())
            {
                Owner owner = Setup.BuatOwnerPertama("owner", "Pak Owner", "owner123", "081111111111", "Surabaya");
                Akun.TambahAdmin(owner, "admin", "Admin MyIwak", "admin123", "082222222222", "Surabaya");
                Auth.Register("customer", "Budi Santoso", "cust123", "083333333333", "Sidoarjo");
            }

            if (LayananRepo.AmbilSemua().Count == 0)
            {
                LayananRepo.Tambah(new Layananpengiriman(1, "Reguler", 20000, "2-3 hari"));
                LayananRepo.Tambah(new Layananpengiriman(2, "Kilat", 45000, "1 hari"));
            }

            if (Ikan.Katalog().Count == 0)
            {
                int id = 1;
                while (IkanRepo.AmbilById(id) != null) id++;
                Ikan.TambahIkan(Role.Owner, new Ikan(id++, "Ikan Cupang Biru", "Biru", 3, 10, 25000, "Cupang halfmoon warna biru cerah.", true));
                while (IkanRepo.AmbilById(id) != null) id++;
                Ikan.TambahIkan(Role.Owner, new Ikan(id++, "Ikan Cupang Hijau", "Hijau", 3, 8, 35000, "Cupang plakat warna hijau metalik.", true));
                while (IkanRepo.AmbilById(id) != null) id++;
                Ikan.TambahIkan(Role.Owner, new Ikan(id, "Ikan Cupang Orange", "Orange", 4, 5, 45000, "Cupang koi warna orange terang.", true));
            }
        }
    }
}
