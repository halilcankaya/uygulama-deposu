
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

using UygulamaDeposu.Data.Database;
using UygulamaDeposu.Data.Repositories;

namespace UygulamaDeposu.Pages
{
    public class ApplicationsPage : UserControl
    {
        // =========================================
        // VERİTABANI
        // =========================================

        private readonly ApplicationsRepository _repository;

        // =========================================
        // DURUM DEĞİŞKENLERİ
        // =========================================

        private bool _isDarkTheme;
        private bool _isUpdatingSearch;
        private bool _isSearchPlaceholder;
        private bool _isLoadingCategories;
        private bool _isApplyingFilters;

        private const string SearchPlaceholder =
            "Uygulama ara...";

        private readonly Color Accent =
            Color.FromArgb(112, 82, 226);

        // =========================================
        // ARAYÜZ KONTROLLERİ
        // =========================================

        private Panel _rootPanel;
        private Panel _headerPanel;
        private Panel _filterPanel;

        private TableLayoutPanel _mainLayout;
        private TableLayoutPanel _filterLayout;

        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblResultCount;

        private TextBox txtSearch;
        private ComboBox cmbCategory;

        private FlowLayoutPanel flpApplications;

        // =========================================
        // EVENT
        // =========================================

        public event EventHandler<ApplicationActionRequestedEventArgs>
            ApplicationActionRequested;

        // =========================================
        // CONSTRUCTOR
        // =========================================

        public ApplicationsPage() : this(false)
        {
        }

        public ApplicationsPage(bool darkTheme)
        {
            _repository = new ApplicationsRepository();

            _isDarkTheme = darkTheme;

            InitializeInterface();

            if (LicenseManager.UsageMode ==
                    LicenseUsageMode.Designtime ||
                DesignMode)
            {
                return;
            }

            ConnectEvents();

            ApplyTheme(darkTheme);

            RefreshApplications();
        }

        // =========================================
        // ÇİFT TAMPONLAMA
        // =========================================

        private void EnableDoubleBuffering(Control control)
        {
            if (control == null)
                return;

            try
            {
                PropertyInfo property = typeof(Control).GetProperty(
                    "DoubleBuffered",
                    BindingFlags.Instance | BindingFlags.NonPublic
                );

                if (property != null)
                {
                    property.SetValue(control, true, null);
                }
            }
            catch
            {
                // Normal çizime devam edilir.
            }
        }

        // =========================================
        // ARAYÜZÜ OLUŞTUR
        // =========================================

        private void InitializeInterface()
        {
            Name = "ApplicationsPage";

            Dock = DockStyle.Fill;

            Margin = Padding.Empty;

            Font = new Font("Segoe UI", 9F);

            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true
            );

            UpdateStyles();

            EnableDoubleBuffering(this);

            // Ana panel
            _rootPanel = new Panel
            {
                Name = "pnlApplicationsRoot",
                Dock = DockStyle.Fill,
                Padding = new Padding(22),
                Tag = "background"
            };

            Controls.Add(_rootPanel);

            // Ana yerleşim
            _mainLayout = new TableLayoutPanel
            {
                Name = "tblApplicationsMain",
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };

