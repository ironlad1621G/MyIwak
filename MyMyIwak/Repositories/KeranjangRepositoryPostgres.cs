using MyMyIwak.Database;
using MyMyIwak.Models;
using Npgsql;

namespace MyMyIwak.Repositories
{
    internal sealed class KeranjangRepositoryPostgres : PostgresRepositoryBase, IKeranjangRepository
    {
        public KeranjangRepositoryPostgres(DbConn db) : base(db) { }
        public int IdBerikutnya() => NextId(Db, "keranjang", "id_keranjang");

        public Keranjang? AmbilById(int id_keranjang)
        {
            using var conn = GetConnection(); conn.Open();
            using var cmd = new NpgsqlCommand("SELECT id_keranjang,id_ikan,id_akun,jumlah FROM keranjang WHERE id_keranjang=@id", conn);
            cmd.Parameters.AddWithValue("id", id_keranjang);
            using var reader = cmd.ExecuteReader();
            return reader.Read() ? Baca(reader) : null;
        }

        public Keranjang? AmbilByAkunDanIkan(int id_akun, int id_ikan)
        {
            using var conn = GetConnection(); conn.Open();
            using var cmd = new NpgsqlCommand("SELECT id_keranjang,id_ikan,id_akun,jumlah FROM keranjang WHERE id_akun=@akun AND id_ikan=@ikan LIMIT 1", conn);
            cmd.Parameters.AddWithValue("akun", id_akun);
            cmd.Parameters.AddWithValue("ikan", id_ikan);
            using var reader = cmd.ExecuteReader();
            return reader.Read() ? Baca(reader) : null;
        }

        public List<Keranjang> AmbilByAkun(int id_akun)
        {
            var hasil = new List<Keranjang>();
            using var conn = GetConnection(); conn.Open();
            using var cmd = new NpgsqlCommand("SELECT id_keranjang,id_ikan,id_akun,jumlah FROM keranjang WHERE id_akun=@akun ORDER BY id_keranjang", conn);
            cmd.Parameters.AddWithValue("akun", id_akun);
            using var reader = cmd.ExecuteReader();
            while (reader.Read()) hasil.Add(Baca(reader));
            return hasil;
        }

        public void Tambah(Keranjang keranjang)
        {
            using var conn = GetConnection(); conn.Open();
            using var cmd = new NpgsqlCommand("INSERT INTO keranjang(id_keranjang,id_ikan,id_akun,jumlah) VALUES(@id,@ikan,@akun,@jumlah)", conn);
            IsiParameter(cmd, keranjang); cmd.ExecuteNonQuery();
        }

        public void Update(Keranjang keranjang)
        {
            using var conn = GetConnection(); conn.Open();
            using var cmd = new NpgsqlCommand("UPDATE keranjang SET jumlah=@jumlah WHERE id_keranjang=@id AND id_akun=@akun AND id_ikan=@ikan", conn);
            IsiParameter(cmd, keranjang);
            if (cmd.ExecuteNonQuery() != 1) throw new InvalidOperationException("Item keranjang tidak ditemukan.");
        }

        public void Hapus(int id_keranjang)
        {
            using var conn = GetConnection(); conn.Open();
            using var cmd = new NpgsqlCommand("DELETE FROM keranjang WHERE id_keranjang=@id", conn);
            cmd.Parameters.AddWithValue("id", id_keranjang); cmd.ExecuteNonQuery();
        }

        private static Keranjang Baca(NpgsqlDataReader r) => new(r.GetInt32(0), r.GetInt32(1), r.GetInt32(2), r.GetInt32(3));
        private static void IsiParameter(NpgsqlCommand c, Keranjang k)
        {
            c.Parameters.AddWithValue("id", k.Id_keranjang);
            c.Parameters.AddWithValue("ikan", k.Id_ikan);
            c.Parameters.AddWithValue("akun", k.Id_akun);
            c.Parameters.AddWithValue("jumlah", k.Jumlah);
        }
    }
}
