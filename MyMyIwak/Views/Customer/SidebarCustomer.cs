using System;
using System.Drawing;
using System.Windows.Forms;

namespace MyMyIwak.Views.Customer
{
    public partial class SidebarCustomer : UserControl
    {
        private static Form? antreanHalaman;

        public SidebarCustomer()
        {
            InitializeComponent();
            Load += (s, e) => TandaiMenuAktif();
        }

        private void TandaiMenuAktif()
        {
            Form? f = FindForm();
            if (f == null) return;

            AturTombol(btnDashboard, f is dashboardcustomer);
            AturTombol(btnKeranjang, f is Keranjang);
            AturTombol(btnRiwayatTransaksi, f is RiwayatTransaksi);
            AturTombol(btnProfilSaya, f is ProfilSaya);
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

            if (asal is not dashboardcustomer)
            {
                if (tujuan is dashboardcustomer)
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

        private void sidebar1_Load(object sender, EventArgs e) { }

        private void btnDashboard_Click(object sender, EventArgs e) =>
            PindahHalaman(new dashboardcustomer());

        private void btnKeranjang_Click(object sender, EventArgs e) =>
            PindahHalaman(new Keranjang());

        private void btnRiwayatTransaksi_Click(object sender, EventArgs e) =>
            PindahHalaman(new RiwayatTransaksi());

        private void btnProfilSaya_Click(object sender, EventArgs e) =>
            PindahHalaman(new ProfilSaya());

        private void btnLogout_Click(object sender, EventArgs e)
        {
            antreanHalaman?.Dispose();
            antreanHalaman = null;
            if (AppServices.Auth.SudahLogin)
                AppServices.Auth.Logout();
            FindForm()?.Close();
        }
    }
}