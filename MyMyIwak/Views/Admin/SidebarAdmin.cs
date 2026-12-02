using System;
using System.Drawing;
using System.Windows.Forms;

namespace MyMyIwak.Views.Admin
{
    public partial class SidebarAdmin : UserControl
    {
        private static Form? antreanHalaman;

        public SidebarAdmin()
        {
            InitializeComponent();
            btnDashboard.Click += (s, e) => PindahHalaman(new DashboardAdmin());
            btnKelolaInventarisIkan.Click += (s, e) => PindahHalaman(new KelolaInventarisIkan());
            btnTransaksi.Click += (s, e) => PindahHalaman(new Transaksi());
            btnKomentar.Click += (s, e) => PindahHalaman(new Komentar());
            btnPengiriman.Click += (s, e) => PindahHalaman(new Pengiriman());
            btnLogout.Click += btnLogout_Click;

            Load += (s, e) => TandaiMenuAktif();
        }

        private void TandaiMenuAktif()
        {
            Form? f = FindForm();
            if (f == null) return;

            AturTombol(btnDashboard, f is DashboardAdmin);
            AturTombol(btnKelolaInventarisIkan, f is KelolaInventarisIkan);
            AturTombol(btnTransaksi, f is Transaksi);
            AturTombol(btnKomentar, f is Komentar);
            AturTombol(btnPengiriman, f is Pengiriman);
        }

        private static void AturTombol(Button btn, bool aktif)
        {
            btn.Cursor = Cursors.Hand;
            btn.BackColor = aktif
                ? Color.FromArgb(219, 238, 255)
                : Color.White;
            btn.Font = new Font(
                "Segoe UI",
                20.25F,
                aktif ? FontStyle.Bold : FontStyle.Regular);
        }

        private void PindahHalaman(Form tujuan)
        {
            Form? asal = FindForm();
            if (asal == null || asal.GetType() == tujuan.GetType())
            {
                tujuan.Dispose();
                return;
            }

            if (asal is not DashboardAdmin)
            {
                if (tujuan is DashboardAdmin)
                {
                    tujuan.Dispose();
                    antreanHalaman = null;
                }
                else
                {
                    antreanHalaman = tujuan;
                }
                asal.Close();
                return;
            }

            Form? buka = tujuan;
            while (buka != null)
            {
                antreanHalaman = null;
                using (buka)
                {
                    buka.ShowDialog(asal);
                }
                if (!AppServices.Auth.SudahLogin)
                {
                    antreanHalaman?.Dispose();
                    antreanHalaman = null;
                    asal.Close();
                    return;
                }
                buka = antreanHalaman;
            }
        }

        private void btnLogout_Click(object? sender, EventArgs e)
        {
            antreanHalaman?.Dispose();
            antreanHalaman = null;
            if (AppServices.Auth.SudahLogin)
                AppServices.Auth.Logout();
            FindForm()?.Close();
        }
    }
}