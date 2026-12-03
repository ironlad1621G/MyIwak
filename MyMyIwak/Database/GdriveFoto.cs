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
                Name = Guid.NewGuid().ToString("N") + ekstensi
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

                // ResponseBody berasal dari request, bukan dari hasil upload.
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

            return detailFile.WebContentLink
                ?? detailFile.WebViewLink
                ?? $"https://drive.google.com/file/d/{fileTerunggah.Id}/view";

            //return detailFile.WebViewLink
            //    ?? $"https://drive.google.com/file/d/{fileTerunggah.Id}/view";
        }
    }
}