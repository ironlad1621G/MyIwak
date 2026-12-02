using Google.Apis.Auth.OAuth2;
using Google.Apis.Drive.v3;
using Google.Apis.Services;
using Google.Apis.Util.Store;


namespace MyMyIwak.Database
{
    public static class GdriveConn
    {
        private static DriveService? service;

        public static async Task<DriveService> GetServiceAsync()
        {
            if (service != null)
            {
                return service;
            }
            string secretPath = Path.Combine(AppContext.BaseDirectory, "client_secret.json");
            if (!File.Exists(secretPath))
            {
                throw new FileNotFoundException("json ga ketemu");
            }
            string tokenFolder = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "MyIwak", "Token");

            UserCredential credential = await GoogleWebAuthorizationBroker.AuthorizeAsync(GoogleClientSecrets.FromFile(secretPath).Secrets,
                new[] { DriveService.Scope.DriveFile }, "MyIwak", CancellationToken.None,
                new FileDataStore(tokenFolder, true));

            service = new DriveService(new BaseClientService.Initializer
            {
                HttpClientInitializer = credential,
                ApplicationName = "MyIwak"
            });

            return service;
        }
    }
}