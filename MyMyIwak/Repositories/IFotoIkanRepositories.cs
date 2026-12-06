using System;
using System.Collections.Generic;
using System.Text;

namespace MyMyIwak.Repositories
{
    public interface IFotoIkanRepositories
    {
        string? AmbilLinkUtama(int idIkan);
        void Simpan(int idIkan, string link);

        // BARU: foto disimpan langsung di database
        void SimpanGambar(int idIkan, byte[] data, string namaFile);
        string? AmbilNamaFile(int idIkan);
        byte[]? AmbilGambar(int idIkan);
    }
}