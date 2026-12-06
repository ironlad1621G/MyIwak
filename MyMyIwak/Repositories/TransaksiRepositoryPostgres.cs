using MyMyIwak.Database;
using MyMyIwak.Models;
using Npgsql;

namespace MyMyIwak.Repositories
{
    internal sealed class TransaksiRepositoryPostgres : PostgresRepositoryBase, ITransaksiRepository
    {
        public TransaksiRepositoryPostgres(DbConn db) : base(db) { }
        public int IdBerikutnya() => NextId(Db, "transaksi", "id_transaksi");

        public Transaksi? AmbilById(int id_transaksi)
        {
            var hasil = AmbilDaftar("SELECT id_transaksi,id_akun,tanggal,metode_pembayaran,status_pembayaran,total_bayar,sudah_ulas,bukti_bayar FROM transaksi WHERE id_transaksi=@id", id_transaksi);
            return hasil.Count == 0 ? null : hasil[0];
        }

        public List<Transaksi> AmbilByAkun(int id_akun) =>
            AmbilDaftar("SELECT id_transaksi,id_akun,tanggal,metode_pembayaran,status_pembayaran,total_bayar,sudah_ulas,bukti_bayar FROM transaksi WHERE id_akun=@id ORDER BY tanggal DESC", id_akun);

        public List<Transaksi> AmbilMenungguValidasi() =>
            AmbilDaftar("SELECT id_transaksi,id_akun,tanggal,metode_pembayaran,status_pembayaran,total_bayar,sudah_ulas,bukti_bayar FROM transaksi WHERE status_pembayaran=@status ORDER BY tanggal", (int?)null, StatusPembayaran.Menunggu.ToString());

