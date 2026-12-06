using Google.Apis.Drive.v3;
using Google.Apis.Upload;
using System;
using System.IO;
using System.Threading.Tasks;


using DriveFile = Google.Apis.Drive.v3.Data.File;
using DrivePermission = Google.Apis.Drive.v3.Data.Permission;

namespace MyMyIwak.Database
{
        
    public static class GdriveFoto
    {
        private const string NamaFolder = "MyIwak - Foto Ikan";
        private static string? folderId;

        private static async Task<string> AmbilFolderIdAsync(DriveService service)
        {
            if (folderId != null)
            {
                return folderId;
            }

            var cari = service.Files.List();
            cari.Q = $"name = '{NamaFolder}' and mimeType = 'application/vnd.google-apps.folder' and trashed = false";
            cari.Fields = "files(id)";
            var hasil = await cari.ExecuteAsync();

            if (hasil.Files.Count > 0)
            {
                folderId = hasil.Files[0].Id;
                return folderId;
            }

            var folderBaru = new DriveFile
            {
                Name = NamaFolder,
                MimeType = "application/vnd.google-apps.folder"
            };
            var buat = service.Files.Create(folderBaru);
            buat.Fields = "id";
            DriveFile folder = await buat.ExecuteAsync();

            folderId = folder.Id;
            return folderId;
        }
        public static async Task<string> UploadAsync(string pathLokal)
        {
            if (!System.IO.File.Exists(pathLokal))
            {
                throw new FileNotFoundException(
                    "File foto tidak ditemukan: " + pathLokal);
            }


            DriveService service = await GdriveConn.GetServiceAsync();

            string ekstensi = Path.GetExtension(pathLokal).ToLowerInvariant();

            string mime = ekstensi switch
            {
                ".png" => "image/png",
                ".jpg" or ".jpeg" => "image/jpeg",
                ".gif" => "image/gif",
                ".webp" => "image/webp",
                _ => throw new InvalidOperationException(
                    "Format foto harus PNG, JPG, JPEG, GIF, atau WEBP.")
            };

            var metadata = new DriveFile
            {
                Name = Guid.NewGuid().ToString("N") + ekstensi,
                Parents = new List<string> { await AmbilFolderIdAsync(service) }
            };

            DriveFile fileTerunggah;

            using (FileStream stream = System.IO.File.OpenRead(pathLokal))
            {
                var request = service.Files.Create(metadata, stream, mime);
                request.Fields = "id,webViewLink,webContentLink";

                var hasil = await request.UploadAsync();

                if (hasil.Status != UploadStatus.Completed)
                {
                    throw hasil.Exception ??
                        new InvalidOperationException("Upload foto gagal.");
                }

                fileTerunggah = request.ResponseBody ??
                    throw new InvalidOperationException(
                        "Google Drive tidak mengembalikan data file.");
            }

            await service.Permissions.Create(
                new DrivePermission
                {
                    Type = "anyone",
                    Role = "reader"
                },
                fileTerunggah.Id
            ).ExecuteAsync();

            var getFile = service.Files.Get(fileTerunggah.Id);
            getFile.Fields = "id,webViewLink,webContentLink";

            DriveFile detailFile = await getFile.ExecuteAsync();

            //return detailFile.WebContentLink
            //    ?? detailFile.WebViewLink
            //    ?? $"https://drive.google.com/file/d/{fileTerunggah.Id}/view";

            return detailFile.WebViewLink
                ?? $"https://drive.google.com/file/d/{fileTerunggah.Id}/view";
        }

        private static readonly HttpClient http = new HttpClient();
        public static async Task<Image> AmbilGambarAsync(string link)
        {
            byte[] data = await http.GetByteArrayAsync(link);
            return Image.FromStream(new MemoryStream(data));
        }
            
    }
}