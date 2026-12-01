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
            this.Load += (s, e) => MuatRingkasan();
            this.Activated += (s, e) => MuatRingkasan();
        }

        private void MuatRingkasan()
        {
            var katalog = AppServices.Ikan.Katalog();
            int totalKomentar = katalog.Sum(i =>
                AppServices.Komentar.DaftarKomentar(i.Id_ikan).Count);

            int totalKirim =
                AppServices.PengirimanRepo.AmbilByStatus(StatusPengiriman.Menunggu).Count
                + AppServices.PengirimanRepo.AmbilByStatus(StatusPengiriman.Dikemas).Count
                + AppServices.PengirimanRepo.AmbilByStatus(StatusPengiriman.Dikirim).Count
                + AppServices.PengirimanRepo.AmbilByStatus(StatusPengiriman.Diterima).Count;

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