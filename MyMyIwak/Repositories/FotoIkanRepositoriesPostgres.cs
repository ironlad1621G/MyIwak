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
        private static bool kolomSiap;

        public FotoIkanRepositoriesPostgres(DbConn db)
        {
            this.db = db;
        }

        // tambah kolom data (bytea) otomatis kalau belum ada
        private static void PastikanKolom(NpgsqlConnection conn)
        {
            if (kolomSiap) return;

            using var cmd = new NpgsqlCommand(
                "ALTER TABLE foto_ikan ADD COLUMN IF NOT EXISTS data bytea; "
                + "ALTER TABLE foto_ikan ADD COLUMN IF NOT EXISTS nama_file text",
                conn);
            cmd.ExecuteNonQuery();
            kolomSiap = true;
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

        // BARU: simpan isi foto di database.
        // Kolom gambar diisi token "db:xxxx" yang berubah tiap ganti foto,
        // dipakai FotoCache untuk tahu kapan harus memuat ulang.
        public void SimpanGambar(int idIkan, byte[] data, string namaFile)
        {
            using var conn = db.GetConnection();
            conn.Open();
            PastikanKolom(conn);

            string token = "db:" + Guid.NewGuid().ToString("N");

            using var update = new NpgsqlCommand(
                """
                UPDATE foto_ikan
                SET gambar = @gambar, data = @data, nama_file = @namaFile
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
            update.Parameters.AddWithValue("gambar", token);
            update.Parameters.AddWithValue("data", data);
            update.Parameters.AddWithValue("namaFile", namaFile);

            if (update.ExecuteNonQuery() > 0)
                return;

            using var insert = new NpgsqlCommand(
                "INSERT INTO foto_ikan (id_ikan, gambar, data, nama_file) VALUES (@idIkan, @gambar, @data, @namaFile)",
                conn);

            insert.Parameters.AddWithValue("idIkan", idIkan);
            insert.Parameters.AddWithValue("gambar", token);
            insert.Parameters.AddWithValue("data", data);
            insert.Parameters.AddWithValue("namaFile", namaFile);
            insert.ExecuteNonQuery();
        }

        // BARU: nama file foto yang tersimpan (null kalau ikan belum punya foto)
        public string? AmbilNamaFile(int idIkan)
        {
            using var conn = db.GetConnection();
            conn.Open();
            PastikanKolom(conn);

            using var cmd = new NpgsqlCommand(
                """
                SELECT COALESCE(nama_file, '(nama file tidak tercatat)')
                FROM foto_ikan
                WHERE id_ikan = @idIkan AND data IS NOT NULL
                ORDER BY id_foto_ikan
                LIMIT 1
                """,
                conn);

            cmd.Parameters.AddWithValue("idIkan", idIkan);
            return cmd.ExecuteScalar() as string;
        }

        // BARU: ambil isi foto dari database
        public byte[]? AmbilGambar(int idIkan)
        {
            using var conn = db.GetConnection();
            conn.Open();
            PastikanKolom(conn);

            using var cmd = new NpgsqlCommand(
                """
                SELECT data
                FROM foto_ikan
                WHERE id_ikan = @idIkan AND data IS NOT NULL
                ORDER BY id_foto_ikan
                LIMIT 1
                """,
                conn);

            cmd.Parameters.AddWithValue("idIkan", idIkan);
            return cmd.ExecuteScalar() as byte[];
        }
    }
}