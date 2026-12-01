using System;
using System.Windows.Forms;

namespace MyMyIwak.Views.Customer
{
    public partial class SidebarCustomer : UserControl
    {
        public SidebarCustomer()
        {
            InitializeComponent();
        }

        private void PindahHalaman(Form tujuan)
        {
            Form? asal = this.FindForm();
            if (asal == null) return;
            if (asal.GetType() == tujuan.GetType())
            {
                tujuan.Dispose();
                return;
            }

            asal.Hide();
            using (tujuan)
            {
                tujuan.ShowDialog(asal);
            }

            if (!AppServices.Auth.SudahLogin)
                asal.Close();
            else
                asal.Show();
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
            if (AppServices.Auth.SudahLogin)
                AppServices.Auth.Logout();
            this.FindForm()?.Close();
        }
    }
}