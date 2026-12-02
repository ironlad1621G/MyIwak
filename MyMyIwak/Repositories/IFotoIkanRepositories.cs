using System;
using System.Collections.Generic;
using System.Text;

namespace MyMyIwak.Repositories
{
    internal interface IFotoIkanRepositories
    {
        string? AmbilLinkUtama(int idIkan);
        void Simpan(int idIkan, string link);
    }
}
