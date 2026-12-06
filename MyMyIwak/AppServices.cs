using System.Windows.Forms;
using MyMyIwak.Controllers;
using MyMyIwak.Database;
using MyMyIwak.Models;
using MyMyIwak.Repositories;

namespace MyMyIwak
{
    internal static class AppServices
    {
        private static ApplicationContext? konteks;

        public static IAkunRepository AkunRepo { get; }
        public static IIkanRepository IkanRepo { get; }
        public static IKeranjangRepository KeranjangRepo { get; }
        public static IKomentarRepository KomentarRepo { get; }
        public static ILayananPengirimanRepository LayananRepo { get; }
        public static ITransaksiRepository TransaksiRepo { get; }
        public static IPengirimanRepository PengirimanRepo { get; }
        public static IFotoIkanRepositories FotoIkanRepo { get; }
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
            DbInit.CreateTables();

            var db = new DbConn();
            FotoIkanRepo = new FotoIkanRepositoriesPostgres(db);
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
            Ikan = new IkanController(IkanRepo, FotoIkanRepo);
            Keranjang = new KeranjangController(KeranjangRepo, IkanRepo, LayananRepo);
            Komentar = new KomentarController(KomentarRepo, IkanRepo);
            Transaksi = new TransaksiController(TransaksiRepo, IkanRepo, PengirimanRepo);
            Pengiriman = new PengirimanController(PengirimanRepo, TransaksiRepo);

            IsiDataAwal();
        }

        public static ApplicationContext JalankanAplikasi()
        {
            var awal = new Views.FormTampilanAwal();
            konteks = new ApplicationContext(awal);
            konteks.ThreadExit += (s, e) =>
            {
                if (Auth.SudahLogin)
                    Auth.Logout();
            };
            return konteks;
        }

        public static void GantiHalaman(Form halamanBaru)
        {
            if (konteks == null)
            {
                halamanBaru.Show();
                return;
            }

            Form? lama = konteks.MainForm;
            if (lama != null && lama.GetType() == halamanBaru.GetType())
            {
                halamanBaru.Dispose();
                return;
            }

            if (lama != null)
            {
                var st = lama.WindowState;
                if (st == FormWindowState.Minimized)
                    st = FormWindowState.Normal;

                halamanBaru.StartPosition = FormStartPosition.Manual;
                halamanBaru.Bounds = st == FormWindowState.Normal
                    ? lama.Bounds
                    : lama.RestoreBounds;
                halamanBaru.WindowState = st;
            }

            konteks.MainForm = halamanBaru;
            halamanBaru.Show();
            lama?.Close();
        }

        public static DialogResult BukaDialogPenuh(Form asal, Form dialog)
        {
            var st = asal.WindowState;
            if (st == FormWindowState.Minimized)
                st = FormWindowState.Normal;

            dialog.StartPosition = FormStartPosition.Manual;
            dialog.Bounds = st == FormWindowState.Normal
                ? asal.Bounds
                : asal.RestoreBounds;
            dialog.WindowState = st;

            if (!asal.Modal && konteks?.MainForm == asal)
            {
                dialog.ShowInTaskbar = true;
                asal.Hide();
                try
                {
                    return dialog.ShowDialog();
                }
                finally
                {
                    if (!asal.IsDisposed)
                        asal.Show();
                }
            }

            dialog.ShowInTaskbar = false;
            return dialog.ShowDialog(asal);
        }

        private static void IsiDataAwal()
        {
            if (Setup.PerluSetup())
            {
                Owner owner = Setup.BuatOwnerPertama(
                    "owner",
                    "Pak Owner",
                    "owner123",
                    "081111111111",
                    "Surabaya");

                if (AkunRepo.AmbilByUsername("admin") == null)
                {
                    Akun.TambahAdmin(
                        owner,
                        "admin",
                        "Admin MyIwak",
                        "admin123",
                        "082222222222",
                        "Surabaya");
                }

                if (AkunRepo.AmbilByUsername("customer") == null)
                {
                    Auth.Register(
                        "customer",
                        "Budi Santoso",
                        "cust123",
                        "083333333333",
                        "Sidoarjo");
                }
            }

            if (LayananRepo.AmbilSemua().Count == 0)
            {
                LayananRepo.Tambah(new Layananpengiriman(1, "Reguler", 20000, "2-3 hari"));
                LayananRepo.Tambah(new Layananpengiriman(2, "Kilat", 45000, "1 hari"));
            }

            if (Ikan.Katalog().Count == 0)
            {
                int id = 1;
                while (IkanRepo.AmbilById(id) != null)
                    id++;
                Ikan.TambahIkan(
                    Role.Owner,
                    new Ikan(
                        id++,
                        "Ikan Cupang Biru",
                        "Biru",
                        3,
                        10,
                        25000,
                        "Cupang halfmoon warna biru cerah.",
                        true));
                while (IkanRepo.AmbilById(id) != null)
                    id++;
                Ikan.TambahIkan(
                    Role.Owner,
                    new Ikan(
                        id++,
                        "Ikan Cupang Hijau",
                        "Hijau",
                        3,
                        8,
                        35000,
                        "Cupang plakat warna hijau metalik.",
                        true));
                while (IkanRepo.AmbilById(id) != null)
                    id++;
                Ikan.TambahIkan(
                    Role.Owner,
                    new Ikan(
                        id,
                        "Ikan Cupang Orange",
                        "Orange",
                        4,
                        5,
                        45000,
                        "Cupang koi warna orange terang.",
                        true));
            }
        }
    }
}