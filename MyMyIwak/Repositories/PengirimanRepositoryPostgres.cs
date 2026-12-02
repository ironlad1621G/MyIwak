using MyMyIwak.Database;
using MyMyIwak.Models;
using Npgsql;

namespace MyMyIwak.Repositories
{
    internal sealed class PengirimanRepositoryPostgres : PostgresRepositoryBase, IPengirimanRepository
    {
        public PengirimanRepositoryPostgres(DbConn db) : base(db) { }
        public int IdBerikutnya() => NextId(Db, "pengiriman", "id_pengiriman");

        public Pengiriman? AmbilByTransaksi(int id_transaksi)
        {
            using var conn = GetConnection(); conn.Open();
            using var cmd = new NpgsqlCommand(
                "SELECT id_pengiriman,id_transaksi,id_layanan,nama_penerima,no_telepon,alamat_tujuan,ongkir,status,waktu_kirim,waktu_diterima FROM pengiriman WHERE id_transaksi=@id",
                conn);
            cmd.Parameters.AddWithValue("id", id_transaksi);
            using var r = cmd.ExecuteReader();
            return r.Read() ? Baca(r) : null;
        }

        public List<Pengiriman> AmbilByStatus(StatusPengiriman status)
        {
            var hasil = new List<Pengiriman>();
            using var conn = GetConnection(); conn.Open();
            using var cmd = new NpgsqlCommand(
                "SELECT id_pengiriman,id_transaksi,id_layanan,nama_penerima,no_telepon,alamat_tujuan,ongkir,status,waktu_kirim,waktu_diterima FROM pengiriman WHERE LOWER(status)=LOWER(@status) ORDER BY id_pengiriman",
                conn);
            cmd.Parameters.AddWithValue("status", status.ToString());
            using var r = cmd.ExecuteReader();
            while (r.Read()) hasil.Add(Baca(r));
            return hasil;
        }

        public void Tambah(Pengiriman pengiriman)
        {
            using var conn = GetConnection(); conn.Open();
            using var cmd = new NpgsqlCommand(
                "INSERT INTO pengiriman(id_pengiriman,id_transaksi,id_layanan,nama_penerima,no_telepon,alamat_tujuan,ongkir,status,waktu_kirim,waktu_diterima) VALUES(@id,@transaksi,@layanan,@nama,@hp,@alamat,@ongkir,@status,@kirim,@diterima)",
                conn);
            cmd.Parameters.AddWithValue("id", pengiriman.IdPengiriman);
            cmd.Parameters.AddWithValue("transaksi", pengiriman.IdTransaksi);
            cmd.Parameters.AddWithValue("layanan", pengiriman.IdLayanan);
            cmd.Parameters.AddWithValue("nama", pengiriman.NamaPenerima);
            cmd.Parameters.AddWithValue("hp", pengiriman.NoTelepon);
            cmd.Parameters.AddWithValue("alamat", pengiriman.AlamatTujuan);
            cmd.Parameters.AddWithValue("ongkir", pengiriman.Ongkir);
            cmd.Parameters.AddWithValue("status", pengiriman.Status.ToString());
            cmd.Parameters.AddWithValue("kirim", (object?)pengiriman.WaktuKirim ?? DBNull.Value);
            cmd.Parameters.AddWithValue("diterima", (object?)pengiriman.WaktuDiterima ?? DBNull.Value);
            cmd.ExecuteNonQuery();
        }

        public void UpdateStatus(Pengiriman pengiriman)
        {
            using var conn = GetConnection(); conn.Open();
            using var cmd = new NpgsqlCommand(
                "UPDATE pengiriman SET status=@status,waktu_kirim=@kirim,waktu_diterima=@diterima WHERE id_pengiriman=@id",
                conn);
            cmd.Parameters.AddWithValue("status", pengiriman.Status.ToString());
            cmd.Parameters.AddWithValue("kirim", (object?)pengiriman.WaktuKirim ?? DBNull.Value);
            cmd.Parameters.AddWithValue("diterima", (object?)pengiriman.WaktuDiterima ?? DBNull.Value);
            cmd.Parameters.AddWithValue("id", pengiriman.IdPengiriman);
            if (cmd.ExecuteNonQuery() != 1) throw new InvalidOperationException("Data pengiriman tidak ditemukan.");
        }

        private static Pengiriman Baca(NpgsqlDataReader r) => new(
            r.GetInt32(0), r.GetInt32(1), r.GetInt32(2), r.GetString(3), r.GetString(4), r.GetString(5), r.GetInt64(6),
            BacaStatus(r.GetString(7)), r.IsDBNull(8) ? null : r.GetDateTime(8), r.IsDBNull(9) ? null : r.GetDateTime(9));

        private static StatusPengiriman BacaStatus(string value) => value.Trim().ToLowerInvariant() switch
        {
            "diproses" => StatusPengiriman.Dikemas,
            _ => Enum.Parse<StatusPengiriman>(value, true)
        };
    }
}
