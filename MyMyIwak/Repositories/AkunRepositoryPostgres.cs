using MyMyIwak.Database;
using MyMyIwak.Models;
using Npgsql;

namespace MyMyIwak.Repositories
{
    internal sealed class AkunRepositoryPostgres : PostgresRepositoryBase, IAkunRepository
    {
        public AkunRepositoryPostgres(DbConn db) : base(db) { }

        public int IdBerikutnya() => NextId(Db, "akun", "id_akun");

        public Akun? AmbilById(int id_akun)
        {
            using var conn = GetConnection();
            conn.Open();
            using var cmd = new NpgsqlCommand(
                "SELECT id_akun, username, nama_lengkap, password, no_telepon, alamat, role, is_active FROM akun WHERE id_akun = @id",
                conn);
            cmd.Parameters.AddWithValue("id", id_akun);
            using var reader = cmd.ExecuteReader();
            return reader.Read() ? Baca(reader) : null;
        }

        public Akun? AmbilByUsername(string username)
        {
            using var conn = GetConnection();
            conn.Open();
            using var cmd = new NpgsqlCommand(
                "SELECT id_akun, username, nama_lengkap, password, no_telepon, alamat, role, is_active FROM akun WHERE LOWER(username) = LOWER(@username)",
                conn);
            cmd.Parameters.AddWithValue("username", username);
            using var reader = cmd.ExecuteReader();
            return reader.Read() ? Baca(reader) : null;
        }

        public List<Akun> AmbilByRole(Role role)
        {
            var hasil = new List<Akun>();
            using var conn = GetConnection();
            conn.Open();
            string sql = role == Role.Customer
                ? "SELECT id_akun, username, nama_lengkap, password, no_telepon, alamat, role, is_active FROM akun WHERE LOWER(role) IN ('customer','user') ORDER BY id_akun"
                : "SELECT id_akun, username, nama_lengkap, password, no_telepon, alamat, role, is_active FROM akun WHERE LOWER(role) = LOWER(@role) ORDER BY id_akun";
            using var cmd = new NpgsqlCommand(sql, conn);
            if (role != Role.Customer)
                cmd.Parameters.AddWithValue("role", role.ToString());
            using var reader = cmd.ExecuteReader();
            while (reader.Read()) hasil.Add(Baca(reader));
            return hasil;
        }

        public bool AdaOwner()
        {
            using var conn = GetConnection();
            conn.Open();
            using var cmd = new NpgsqlCommand(
                "SELECT EXISTS (SELECT 1 FROM akun WHERE LOWER(role) = 'owner')", conn);
            return (bool)cmd.ExecuteScalar()!;
        }

        public void Tambah(Akun akun)
        {
            using var conn = GetConnection();
            conn.Open();
            using var cmd = new NpgsqlCommand(
                "INSERT INTO akun (id_akun, username, nama_lengkap, password, no_telepon, alamat, role, is_active) VALUES (@id, @username, @nama, @password, @hp, @alamat, @role, @aktif)",
                conn);
            IsiParameter(cmd, akun);
            cmd.ExecuteNonQuery();
        }

        public void Update(Akun akun)
        {
            using var conn = GetConnection();
            conn.Open();
            using var cmd = new NpgsqlCommand(
                "UPDATE akun SET username=@username, nama_lengkap=@nama, password=@password, no_telepon=@hp, alamat=@alamat, role=@role, is_active=@aktif WHERE id_akun=@id",
                conn);
            IsiParameter(cmd, akun);
            if (cmd.ExecuteNonQuery() != 1)
                throw new InvalidOperationException("Akun tidak ditemukan saat diperbarui.");
        }

        private static void IsiParameter(NpgsqlCommand cmd, Akun akun)
        {
            cmd.Parameters.AddWithValue("id", akun.Id_akun);
            cmd.Parameters.AddWithValue("username", akun.Username);
            cmd.Parameters.AddWithValue("nama", akun.Nama_lengkap);
            cmd.Parameters.AddWithValue("password", akun.PasswordTersimpan);
            cmd.Parameters.AddWithValue("hp", akun.No_telepon);
            cmd.Parameters.AddWithValue("alamat", akun.Alamat);
            cmd.Parameters.AddWithValue("role", akun.Role.ToString());
            cmd.Parameters.AddWithValue("aktif", akun.Is_active);
        }

        private static Akun Baca(NpgsqlDataReader reader)
        {
            string roleDb = reader.GetString(6);
            Role role = roleDb.Equals("user", StringComparison.OrdinalIgnoreCase)
                ? Role.Customer
                : Enum.Parse<Role>(roleDb, true);
            int id = reader.GetInt32(0);
            string password = reader.GetString(3);
            bool passwordSudahHash = password.StartsWith("pbkdf2$", StringComparison.Ordinal);
            string username = reader.GetString(1);
            string nama = reader.GetString(2);
            string hp = reader.IsDBNull(4) ? "-" : reader.GetString(4);
            string alamat = reader.IsDBNull(5) ? "-" : reader.GetString(5);
            bool aktif = reader.IsDBNull(7) || reader.GetBoolean(7);

            return role switch
            {
                Role.Owner => new Owner(id, username, nama, password, hp, alamat, aktif, passwordSudahHash),
                Role.Admin => new Admin(id, username, nama, password, hp, alamat, aktif, passwordSudahHash),
                Role.Customer => new Customer(id, username, nama, password, hp, alamat, aktif, passwordSudahHash),
                _ => throw new InvalidOperationException($"Role database tidak dikenal: {roleDb}")
            };
        }
    }
}
