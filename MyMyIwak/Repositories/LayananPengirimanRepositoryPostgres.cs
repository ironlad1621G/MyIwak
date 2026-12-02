using MyMyIwak.Database;
using MyMyIwak.Models;
using Npgsql;

namespace MyMyIwak.Repositories
{
    internal sealed class LayananPengirimanRepositoryPostgres : PostgresRepositoryBase, ILayananPengirimanRepository
    {
        public LayananPengirimanRepositoryPostgres(DbConn db) : base(db) { }

        public List<Layananpengiriman> AmbilSemua()
        {
            var hasil = new List<Layananpengiriman>();
            using var conn = GetConnection(); conn.Open();
            using var cmd = new NpgsqlCommand("SELECT id_layanan,nama_layanan,ongkir,estimasi FROM layanan_pengiriman ORDER BY id_layanan", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read()) hasil.Add(Baca(r));
            return hasil;
        }

        public Layananpengiriman? AmbilById(int id_layanan)
        {
            using var conn = GetConnection(); conn.Open();
            using var cmd = new NpgsqlCommand("SELECT id_layanan,nama_layanan,ongkir,estimasi FROM layanan_pengiriman WHERE id_layanan=@id", conn);
            cmd.Parameters.AddWithValue("id", id_layanan);
            using var r = cmd.ExecuteReader();
            return r.Read() ? Baca(r) : null;
        }

        public void Tambah(Layananpengiriman layanan)
        {
            using var conn = GetConnection(); conn.Open();
            using var cmd = new NpgsqlCommand("INSERT INTO layanan_pengiriman(id_layanan,nama_layanan,ongkir,estimasi) VALUES(@id,@nama,@ongkir,@estimasi)", conn);
            cmd.Parameters.AddWithValue("id", layanan.IdLayanan);
            cmd.Parameters.AddWithValue("nama", layanan.NamaLayanan);
            cmd.Parameters.AddWithValue("ongkir", layanan.Ongkir);
            cmd.Parameters.AddWithValue("estimasi", layanan.Estimasi ?? "");
            cmd.ExecuteNonQuery();
        }

        private static Layananpengiriman Baca(NpgsqlDataReader r) => new(r.GetInt32(0), r.GetString(1), r.GetInt64(2), r.IsDBNull(3) ? "" : r.GetString(3));
    }
}
