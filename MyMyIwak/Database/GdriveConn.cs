using Google.Apis.Auth.OAuth2;
using Google.Apis.Drive.v3;
using Google.Apis.Services;
using Google.Apis.Util.Store;
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace MyMyIwak.Database
{
    public static class GdriveConn
    {
        private static DriveService? service;

        public static async Task<DriveService> GetServiceAsync()
        {
            if (service != null)
                return service;

            string credentialsPath =
                Path.Combine(AppContext.BaseDirectory, "credentials.json");

            if (!File.Exists(credentialsPath))
            {
                throw new FileNotFoundException(
                    "credentials.json tidak ditemukan.",
                    credentialsPath);
            }

            string tokenPath = Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData),
                "MyMyIwak",
                "GoogleDriveToken");

            Directory.CreateDirectory(tokenPath);

            UserCredential credential;

            using (var stream = new FileStream(
                credentialsPath,
                FileMode.Open,
                FileAccess.Read))
            {
                credential = await GoogleWebAuthorizationBroker.AuthorizeAsync(
                    GoogleClientSecrets.FromStream(stream).Secrets,
                    new[] { DriveService.Scope.DriveFile },
                    "owner",
                    CancellationToken.None,
                    new FileDataStore(tokenPath, true));
            }

            service = new DriveService(
                new BaseClientService.Initializer
                {
                    HttpClientInitializer = credential,
                    ApplicationName = "MyMyIwak"
                });

            return service;
        }
    }
}