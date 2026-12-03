using MyMyIwak.Database;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyMyIwak.Repositories
{
    internal sealed class FotoIkanRepositoriesPostgres : IFotoIkanRepositories
    {
        private readonly DbConn db;

        public FotoIkanRepositoriesPostgres(DbConn db)
        {
            this.db = db;
        }

        public string? AmbilLinkUtama(int idIkan)
        {
            using var conn = db.GetConnection();
            conn.Open();

            using var cmd = new NpgsqlCommand(
                """
                SELECT gambar
                FROM foto_ikan
                WHERE id_ikan = @idIkan
                ORDER BY id_foto_ikan
                LIMIT 1
                """,
                conn);

            cmd.Parameters.AddWithValue("idIkan", idIkan);
            return cmd.ExecuteScalar() as string;
        }

        public void Simpan(int idIkan, string link)
        {
            using var conn = db.GetConnection();
            conn.Open();

            // Perbarui foto utama jika sudah ada.
            using var update = new NpgsqlCommand(
                """
                UPDATE foto_ikan
                SET gambar = @gambar
                WHERE id_foto_ikan = (
                    SELECT id_foto_ikan
                    FROM foto_ikan
                    WHERE id_ikan = @idIkan
                    ORDER BY id_foto_ikan
                    LIMIT 1
                )
                """,
                conn);

            update.Parameters.AddWithValue("idIkan", idIkan);
            update.Parameters.AddWithValue("gambar", link.Trim());

            if (update.ExecuteNonQuery() > 0)
                return;

            // Foto pertama untuk ikan ini.
            using var insert = new NpgsqlCommand(
                "INSERT INTO foto_ikan (id_ikan, gambar) VALUES (@idIkan, @gambar)",
                conn);

            insert.Parameters.AddWithValue("idIkan", idIkan);
            insert.Parameters.AddWithValue("gambar", link.Trim());
            insert.ExecuteNonQuery();
        }
    }
}
