using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using MyMyIwak.Database;
using MyMyIwak.Models;

namespace MyMyIwak.Views
{
    public partial class FormDataIkan : Form
    {
        public string? PathFotoLokal { get; private set; }

        public FormDataIkan()
        {
            InitializeComponent();
            btnPilihFoto.Click += btnPilihFoto_Click;
        }

        private void btnPilihFoto_Click(object? sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog
            {
                Title = "Pilih Foto Ikan",
                Filter = "Foto Ikan|*.png;*.jpg;*.jpeg;*.gif;*.webp"
            };

            if (ofd.ShowDialog(this) != DialogResult.OK)
                return;

            PathFotoLokal = ofd.FileName;
            lblNamaFoto.Text = Path.GetFileName(ofd.FileName);
        }

        internal static async Task SimpanFotoJikaDipilihAsync(
            IWin32Window owner,
            Role peran,
            int idIkan,
            string? pathFoto)
        {
            if (string.IsNullOrWhiteSpace(pathFoto))
                return;

            try
            {
                string link = await GdriveFoto.UploadAsync(pathFoto);
                AppServices.Ikan.SimpanFoto(peran, idIkan, link);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    owner,
                    "Data ikan sudah tersimpan, tetapi foto gagal disimpan:\n" + ex.Message,
                    "Peringatan Foto",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void txtJenis_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {

        }

        private void btnBatal_Click(object sender, EventArgs e)
        {

        }

        private void btnPilihFoto_Click_1(object sender, EventArgs e)
        {

        }
    }
}
