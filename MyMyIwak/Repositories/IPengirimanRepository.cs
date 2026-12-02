using MyMyIwak.Models;

namespace MyMyIwak.Repositories
{
    public interface IPengirimanRepository
    {
        int IdBerikutnya();
        Pengiriman? AmbilByTransaksi(int id_transaksi);
        void Tambah(Pengiriman pengiriman);
        List<Pengiriman> AmbilByStatus(StatusPengiriman status);
        void UpdateStatus(Pengiriman pengiriman);
    }
}
