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
            Activated += (s, e) => MuatRingkasan();
        }

        private void MuatRingkasan()
        {
            var katalog = AppServices.Ikan.Katalog();
            int totalKomentar = 0;

            foreach (var i in katalog)
            {
                var komens = AppServices.Komentar.DaftarKomentar(i.Id_ikan);
                foreach (var k in komens)
                {
                    var penulis = AppServices.AkunRepo.AmbilById(k.Id_akun);
                    if (penulis?.Role == Role.Customer)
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
                var trx = AppServices.TransaksiRepo.AmbilById(p.IdTransaksi);
                return trx != null && trx.StatusPembayaran == StatusPembayaran.Lunas;
            });

            int totalTrx = AppServices.AkunRepo
                .AmbilByRole(Role.Customer)
                .Sum(c => AppServices.TransaksiRepo.AmbilByAkun(c.Id_akun).Count);

            label2.Text = katalog.Count.ToString();
            label4.Text = totalKirim.ToString();
            label6.Text = totalKomentar.ToString();
            label8.Text = totalTrx.ToString();
        }

        private void panel1_Paint(object sender, PaintEventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
    }
}