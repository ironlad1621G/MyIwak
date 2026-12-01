using System;
using System.Windows.Forms;

namespace MyMyIwak.Views
{
    public partial class SidebarOwner : UserControl
    {
        public SidebarOwner()
        {
            InitializeComponent();
        }

        private void PindahHalaman(Form formTujuan)
        {
            Form? asal = this.FindForm();
            if (asal == null) return;
            if (asal.GetType() == formTujuan.GetType())
            {
                formTujuan.Dispose();
                return;
            }

            asal.Hide();
            using (formTujuan)
            {
                formTujuan.ShowDialog(asal);
            }

            if (!AppServices.Auth.SudahLogin)
                asal.Close();
            else
                asal.Show();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            PindahHalaman(new FormDashboardOwner());
        }

        private void btnKelolaAkunAdmin_Click(object sender, EventArgs e)
        {
            PindahHalaman(new Owner.FormKelolaAkunAdmin());
        }

        private void btnKelolaInventarisIkan_Click(object sender, EventArgs e)
        {
            PindahHalaman(new Owner.FormKelolaInventarisIkan());
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (AppServices.Auth.SudahLogin)
                AppServices.Auth.Logout();

            this.FindForm()?.Close();
        }
    }
}
