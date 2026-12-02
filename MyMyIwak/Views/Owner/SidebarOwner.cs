using System;
using System.Drawing;
using System.Windows.Forms;

namespace MyMyIwak.Views
{
    public partial class SidebarOwner : UserControl
    {
        private static Form? antreanHalaman;

        public SidebarOwner()
        {
            InitializeComponent();
            Load += (s, e) => TandaiMenuAktif();
        }

        private void TandaiMenuAktif()
        {
            Form? f = FindForm();
            if (f == null) return;

            AturTombol(btnDashboard, f is FormDashboardOwner);
            AturTombol(btnKelolaAkunAdmin, f is Owner.FormKelolaAkunAdmin);
            AturTombol(btnKelolaInventarisIkan, f is Owner.FormKelolaInventarisIkan);
        }

        private static void AturTombol(Button btn, bool aktif)
        {
            btn.UseVisualStyleBackColor = false;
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

            if (asal is not FormDashboardOwner)
            {
                if (tujuan is FormDashboardOwner)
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

        private void panel1_Paint(object sender, PaintEventArgs e) { }

        private void btnDashboard_Click(object sender, EventArgs e) =>
            PindahHalaman(new FormDashboardOwner());

        private void btnKelolaAkunAdmin_Click(object sender, EventArgs e) =>
            PindahHalaman(new Owner.FormKelolaAkunAdmin());

        private void btnKelolaInventarisIkan_Click(object sender, EventArgs e) =>
            PindahHalaman(new Owner.FormKelolaInventarisIkan());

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