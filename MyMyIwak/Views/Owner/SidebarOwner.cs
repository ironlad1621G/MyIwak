using System;
using System.Drawing;
using System.Windows.Forms;

namespace MyMyIwak.Views
{
    public partial class SidebarOwner : UserControl
    {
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
            if (asal != null && asal.GetType() == tujuan.GetType())
            {
                tujuan.Dispose();
                return;
            }
            AppServices.GantiHalaman(tujuan);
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
            if (AppServices.Auth.SudahLogin)
                AppServices.Auth.Logout();
            AppServices.GantiHalaman(new FormTampilanAwal());
        }
    }
}