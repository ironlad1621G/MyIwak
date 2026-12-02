using MyMyIwak.Database;
using MyMyIwak.Models;
using Npgsql;

namespace MyMyIwak.Repositories
{
    internal sealed class KomentarRepositoryPostgres : PostgresRepositoryBase, IKomentarRepository
    {
        public KomentarRepositoryPostgres(DbConn db) : base(db) { }
        public int IdBerikutnya() => NextId(Db, "komentar", "id_komentar");

        public Komentar? AmbilById(int id_komentar)
        {
            using var conn = GetConnection(); conn.Open();
            using var cmd = new NpgsqlCommand("SELECT id_komentar,id_akun,id_ikan,komentar,waktu_komentar,is_active FROM komentar WHERE id_komentar=@id", conn);
            cmd.Parameters.AddWithValue("id", id_komentar);
            using var r = cmd.ExecuteReader();
            return r.Read() ? Baca(r) : null;
        }

        public List<Komentar> AmbilAktifByIkan(int id_ikan)
        {
            var hasil = new List<Komentar>();
            using var conn = GetConnection(); conn.Open();
            using var cmd = new NpgsqlCommand("SELECT id_komentar,id_akun,id_ikan,komentar,waktu_komentar,is_active FROM komentar WHERE id_ikan=@ikan AND is_active=TRUE ORDER BY waktu_komentar", conn);
            cmd.Parameters.AddWithValue("ikan", id_ikan);
            using var r = cmd.ExecuteReader();
            while (r.Read()) hasil.Add(Baca(r));
            return hasil;
        }

        public void Tambah(Komentar komentar)
        {
            using var conn = GetConnection(); conn.Open();
            using var cmd = new NpgsqlCommand("INSERT INTO komentar(id_komentar,id_akun,id_ikan,komentar,waktu_komentar,is_active) VALUES(@id,@akun,@ikan,@isi,@waktu,@aktif)", conn);
            IsiParameter(cmd, komentar); cmd.ExecuteNonQuery();
        }

        public void Update(Komentar komentar)
        {
            using var conn = GetConnection(); conn.Open();
            using var cmd = new NpgsqlCommand("UPDATE komentar SET komentar=@isi,waktu_komentar=@waktu,is_active=@aktif WHERE id_komentar=@id", conn);
            IsiParameter(cmd, komentar);
            if (cmd.ExecuteNonQuery() != 1) throw new InvalidOperationException("Komentar tidak ditemukan.");
        }

        private static Komentar Baca(NpgsqlDataReader r) => new(r.GetInt32(0), r.GetInt32(1), r.GetInt32(2), r.GetString(3), r.GetDateTime(4), r.IsDBNull(5) || r.GetBoolean(5));
        private static void IsiParameter(NpgsqlCommand c, Komentar k)
        {
            c.Parameters.AddWithValue("id", k.Id_komentar);
            c.Parameters.AddWithValue("akun", k.Id_akun);
            c.Parameters.AddWithValue("ikan", k.Id_ikan);
            c.Parameters.AddWithValue("isi", k.Isi);
            c.Parameters.AddWithValue("waktu", k.Waktu_komentar);
            c.Parameters.AddWithValue("aktif", k.Is_active);
        }
    }
}
