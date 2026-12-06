using MyMyIwak.Models;
using MyMyIwak.Repositories;


namespace MyMyIwak.Controllers
{
    public class TransaksiController
    {
        private readonly ITransaksiRepository repository;
        private readonly IIkanRepository? ikanRepo;
        private readonly IPengirimanRepository? pengirimanRepo;

        public TransaksiController(
            ITransaksiRepository repository,
            IIkanRepository? ikanRepo = null,
            IPengirimanRepository? pengirimanRepo = null)
        {
            this.repository = repository;
            this.ikanRepo = ikanRepo;
            this.pengirimanRepo = pengirimanRepo;
        }

        public void BuatPesanan(Role peran, Transaksi transaksi, Pengiriman pengiriman)
        {
            if (peran != Role.Customer)
            {
                throw new UnauthorizedAccessException("Hanya Customer yang bisa membuat pesanan.");
            }
            if (transaksi == null)
            {
                throw new ArgumentNullException(nameof(transaksi));
            }
            if (pengiriman == null)
            {
                throw new ArgumentNullException(nameof(pengiriman));
            }

            repository.BuatPesanan(transaksi, pengiriman);
        }

        public void ValidasiPembayaran(Role peran, int id_transaksi)
        {
            if (peran != Role.Admin)
            {
                throw new UnauthorizedAccessException("Hanya Admin yang bisa memvalidasi pembayaran.");
            }
            Transaksi? transaksi = repository.AmbilById(id_transaksi);
            if(transaksi == null)
            {
                throw new InvalidOperationException("Transaksi Tidak Ditemukan");
            }
            transaksi.Lunasi(DateTime.Now);
            repository.UpdateStatus(transaksi);
        }

        public void TolakPembayaran(Role peran, int id_transaksi)
        {
            if (peran != Role.Admin)
            {
                throw new UnauthorizedAccessException("Hanya Admin yang bisa menolak pembayaran.");
            }
            Transaksi? transaksi = repository.AmbilById(id_transaksi);
            if (transaksi == null)
            {
                throw new InvalidOperationException("Transaksi Tidak Ditemukan");
            }
            transaksi.Tolak();
            repository.UpdateStatus(transaksi);

            if (ikanRepo != null)
            {
                foreach (var detail in transaksi.Detail)
                {
                    var ikan = ikanRepo.AmbilById(detail.IdIkan);
                    if (ikan != null)
                    {
                        ikan.TambahStok(detail.Jumlah);
                        ikanRepo.Update(ikan);
                    }
                }
            }

            if (pengirimanRepo != null)
            {
                var pengiriman = pengirimanRepo.AmbilByTransaksi(id_transaksi);
                if (pengiriman != null && pengiriman.Status == StatusPengiriman.Menunggu)
                {
                    pengiriman.Batalkan();
                    pengirimanRepo.UpdateStatus(pengiriman);
                }
            }
        }

        public void TandaiSudahUlas(Role peran, int id_akun, int id_transaksi)
        {
            if (peran != Role.Customer)
            {
                throw new UnauthorizedAccessException("Hanya Customer yang bisa memberi ulasan.");
            }
            Transaksi? transaksi = repository.AmbilById(id_transaksi);
            if (transaksi == null)
            {
                throw new InvalidOperationException("Transaksi tidak ditemukan.");
            }
            if (transaksi.IdAkun != id_akun)
            {
                throw new UnauthorizedAccessException("Ini bukan pesananmu.");
            }
            transaksi.TandaiSudahUlas();
            repository.UpdateStatus(transaksi);
        }
        public List<Transaksi> DaftarMenungguValidasi(Role peran)
        {
            if (peran != Role.Admin)
            {
                throw new UnauthorizedAccessException("Hanya Admin yang bisa melihat daftar validasi.");
            }

            return repository.AmbilMenungguValidasi();
        }
        public List<Transaksi> RiwayatSaya(Role peran, int id_akun)
        {
            if (peran != Role.Customer)
            {
                throw new UnauthorizedAccessException("Hanya Customer yang punya riwayat belanja");
            }
            return repository.AmbilByAkun(id_akun);
        }
    }
}