            _mainLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F)
            );

            _mainLayout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 82F)
            );

            _mainLayout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 62F)
            );

            _mainLayout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F)
            );

            _rootPanel.Controls.Add(_mainLayout);

            BuildHeader();

            BuildFilterPanel();

            BuildApplicationsPanel();
        }

        // =========================================
        // ÜST BAŞLIK
        // =========================================

        private void BuildHeader()
        {
            _headerPanel = new Panel
            {
                Name = "pnlApplicationsHeader",
                Dock = DockStyle.Fill,
                Margin = Padding.Empty,
                Tag = "background"
            };

            _mainLayout.Controls.Add(
                _headerPanel,
                0,
                0
            );

            // Başlık
            lblTitle = new Label
            {
                Name = "lblApplicationsTitle",
                Text = "Uygulamalar",
                Font = new Font(
                    "Segoe UI",
                    21F,
                    FontStyle.Bold
                ),
                Location = new Point(2, 1),
                Size = new Size(500, 39),
                Tag = "primary"
            };

            _headerPanel.Controls.Add(lblTitle);

            // Alt başlık
            lblSubtitle = new Label
            {
                Name = "lblApplicationsSubtitle",
                Text =
                    "İhtiyacınız olan uygulamaları keşfedin ve kolayca indirin.",
                Font = new Font("Segoe UI", 9F),
                Location = new Point(5, 44),
                Size = new Size(750, 24),
                Tag = "muted"
            };

            _headerPanel.Controls.Add(lblSubtitle);
        }

        // =========================================
        // ARAMA VE KATEGORİ FİLTRESİ
        // =========================================

        private void BuildFilterPanel()
        {
            _filterPanel = new Panel
            {
                Name = "pnlApplicationsFilter",
                Dock = DockStyle.Fill,
                Padding = new Padding(4, 8, 4, 8),
                Margin = new Padding(0, 0, 0, 8),
                Tag = "surface"
            };

            _mainLayout.Controls.Add(
                _filterPanel,
                0,
                1
            );

            _filterLayout = new TableLayoutPanel
            {
                Name = "tblApplicationsFilter",
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 1,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };

            _filterLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 285F)
            );

            _filterLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 205F)
            );

            _filterLayout.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100F)
            );

            _filterLayout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F)
            );

            _filterPanel.Controls.Add(_filterLayout);

            // Arama kutusu
            txtSearch = new TextBox
            {
                Name = "txtApplicationsSearch",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 9.5F),
                Text = SearchPlaceholder,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(0, 2, 8, 2)
            };

            _isSearchPlaceholder = true;

            _filterLayout.Controls.Add(
                txtSearch,
                0,
                0
            );

            // Kategori seçimi
            cmbCategory = new ComboBox
            {
                Name = "cmbApplicationsCategory",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 9F),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Margin = new Padding(0, 1, 8, 1)
            };

            cmbCategory.Items.Add("Tüm Kategoriler");

            cmbCategory.SelectedIndex = 0;

            _filterLayout.Controls.Add(
                cmbCategory,
                1,
                0
            );

            // Sonuç sayısı
            lblResultCount = new Label
            {
                Name = "lblApplicationsResultCount",
                Text = "0 Uygulama Bulundu",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font(
                    "Segoe UI",
                    9F,
                    FontStyle.Bold
                ),
                Tag = "muted",
                Margin = new Padding(8, 0, 0, 0)
            };

            _filterLayout.Controls.Add(
                lblResultCount,
                2,
                0
            );
        }

        // =========================================
        // UYGULAMA LİSTESİ
        // =========================================

        private void BuildApplicationsPanel()
        {
            flpApplications = new FlowLayoutPanel
            {
                Name = "flpApplications",
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                Padding = new Padding(0, 6, 12, 6),
                Margin = Padding.Empty,
                Tag = "background"
            };

            EnableDoubleBuffering(flpApplications);

            _mainLayout.Controls.Add(
                flpApplications,
                0,
                2
            );
        }

        // =========================================
        // EVENT BAĞLANTILARI
        // =========================================

        private void ConnectEvents()
        {
            txtSearch.Enter += TxtSearch_Enter;

            txtSearch.Leave += TxtSearch_Leave;

            txtSearch.TextChanged +=
                TxtSearch_TextChanged;

            cmbCategory.SelectedIndexChanged +=
                CmbCategory_SelectedIndexChanged;

            flpApplications.SizeChanged +=
                FlpApplications_SizeChanged;
        }

        // =========================================
        // ARAMA KUTUSU
        // =========================================

        private void TxtSearch_Enter(
            object sender,
            EventArgs e)
        {
            if (!_isSearchPlaceholder)
                return;

            _isUpdatingSearch = true;

            _isSearchPlaceholder = false;

            txtSearch.Clear();

            _isUpdatingSearch = false;

            ApplySearchTheme();
        }

        private void TxtSearch_Leave(
            object sender,
            EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtSearch.Text))
                return;

            _isUpdatingSearch = true;

            _isSearchPlaceholder = true;

            txtSearch.Text = SearchPlaceholder;

            _isUpdatingSearch = false;

            // Yer tutucu değişiminde kartlar yenilenmez.
            ApplySearchTheme();
        }

        private void TxtSearch_TextChanged(
            object sender,
            EventArgs e)
        {
            if (_isUpdatingSearch)
                return;

            _isSearchPlaceholder = false;

            ApplyFilters();

            ApplySearchTheme();
        }

        // =========================================
        // KATEGORİ DEĞİŞİMİ
        // =========================================

        private void CmbCategory_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            if (_isLoadingCategories)
                return;

            ApplyFilters();
        }

        // =========================================
        // ANA FORM ARAMASINDAN METİN AL
        // =========================================

        public void SetSearchText(string searchText)
        {
            string value = searchText ?? string.Empty;

            _isUpdatingSearch = true;

            _isSearchPlaceholder =
                string.IsNullOrWhiteSpace(value);

            txtSearch.Text = _isSearchPlaceholder
                ? SearchPlaceholder
                : value;

            _isUpdatingSearch = false;

            ApplyFilters();

            ApplySearchTheme();

            if (Visible)
            {
                txtSearch.Focus();

                if (!_isSearchPlaceholder)
                {
                    txtSearch.SelectionStart =
                        txtSearch.TextLength;
                }
            }
        }

        // =========================================
        // KATEGORİLERİ YÜKLE
        // =========================================

        private void LoadCategories()
        {
            if (cmbCategory == null ||
                cmbCategory.IsDisposed)
            {
                return;
            }

            string previousCategory =
                cmbCategory.SelectedItem as string;

            _isLoadingCategories = true;

            try
            {
                cmbCategory.BeginUpdate();

                cmbCategory.Items.Clear();

                cmbCategory.Items.Add(
                    "Tüm Kategoriler"
                );

                List<string> categories =
                    _repository.GetCategories();

                foreach (string category in categories)
                {
                    if (!string.IsNullOrWhiteSpace(category))
                    {
                        cmbCategory.Items.Add(category);
                    }
                }

                int selectedIndex =
                    cmbCategory.Items.IndexOf(
                        previousCategory
                    );

                cmbCategory.SelectedIndex =
                    selectedIndex >= 0
                        ? selectedIndex
                        : 0;
            }
            finally
            {
                cmbCategory.EndUpdate();

                _isLoadingCategories = false;
            }
        }

        // =========================================
        // VERİTABANINDAN UYGULAMALARI YENİLE
        // =========================================

        public void RefreshApplications()
        {
            if (IsDisposed || Disposing)
                return;

            try
            {
                LoadCategories();

                ApplyFilters();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Uygulamalar yüklenirken hata oluştu.\n\n"
                    + ex.Message,
                    "Veritabanı Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // =========================================
        // ARAMA VE FİLTRELEME
        // =========================================

        private void ApplyFilters()
        {
            if (IsDisposed ||
                Disposing ||
                _isApplyingFilters)
            {
                return;
            }

            _isApplyingFilters = true;

            try
            {
                string searchText = _isSearchPlaceholder
                    ? string.Empty
                    : txtSearch.Text.Trim();

                string category =
                    cmbCategory.SelectedItem as string;

                if (string.Equals(
                    category,
                    "Tüm Kategoriler",
                    StringComparison.OrdinalIgnoreCase))
                {
                    category = null;
                }

                List<ApplicationItem> applications =
                    _repository.Search(
                        searchText,
                        category,
                        true,
                        false
                    );

                RenderApplications(applications);

                lblResultCount.Text =
                    applications.Count +
                    " Uygulama Bulundu";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Uygulamalar filtrelenirken hata oluştu.\n\n"
                    + ex.Message,
                    "Uygulama Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            finally
            {
                _isApplyingFilters = false;
            }
        }

        // =========================================
        // UYGULAMA KARTLARINI OLUŞTUR
        // =========================================

        private void RenderApplications(
            List<ApplicationItem> applications)
        {
            ClearApplicationCards();

            if (applications == null ||
                applications.Count == 0)
            {
                bool hasSearch =
                    !_isSearchPlaceholder &&
                    !string.IsNullOrWhiteSpace(
                        txtSearch.Text
                    );

                string message;

                if (hasSearch)
                {
                    message =
                        "Aramanızla eşleşen uygulama bulunamadı.";
                }
                else
                {
                    message =
                        "Henüz uygulama eklenmedi.\n" +
                        "Uygulama kataloğu hazır olduğunda burada görünecek.";
                }

                Label emptyLabel = new Label
                {
                    Name = "lblApplicationsEmpty",
                    AutoSize = false,
                    Width = GetCardWidth(),
                    Height = 110,
                    Margin = new Padding(5, 15, 5, 5),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Font = new Font("Segoe UI", 10F),
                    Text = message,
                    Tag = "empty-message"
                };

                ApplyThemeToCard(emptyLabel);

                flpApplications.Controls.Add(
                    emptyLabel
                );

                return;
            }

            flpApplications.SuspendLayout();

            try
            {
                foreach (ApplicationItem item in applications)
                {
                    Panel card = CreateApplicationCard(item);

                    flpApplications.Controls.Add(card);
                }
            }
            finally
            {
                flpApplications.ResumeLayout(true);
            }
        }

        // =========================================
        // UYGULAMA KARTI OLUŞTUR
        // =========================================

        private Panel CreateApplicationCard(
            ApplicationItem item)
        {
            int cardWidth = GetCardWidth();

            Panel card = new Panel
            {
                Name = "applicationCard" +
                       item.ApplicationId,

                Width = cardWidth,

                Height = 140,

                Margin = new Padding(5, 5, 5, 9),

                BorderStyle = BorderStyle.FixedSingle,

                Tag = "application-card"
            };

            // Uygulama logosu
            PictureBox picLogo = new PictureBox
            {
                Name = "picApplicationLogo",
                Location = new Point(15, 25),
                Size = new Size(82, 82),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent
            };

            Image logo =
                LoadApplicationLogo(item.LogoFileName);

            if (logo != null)
            {
                picLogo.Image = logo;
            }
            else
            {
                Label placeholder = new Label
                {
                    Name = "lblApplicationLogoPlaceholder",
                    Dock = DockStyle.Fill,
                    Text = "APP",
                    TextAlign = ContentAlignment.MiddleCenter,
                    Font = new Font(
                        "Segoe UI",
                        13F,
                        FontStyle.Bold
                    ),
                    BackColor = Color.Transparent,
                    Tag = "muted"
                };

                picLogo.Controls.Add(placeholder);
            }

            card.Controls.Add(picLogo);

            // Uygulama adı
            int textWidth = Math.Max(
                150,
                cardWidth - 270
            );

            Label lblName = new Label
            {
                Name = "lblApplicationName",
                Text = item.Name,
                Location = new Point(112, 15),
                Size = new Size(textWidth, 28),
                Font = new Font(
                    "Segoe UI",
                    12F,
                    FontStyle.Bold
                ),
                AutoEllipsis = true,
                Tag = "primary"
            };

            card.Controls.Add(lblName);

            // Uygulama açıklaması
            Label lblDescription = new Label
            {
                Name = "lblApplicationDescription",

                Text = string.IsNullOrWhiteSpace(
                    item.Description)
                    ? " "
                    : item.Description,

                Location = new Point(113, 47),

                Size = new Size(textWidth, 36),

                Font = new Font("Segoe UI", 8.5F),

                AutoEllipsis = true,

                Tag = "muted"
            };

            card.Controls.Add(lblDescription);

            // Uygulama kategorisi
            Label lblCategory = new Label
            {
                Name = "lblApplicationCategory",

                Text = string.IsNullOrWhiteSpace(item.Category)
                    ? "Diğer"
                    : item.Category,

                Location = new Point(113, 94),

                Size = new Size(130, 23),

                Font = new Font(
                    "Segoe UI",
                    8.5F,
                    FontStyle.Bold
                ),

                AutoEllipsis = true,

                Tag = "category"
            };

            card.Controls.Add(lblCategory);

            // Yükleme yöntemi
            Label lblMethod = new Label
            {
                Name = "lblApplicationMethod",

                Text = item.InstallMethod == "Winget"
                    ? "Winget ile kurulum"
                    : "Web üzerinden indirme",

                Location = new Point(250, 94),

                Size = new Size(185, 23),

                Font = new Font("Segoe UI", 8F),

                AutoEllipsis = true,

                Tag = "muted"
            };

            card.Controls.Add(lblMethod);

            // Kur / İndir butonu
            Button btnAction = new Button
            {
                Name = "btnApplicationAction",

                Text = item.InstallMethod == "Winget"
                    ? "Kur"
                    : "İndir",

                Location = new Point(cardWidth - 112, 49),

                Size = new Size(98, 38),

                Font = new Font(
                    "Segoe UI",
                    9F,
                    FontStyle.Bold
                ),

                BackColor = Accent,

                ForeColor = Color.White,

                FlatStyle = FlatStyle.Flat,

                Cursor = Cursors.Hand,

                Tag = item,

                UseVisualStyleBackColor = false
            };

            btnAction.FlatAppearance.BorderSize = 0;

            btnAction.Click +=
                ApplicationActionButton_Click;

            card.Controls.Add(btnAction);

            ApplyThemeToCard(card);

            return card;
        }

        // =========================================
        // KART GENİŞLİĞİ
        // =========================================

        private int GetCardWidth()
        {
            int width = flpApplications == null
                ? 700
                : flpApplications.ClientSize.Width;

            if (width <= 0)
                width = 700;

            width -= SystemInformation.VerticalScrollBarWidth;

            width -= 25;

            return Math.Max(460, width);
        }

        // =========================================
        // KARTLARI PENCERE GENİŞLİĞİNE UYARLA
        // =========================================

        private void FlpApplications_SizeChanged(
            object sender,
            EventArgs e)
        {
            if (flpApplications == null ||
                flpApplications.IsDisposed)
            {
                return;
            }

            int width = GetCardWidth();

            foreach (Control control in flpApplications.Controls)
            {
                if (control.IsDisposed)
                    continue;

                control.Width = width;

                Panel card = control as Panel;

                if (card != null)
                {
                    UpdateApplicationCardLayout(
                        card,
                        width
                    );
                }
            }
        }

        private void UpdateApplicationCardLayout(
            Panel card,
            int cardWidth)
        {
            int textWidth = Math.Max(
                150,
                cardWidth - 270
            );

            foreach (Control control in card.Controls)
            {
                if (control.Name == "btnApplicationAction")
                {
                    control.Left = cardWidth - 112;
                }
                else if (
                    control.Name == "lblApplicationName" ||
                    control.Name == "lblApplicationDescription")
                {
                    control.Width = textWidth;
                }
            }
        }

        // =========================================
        // UYGULAMA LOGOSUNU YÜKLE
        // =========================================

        private Image LoadApplicationLogo(
            string logoFileName)
        {
            if (string.IsNullOrWhiteSpace(logoFileName))
                return null;

            try
            {
                // Güvenli dosya adı kontrolü.
                if (Path.GetFileName(logoFileName) != logoFileName)
                    return null;

                string logoPath = Path.Combine(
                    DatabaseManager.ApplicationImagesDirectory,
                    logoFileName
                );

                if (!File.Exists(logoPath))
                    return null;

                // Dosya kilidini bırakmak için kopya oluştur.
                using (Image original = Image.FromFile(logoPath))
                {
                    return new Bitmap(original);
                }
            }
            catch
            {
                return null;
            }
        }

        // =========================================
        // UYGULAMA İŞLEM BUTONU
        // =========================================

        private void ApplicationActionButton_Click(
            object sender,
            EventArgs e)
        {
            Button button = sender as Button;

            if (button == null ||
                button.IsDisposed ||
                button.Disposing)
            {
                return;
            }

            ApplicationItem item =
                button.Tag as ApplicationItem;

            if (item == null)
                return;

            if (ApplicationActionRequested != null)
            {
                ApplicationActionRequested.Invoke(
                    this,
                    new ApplicationActionRequestedEventArgs(item)
                );

                return;
            }

            // Tarayıcı üzerinden indirme.
            if (item.InstallMethod == "Browser")
            {
                OpenDownloadUrl(item.DownloadUrl);
                return;
            }

            // Winget kurulumu sonraki aşamada ana forma bağlanacak.
            MessageBox.Show(
                "Winget kurulum işlemi henüz ana uygulamaya bağlanmadı.",
                "Kurulum",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        // =========================================
        // İNDİRME SAYFASINI AÇ
        // =========================================

        private void OpenDownloadUrl(string downloadUrl)
        {
            try
            {
                Uri uri;

                if (!Uri.TryCreate(
                    downloadUrl,
                    UriKind.Absolute,
                    out uri) ||
                    (uri.Scheme != Uri.UriSchemeHttp &&
                     uri.Scheme != Uri.UriSchemeHttps))
                {
                    throw new InvalidOperationException(
                        "Geçerli bir HTTP veya HTTPS bağlantısı bulunamadı."
                    );
                }

                Process.Start(new ProcessStartInfo
                {
                    FileName = uri.AbsoluteUri,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "İndirme sayfası açılamadı.\n\n"
                    + ex.Message,
                    "İndirme Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // =========================================
        // KARTLARI TEMİZLE
        // =========================================

        private void ClearApplicationCards()
        {
            if (flpApplications == null ||
                flpApplications.IsDisposed)
            {
                return;
            }

            flpApplications.SuspendLayout();

            try
            {
                while (flpApplications.Controls.Count > 0)
                {
                    Control control =
                        flpApplications.Controls[0];

                    flpApplications.Controls.Remove(control);

                    DisposeControlImages(control);

                    control.Dispose();
                }
            }
            finally
            {
                flpApplications.ResumeLayout(true);
            }
        }

        // =========================================
        // GÖRSELLERİ GÜVENLİ TEMİZLE
        // =========================================

        private void DisposeControlImages(Control control)
        {
            if (control == null || control.IsDisposed)
                return;

            PictureBox pictureBox = control as PictureBox;

            if (pictureBox != null &&
                pictureBox.Image != null)
            {
                Image image = pictureBox.Image;

                pictureBox.Image = null;

                image.Dispose();
            }

            foreach (Control child in control.Controls)
            {
                DisposeControlImages(child);
            }
        }

        // =========================================
        // KART TEMASI
        // =========================================

        private void ApplyThemeToCard(Control control)
        {
            if (control == null || control.IsDisposed)
                return;

            Color surface = _isDarkTheme
                ? Color.FromArgb(27, 38, 56)
                : Color.White;

            Color surfaceAlt = _isDarkTheme
                ? Color.FromArgb(34, 47, 68)
                : Color.FromArgb(240, 243, 248);

            Color primaryText = _isDarkTheme
                ? Color.FromArgb(235, 241, 249)
                : Color.FromArgb(35, 42, 55);

            Color mutedText = _isDarkTheme
                ? Color.FromArgb(164, 178, 199)
                : Color.FromArgb(105, 122, 145);

            // Panel
            Panel panel = control as Panel;

            if (panel != null)
            {
                panel.BackColor = surface;
            }

            // Label
            Label label = control as Label;

            if (label != null)
            {
                string tag = label.Tag as string;

                label.BackColor = Color.Transparent;

                if (tag == "muted" ||
                    tag == "empty-message")
                {
                    label.ForeColor = mutedText;
                }
                else if (tag == "category")
                {
                    label.ForeColor = Accent;
                }
                else
                {
                    label.ForeColor = primaryText;
                }
            }

            // PictureBox
            PictureBox pictureBox = control as PictureBox;

            if (pictureBox != null)
            {
                pictureBox.BackColor = surfaceAlt;
            }

            // Button
            Button button = control as Button;

            if (button != null)
            {
                button.BackColor = Accent;
                button.ForeColor = Color.White;

                button.FlatStyle = FlatStyle.Flat;
                button.FlatAppearance.BorderSize = 0;

                button.UseVisualStyleBackColor = false;
            }

            // Alt kontrollerin temasını uygula.
            foreach (Control child in control.Controls)
            {
                ApplyThemeToCard(child);
            }
        }

        // =========================================
        // ARAMA KUTUSU TEMASI
        // =========================================

        private void ApplySearchTheme()
        {
            if (txtSearch == null ||
                txtSearch.IsDisposed)
            {
                return;
            }

            Color placeholderColor = _isDarkTheme
                ? Color.FromArgb(164, 178, 199)
                : Color.FromArgb(105, 122, 145);

            Color normalColor = _isDarkTheme
                ? Color.FromArgb(235, 241, 249)
                : Color.FromArgb(35, 42, 55);

            txtSearch.ForeColor = _isSearchPlaceholder
                ? placeholderColor
                : normalColor;
        }

        // =========================================
        // AÇIK / KOYU TEMA
        // =========================================

        public void ApplyTheme(bool dark)
        {
            if (IsDisposed || Disposing)
                return;

            _isDarkTheme = dark;

            Color background = dark
                ? Color.FromArgb(20, 28, 42)
                : Color.FromArgb(242, 245, 250);

            Color surface = dark
                ? Color.FromArgb(27, 38, 56)
                : Color.White;

            Color surfaceAlt = dark
                ? Color.FromArgb(34, 47, 68)
                : Color.FromArgb(235, 240, 247);

            Color primaryText = dark
                ? Color.FromArgb(235, 241, 249)
                : Color.FromArgb(31, 48, 72);

            Color mutedText = dark
                ? Color.FromArgb(164, 178, 199)
                : Color.FromArgb(105, 122, 145);

            BackColor = background;

            _rootPanel.BackColor = background;

            _headerPanel.BackColor = background;

            _filterPanel.BackColor = surface;

            _filterLayout.BackColor = surface;

            flpApplications.BackColor = background;

            lblTitle.ForeColor = primaryText;

            lblSubtitle.ForeColor = mutedText;

            lblResultCount.ForeColor = mutedText;

            txtSearch.BackColor = surfaceAlt;

            cmbCategory.BackColor = surfaceAlt;

            cmbCategory.ForeColor = primaryText;

            ApplySearchTheme();

            foreach (Control control in flpApplications.Controls)
            {
                ApplyThemeToCard(control);
            }

            Invalidate(true);
        }

        // =========================================
        // DISPOSE
        // =========================================

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                ClearApplicationCards();
            }

            base.Dispose(disposing);
        }
    }

    // =============================================
    // UYGULAMA İŞLEM EVENT BİLGİLERİ
    // =============================================

    public class ApplicationActionRequestedEventArgs : EventArgs
    {
        public ApplicationItem Application { get; private set; }

        public ApplicationActionRequestedEventArgs(
            ApplicationItem application)
        {
            Application = application;
        }
    }
}
