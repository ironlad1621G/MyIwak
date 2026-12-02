using MyMyIwak.Database;
using MyMyIwak.Models;
using Npgsql;

namespace MyMyIwak.Repositories
{
    internal sealed class IkanRepositoryPostgres : PostgresRepositoryBase, IIkanRepository
    {
        public IkanRepositoryPostgres(DbConn db) : base(db) { }

        public List<Ikan> AmbilSemuaAktif()
        {
            var hasil = new List<Ikan>();
            using var conn = GetConnection();
            conn.Open();
            using var cmd = new NpgsqlCommand(
                "SELECT id_ikan, jenis, warna, umur_bulan, stok, harga, deskripsi, is_active FROM ikan WHERE is_active=TRUE ORDER BY id_ikan",
                conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read()) hasil.Add(Baca(reader));
            return hasil;
        }

        public Ikan? AmbilById(int id_ikan)
        {
            using var conn = GetConnection();
            conn.Open();
            using var cmd = new NpgsqlCommand(
                "SELECT id_ikan, jenis, warna, umur_bulan, stok, harga, deskripsi, is_active FROM ikan WHERE id_ikan=@id",
                conn);
            cmd.Parameters.AddWithValue("id", id_ikan);
            using var reader = cmd.ExecuteReader();
            return reader.Read() ? Baca(reader) : null;
        }

        public void Tambah(Ikan ikan)
        {
            using var conn = GetConnection();
            conn.Open();
            using var cmd = new NpgsqlCommand(
                "INSERT INTO ikan (id_ikan, jenis, warna, umur_bulan, stok, harga, deskripsi, is_active) VALUES (@id,@jenis,@warna,@umur,@stok,@harga,@deskripsi,@aktif)",
                conn);
            IsiParameter(cmd, ikan);
            cmd.ExecuteNonQuery();
        }

        public void Update(Ikan ikan)
        {
            using var conn = GetConnection();
            conn.Open();
            using var cmd = new NpgsqlCommand(
                "UPDATE ikan SET jenis=@jenis, warna=@warna, umur_bulan=@umur, stok=@stok, harga=@harga, deskripsi=@deskripsi, is_active=@aktif WHERE id_ikan=@id",
                conn);
            IsiParameter(cmd, ikan);
            if (cmd.ExecuteNonQuery() != 1)
                throw new InvalidOperationException("Data ikan tidak ditemukan saat diperbarui.");
        }

        private static Ikan Baca(NpgsqlDataReader reader) => new(
            reader.GetInt32(0), reader.GetString(1), reader.GetString(2), reader.GetInt32(3),
            reader.GetInt32(4), reader.GetInt64(5), reader.IsDBNull(6) ? "" : reader.GetString(6),
            reader.IsDBNull(7) || reader.GetBoolean(7));

        private static void IsiParameter(NpgsqlCommand cmd, Ikan ikan)
        {
            cmd.Parameters.AddWithValue("id", ikan.Id_ikan);
            cmd.Parameters.AddWithValue("jenis", ikan.Jenis);
            cmd.Parameters.AddWithValue("warna", ikan.Warna);
            cmd.Parameters.AddWithValue("umur", ikan.Umur_bulan);
            cmd.Parameters.AddWithValue("stok", ikan.Stok);
            cmd.Parameters.AddWithValue("harga", ikan.Harga);
            cmd.Parameters.AddWithValue("deskripsi", ikan.Deskripsi ?? "");
            cmd.Parameters.AddWithValue("aktif", ikan.Is_active);
        }
    }
}
