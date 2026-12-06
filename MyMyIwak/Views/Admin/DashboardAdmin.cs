using System;
using System.Linq;
using System.Windows.Forms;
using MyMyIwak.Models;

namespace MyMyIwak.Views.Admin
{
    public partial class DashboardAdmin : Form
    {
        public DashboardAdmin()
        {
            InitializeComponent();
            Text = "MyIwak - Dashboard Admin";
            StartPosition = FormStartPosition.CenterScreen;

            Load += (s, e) => MuatRingkasan();
        }

        private void MuatRingkasan()
        {
            var katalog = AppServices.Ikan.Katalog();
            var custs = AppServices.AkunRepo.AmbilByRole(Role.Customer);

            var trxById = new Dictionary<int, Models.Transaksi>();
            foreach (var c in custs)
            {
                foreach (var t in AppServices.TransaksiRepo.AmbilByAkun(c.Id_akun))
                    trxById[t.IdTransaksi] = t;
            }

            var peranCache = new Dictionary<int, Role?>();
            foreach (var c in custs)
                peranCache[c.Id_akun] = c.Role;

            int totalKomentar = 0;
            foreach (var i in katalog)
            {
                foreach (var k in AppServices.Komentar.DaftarKomentar(i.Id_ikan))
                {
                    if (!peranCache.TryGetValue(k.Id_akun, out var rolePenulis))
                    {
                        rolePenulis = AppServices.AkunRepo.AmbilById(k.Id_akun)?.Role;
                        peranCache[k.Id_akun] = rolePenulis;
                    }
                    if (rolePenulis == Role.Customer)
                        totalKomentar++;
                }
            }

            var semuaKirim = AppServices.PengirimanRepo
                .AmbilByStatus(StatusPengiriman.Menunggu)
                .Concat(AppServices.PengirimanRepo.AmbilByStatus(StatusPengiriman.Dikemas))
                .Concat(AppServices.PengirimanRepo.AmbilByStatus(StatusPengiriman.Dikirim))
                .Concat(AppServices.PengirimanRepo.AmbilByStatus(StatusPengiriman.Diterima));

            int totalKirim = semuaKirim.Count(p =>
            {
                if (!trxById.TryGetValue(p.IdTransaksi, out var trx))
                    trx = AppServices.TransaksiRepo.AmbilById(p.IdTransaksi);
                return trx != null && trx.StatusPembayaran == StatusPembayaran.Lunas;
            });

            label2.Text = katalog.Count.ToString();
            label4.Text = totalKirim.ToString();
            label6.Text = totalKomentar.ToString();
            label8.Text = trxById.Count.ToString();
        }

        private void panel1_Paint(object sender, PaintEventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
    }
}