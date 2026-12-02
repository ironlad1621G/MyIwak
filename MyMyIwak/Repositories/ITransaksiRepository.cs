using MyMyIwak.Models;

namespace MyMyIwak.Repositories
{
    public interface ITransaksiRepository
    {
        int IdBerikutnya();
        Transaksi? AmbilById(int id_transaksi);
        List<Transaksi> AmbilByAkun(int id_akun);
        List<Transaksi> AmbilMenungguValidasi();
        void BuatPesanan(Transaksi transaksi, Pengiriman pengiriman);
        void UpdateStatus(Transaksi transaksi);
    }
}
