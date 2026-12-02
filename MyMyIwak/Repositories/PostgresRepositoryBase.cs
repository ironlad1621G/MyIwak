using MyMyIwak.Database;
using Npgsql;

namespace MyMyIwak.Repositories
{
    internal abstract class PostgresRepositoryBase
    {
        protected readonly DbConn Db;

        protected PostgresRepositoryBase(DbConn db) => Db = db;

        protected NpgsqlConnection GetConnection() => Db.GetConnection();

        protected static int NextId(NpgsqlConnection conn, string table, string column)
        {
            // table/column selalu berasal dari konstanta internal, bukan input pengguna.
            using var cmd = new NpgsqlCommand(
                $"SELECT nextval(pg_get_serial_sequence('{table}', '{column}'))", conn);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        protected static int NextId(DbConn db, string table, string column)
        {
            using var conn = db.GetConnection();
            conn.Open();
            return NextId(conn, table, column);
        }
    }
}
