using System;
using System.Windows.Forms;

namespace MyMyIwak.Views
{
    public partial class FormTampilanAwal : Form
    {
        public FormTampilanAwal()
        {
            InitializeComponent();
            Text = "MyIwak";
            StartPosition = FormStartPosition.CenterScreen;
        }

        private void button1_Click(object? sender, EventArgs e)
        {
            AppServices.GantiHalaman(new FormLogin());
        }

        private void button2_Click(object? sender, EventArgs e)
        {
            AppServices.GantiHalaman(new FormDaftar());
        }

        private void FormTampilanAwal_Load(object sender, EventArgs e) { }
    }
}