        public void BuatPesanan(Transaksi transaksi, Pengiriman pengiriman)
        {
            using var conn = GetConnection();
            conn.Open();
            using var tx = conn.BeginTransaction();
            try
            {
                using (var cmd = new NpgsqlCommand(
                    "INSERT INTO transaksi(id_transaksi,id_akun,tanggal,metode_pembayaran,status_pembayaran,total_bayar,sudah_ulas,bukti_bayar) VALUES(@id,@akun,@tanggal,@metode,@status,@total,@ulas,@bukti)", conn, tx))
                {
                    cmd.Parameters.AddWithValue("id", transaksi.IdTransaksi);
                    cmd.Parameters.AddWithValue("akun", transaksi.IdAkun);
                    cmd.Parameters.AddWithValue("tanggal", transaksi.Tanggal);
                    cmd.Parameters.AddWithValue("metode", transaksi.MetodePembayaran.ToString());
                    cmd.Parameters.AddWithValue("status", transaksi.StatusPembayaran.ToString());
                    cmd.Parameters.AddWithValue("total", transaksi.TotalPembayaran);
                    cmd.Parameters.AddWithValue("ulas", transaksi.SudahUlas);
                    cmd.Parameters.AddWithValue("bukti", (object?)transaksi.BuktiBayar ?? DBNull.Value);
                    cmd.ExecuteNonQuery();
                }

                foreach (var detail in transaksi.Detail)
                {
                    using (var stok = new NpgsqlCommand(
                        "UPDATE ikan SET stok=stok-@jumlah WHERE id_ikan=@ikan AND is_active=TRUE AND stok>=@jumlah", conn, tx))
                    {
                        stok.Parameters.AddWithValue("jumlah", detail.Jumlah);
                        stok.Parameters.AddWithValue("ikan", detail.IdIkan);
                        if (stok.ExecuteNonQuery() != 1)
                            throw new InvalidOperationException($"Stok ikan #{detail.IdIkan} berubah atau tidak mencukupi.");
                    }

                    using var baris = new NpgsqlCommand(
                        "INSERT INTO detail_transaksi(id_transaksi,id_ikan,jumlah,harga_satuan) VALUES(@transaksi,@ikan,@jumlah,@harga)", conn, tx);
                    baris.Parameters.AddWithValue("transaksi", transaksi.IdTransaksi);
                    baris.Parameters.AddWithValue("ikan", detail.IdIkan);
                    baris.Parameters.AddWithValue("jumlah", detail.Jumlah);
                    baris.Parameters.AddWithValue("harga", detail.HargaSatuan);
                    baris.ExecuteNonQuery();
                }

                using (var cmd = new NpgsqlCommand(
                    "INSERT INTO pengiriman(id_pengiriman,id_transaksi,id_layanan,nama_penerima,no_telepon,alamat_tujuan,ongkir,status,waktu_kirim,waktu_diterima) VALUES(@id,@transaksi,@layanan,@nama,@hp,@alamat,@ongkir,@status,@kirim,@diterima)", conn, tx))
                {
                    IsiParameterPengiriman(cmd, pengiriman);
                    cmd.ExecuteNonQuery();
                }

                tx.Commit();
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        public void UpdateStatus(Transaksi transaksi)
        {
            using var conn = GetConnection(); conn.Open();
            using var cmd = new NpgsqlCommand("UPDATE transaksi SET status_pembayaran=@status, sudah_ulas=@ulas WHERE id_transaksi=@id", conn);
            cmd.Parameters.AddWithValue("status", transaksi.StatusPembayaran.ToString());
            cmd.Parameters.AddWithValue("ulas", transaksi.SudahUlas);
            cmd.Parameters.AddWithValue("id", transaksi.IdTransaksi);
            if (cmd.ExecuteNonQuery() != 1) throw new InvalidOperationException("Transaksi tidak ditemukan saat status diperbarui.");
        }

        private List<Transaksi> AmbilDaftar(string sql, int? id, string? status = null)
        {
            var hasil = new List<Transaksi>();
            using var conn = GetConnection(); conn.Open();
            using (var cmd = new NpgsqlCommand(sql, conn))
            {
                if (id.HasValue) cmd.Parameters.AddWithValue("id", id.Value);
                if (status != null) cmd.Parameters.AddWithValue("status", status);
                using var r = cmd.ExecuteReader();
                while (r.Read())
                {
                    hasil.Add(new Transaksi(
                        r.GetInt32(0), r.GetInt32(1), r.GetDateTime(2),
                        BacaMetode(r.GetString(3)),
                        Enum.Parse<StatusPembayaran>(r.GetString(4), true),
                        r.GetInt64(5),
                        !r.IsDBNull(6) && r.GetBoolean(6),
                        r.IsDBNull(7) ? null : r.GetString(7)));
                }
            }

            foreach (var transaksi in hasil)
            {
                using var cmd = new NpgsqlCommand(
                    "SELECT id_detail_transaksi,id_transaksi,id_ikan,jumlah,harga_satuan FROM detail_transaksi WHERE id_transaksi=@id ORDER BY id_detail_transaksi", conn);
                cmd.Parameters.AddWithValue("id", transaksi.IdTransaksi);
                using var r = cmd.ExecuteReader();
                while (r.Read())
                    transaksi.TambahDetail(new Detailtransaksi(r.GetInt32(0), r.GetInt32(1), r.GetInt32(2), r.GetInt32(3), r.GetInt64(4)));
            }
            return hasil;
        }

        private static void IsiParameterPengiriman(NpgsqlCommand c, Pengiriman p)
        {
            c.Parameters.AddWithValue("id", p.IdPengiriman);
            c.Parameters.AddWithValue("transaksi", p.IdTransaksi);
            c.Parameters.AddWithValue("layanan", p.IdLayanan);
            c.Parameters.AddWithValue("nama", p.NamaPenerima);
            c.Parameters.AddWithValue("hp", p.NoTelepon);
            c.Parameters.AddWithValue("alamat", p.AlamatTujuan);
            c.Parameters.AddWithValue("ongkir", p.Ongkir);
            c.Parameters.AddWithValue("status", p.Status.ToString());
            c.Parameters.AddWithValue("kirim", (object?)p.WaktuKirim ?? DBNull.Value);
            c.Parameters.AddWithValue("diterima", (object?)p.WaktuDiterima ?? DBNull.Value);
        }

        private static MetodePembayaran BacaMetode(string value) => value.Trim().ToLowerInvariant() switch
        {
            "transfer" or "transferbank" or "transfer bank" => MetodePembayaran.TransferBank,
            "e-wallet" or "ewallet" => MetodePembayaran.EWallet,
            "qris" => MetodePembayaran.Qris,
            "cod" => MetodePembayaran.COD,
            _ => throw new InvalidOperationException($"Metode pembayaran database tidak dikenal: {value}")
        };
    }
}
