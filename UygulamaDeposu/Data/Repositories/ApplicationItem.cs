
namespace UygulamaDeposu.Data.Repositories
{
    // Uygulama bilgilerini temsil eder.
    public class ApplicationItem
    {
        public long ApplicationId { get; set; }

        public string Name { get; set; }

        public string Category { get; set; }

        public string Description { get; set; }

        // Winget veya Browser
        public string InstallMethod { get; set; }

        public string WingetId { get; set; }

        public string DownloadUrl { get; set; }

        public string LogoFileName { get; set; }

        public bool IsEnabled { get; set; }

        public bool IsBuiltIn { get; set; }

        public string CreatedAtUtc { get; set; }

        public string UpdatedAtUtc { get; set; }

        public ApplicationItem()
        {
            Category = "Diğer";
            InstallMethod = "Winget";
            IsEnabled = true;
            IsBuiltIn = false;
        }
    }
}
