
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

using UygulamaDeposu.Data.Database;
using UygulamaDeposu.Data.Repositories;

namespace UygulamaDeposu.Pages
{
    public partial class ApplicationCard : UserControl
    {
        private ApplicationItem _application;
        private bool _darkTheme;

        public event EventHandler<ApplicationActionRequestedEventArgs>
            ActionRequested;

        public ApplicationCard()
        {
            InitializeComponent();

            btnAction.Click += BtnAction_Click;
            Disposed += ApplicationCard_Disposed;

            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            pnlCard.BorderStyle = BorderStyle.FixedSingle;

            btnAction.Cursor = Cursors.Hand;

            Margin = new Padding(8);

            ApplyTheme(false);
        }

        // Uygulama bilgilerini karta yükler.
        public void Bind(ApplicationItem item)
        {
            _application = item;

            if (item == null)
            {
                ClearCard();
                return;
            }

            lblName.Text = string.IsNullOrWhiteSpace(item.Name)
                ? "İsimsiz Uygulama"
                : item.Name;

            lblDescription.Text =
                string.IsNullOrWhiteSpace(item.Description)
                    ? "Açıklama bulunmuyor."
                    : item.Description;

            lblCategory.Text =
                string.IsNullOrWhiteSpace(item.Category)
                    ? "Kategorisiz"
                    : item.Category;

            string installMethod = item.InstallMethod ?? "";

            if (installMethod.Equals(
                "Winget",
                StringComparison.OrdinalIgnoreCase))
            {
                lblInstallMethod.Text = "Winget ile kurulum";
                btnAction.Text = "Kur";

                btnAction.Enabled =
                    !string.IsNullOrWhiteSpace(item.WingetId);
            }
            else if (installMethod.Equals(
                "Browser",
                StringComparison.OrdinalIgnoreCase))
            {
                lblInstallMethod.Text = "Tarayıcı üzerinden indirme";
                btnAction.Text = "İndir";

                btnAction.Enabled =
                    !string.IsNullOrWhiteSpace(item.DownloadUrl);
            }
            else
            {
                lblInstallMethod.Text =
                    "Kurulum yöntemi belirtilmemiş";

                btnAction.Text = "Kullanılamıyor";
                btnAction.Enabled = false;
            }

            LoadLogo(item.LogoFileName);

            ApplyTheme(_darkTheme);
        }

        // Kart bilgilerini temizler.
        private void ClearCard()
        {
            lblName.Text = "";
            lblDescription.Text = "";
            lblCategory.Text = "";
            lblInstallMethod.Text = "";

            btnAction.Text = "Kullanılamıyor";
            btnAction.Enabled = false;

            ReleaseLogo();
        }

        // Uygulama logosunu yerel görsel klasöründen yükler.
        private void LoadLogo(string logoFileName)
        {
            ReleaseLogo();

            if (string.IsNullOrWhiteSpace(logoFileName))
                return;

            try
            {
                string safeFileName = Path.GetFileName(logoFileName);

                if (string.IsNullOrWhiteSpace(safeFileName))
                    return;

                string imageDirectory =
                    DatabaseManager.ApplicationImagesDirectory;

                string imagePath = Path.Combine(
                    imageDirectory,
                    safeFileName);

                if (!File.Exists(imagePath))
                    return;

                using (FileStream stream = new FileStream(
                    imagePath,
                    FileMode.Open,
                    FileAccess.Read,
                    FileShare.ReadWrite))
                {
                    using (Image sourceImage = Image.FromStream(stream))
                    {
                        picLogo.Image = new Bitmap(sourceImage);
                    }
                }
            }
            catch
            {
                ReleaseLogo();
            }
        }

        // Logo belleğini temizler.
        private void ReleaseLogo()
        {
            if (picLogo.Image != null)
            {
                Image oldImage = picLogo.Image;
                picLogo.Image = null;
                oldImage.Dispose();
            }
        }

        // Butona basıldığında isteği ApplicationsPage'e iletir.
        private void BtnAction_Click(object sender, EventArgs e)
        {
            if (_application == null || !btnAction.Enabled)
                return;

            ActionRequested?.Invoke(
                this,
                new ApplicationActionRequestedEventArgs(_application));
        }

        // Açık ve koyu tema.
        public void ApplyTheme(bool darkTheme)
        {
            _darkTheme = darkTheme;

            Color cardBackground = darkTheme
                ? Color.FromArgb(40, 40, 40)
                : Color.White;

            Color foreground = darkTheme
                ? Color.White
                : Color.FromArgb(35, 35, 35);

            Color secondaryForeground = darkTheme
                ? Color.FromArgb(190, 190, 190)
                : Color.FromArgb(105, 105, 105);

            Color buttonBackground = darkTheme
                ? Color.FromArgb(65, 65, 65)
                : Color.FromArgb(240, 240, 240);

            pnlCard.BackColor = cardBackground;
            BackColor = cardBackground;
            picLogo.BackColor = cardBackground;

            lblName.ForeColor = foreground;
            lblDescription.ForeColor = secondaryForeground;
            lblCategory.ForeColor = secondaryForeground;
            lblInstallMethod.ForeColor = secondaryForeground;

            lblName.BackColor = cardBackground;
            lblDescription.BackColor = cardBackground;
            lblCategory.BackColor = cardBackground;
            lblInstallMethod.BackColor = cardBackground;

            btnAction.BackColor = buttonBackground;
            btnAction.ForeColor = foreground;
            btnAction.FlatStyle = FlatStyle.Flat;

            btnAction.FlatAppearance.BorderColor = darkTheme
                ? Color.FromArgb(85, 85, 85)
                : Color.FromArgb(210, 210, 210);
        }

        // Kart kapatıldığında görsel belleğini temizler.
        private void ApplicationCard_Disposed(
            object sender,
            EventArgs e)
        {
            ReleaseLogo();
        }
    }

    // Kartın işlem isteğini taşıyan olay bilgisi.
    public sealed class ApplicationActionRequestedEventArgs : EventArgs
    {
        public ApplicationItem Application { get; private set; }

        public ApplicationActionRequestedEventArgs(
            ApplicationItem application)
        {
            Application = application;
        }
    }
}
