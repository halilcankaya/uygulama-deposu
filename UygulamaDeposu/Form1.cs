
using System;
using System.Drawing;
using System.ComponentModel;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.Win32;

using UygulamaDeposu.Pages;

namespace UygulamaDeposu
{
    public partial class MainForm : Form
    {
        private bool _isApplyingTheme;
        private bool _themeEventConnected;

        private WindowsPage _windowsPage;
        private ApplicationsPage _applicationsPage;
        private Panel _placeholderPage;

        private const int WM_SETTINGCHANGE = 0x001A;
        private const int WM_THEMECHANGED = 0x031A;
        private const int WM_SYSCOLORCHANGE = 0x0015;

        private const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;
        private const int DWMWA_USE_IMMERSIVE_DARK_MODE_LEGACY = 19;

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(
            IntPtr hwnd,
            int dwAttribute,
            ref int pvAttribute,
            int cbAttribute
        );

        // =========================================
        // CONSTRUCTOR
        // =========================================

        public MainForm()
        {
            InitializeComponent();

            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true
            );

            UpdateStyles();

            EnableDoubleBuffering(this);
            EnableDoubleBuffering(pnlWorkspace);
            EnableDoubleBuffering(pnlContent);
            EnableDoubleBuffering(pnlSidebar);
            EnableDoubleBuffering(pnlHeader);
            EnableDoubleBuffering(tblDashboard);
            EnableDoubleBuffering(flpNavigation);

            if (IsDesignEnvironment())
                return;

            ConnectNavigationEvents();
            ConnectSearchEvents();

            ShowHomePage();
            ApplySystemTheme();

            SystemEvents.UserPreferenceChanged +=
                SystemEvents_UserPreferenceChanged;

            _themeEventConnected = true;
        }

        // =========================================
        // DESIGNER KONTROLÜ
        // =========================================

        private bool IsDesignEnvironment()
        {
            return LicenseManager.UsageMode ==
                       LicenseUsageMode.Designtime
                   || DesignMode;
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
                // Desteklenmeyen kontroller normal çizime devam eder.
            }
        }

        // =========================================
        // WINDOWS BAŞLIK ÇUBUĞU TEMASI
        // =========================================

        private void ApplyTitleBarTheme(bool dark)
        {
            if (!IsHandleCreated || IsDisposed)
                return;

            try
            {
                int useDarkMode = dark ? 1 : 0;

                int result = DwmSetWindowAttribute(
                    Handle,
                    DWMWA_USE_IMMERSIVE_DARK_MODE,
                    ref useDarkMode,
                    sizeof(int)
                );

                if (result != 0)
                {
                    DwmSetWindowAttribute(
                        Handle,
                        DWMWA_USE_IMMERSIVE_DARK_MODE_LEGACY,
                        ref useDarkMode,
                        sizeof(int)
                    );
                }
            }
            catch
            {
                // Desteklenmeyen sistemlerde uygulama çalışmaya devam eder.
            }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);

            if (!IsDesignEnvironment())
            {
                ApplyTitleBarTheme(IsWindowsDarkTheme());
            }
        }

        // =========================================
        // MENÜ EVENT BAĞLANTILARI
        // =========================================

        private void ConnectNavigationEvents()
        {
            btnHome.Click += NavigationButton_Click;
            btnWindows.Click += NavigationButton_Click;
            btnApplications.Click += NavigationButton_Click;
            btnDownloads.Click += NavigationButton_Click;
            btnHistory.Click += NavigationButton_Click;
            btnSettings.Click += NavigationButton_Click;
            btnAbout.Click += NavigationButton_Click;

            btnHeroExplore.Click += delegate
            {
                SelectNavigationButton(btnWindows);
            };

            btnWindowsExplore.Click += delegate
            {
                SelectNavigationButton(btnWindows);
            };

            btnAppsExplore.Click += delegate
            {
                SelectNavigationButton(btnApplications);
            };
        }

        private void NavigationButton_Click(
            object sender,
            EventArgs e)
        {
            SelectNavigationButton(sender as Button);
        }

        // =========================================
        // MENÜ SEÇİMİ
        // =========================================

        private void SelectNavigationButton(
            Button selectedButton)
        {
            if (selectedButton == null)
                return;

            foreach (Control control in flpNavigation.Controls)
            {
                Button navigationButton = control as Button;

                if (navigationButton == null)
                    continue;

                navigationButton.Tag =
                    Object.ReferenceEquals(
                        navigationButton,
                        selectedButton)
                        ? "nav-selected"
                        : "nav";
            }

            ApplySystemTheme();

            NavigateToPage(selectedButton.Name);
        }

        // =========================================
        // SAYFA YÖNLENDİRME
        // =========================================

        private void NavigateToPage(string buttonName)
        {
            switch (buttonName)
            {
                case "btnHome":
                    ShowHomePage();
                    break;

                case "btnWindows":
                    ShowWindowsPage();
                    break;

                case "btnApplications":
                    ShowApplicationsPage();
                    break;

                case "btnDownloads":
                    ShowPlaceholderPage(
                        "İndirilenler",
                        "İndirme kayıtları bu bölümde gösterilecek."
                    );
                    break;

                case "btnHistory":
                    ShowPlaceholderPage(
                        "Geçmiş",
                        "Geçmiş kayıtları bu bölümde gösterilecek."
                    );
                    break;

                case "btnSettings":
                    ShowSettingsPage();
                    break;

                case "btnAbout":
                    ShowPlaceholderPage(
                        "Hakkında",
                        "Uygulama Deposu hakkında bilgiler."
                    );
                    break;
            }
        }

        // =========================================
        // ANA SAYFA
        // =========================================

        private void ShowHomePage()
        {
            pnlContent.SuspendLayout();

            try
            {
                RemovePlaceholderPage();

                if (_windowsPage != null)
                {
                    _windowsPage.Visible = false;
                }

                if (_applicationsPage != null)
                {
                    _applicationsPage.Visible = false;
                }

                pnlContent.Padding = new Padding(16);

                pnlHeader.Visible = true;

                tblDashboard.Visible = true;
                tblDashboard.BringToFront();

                lblMainTitle.Text = "Uygulama Deposu";

                lblMainSubtitle.Text =
                    "Windows ve uygulamalarınızı kolayca yönetin.";
            }
            finally
            {
                pnlContent.ResumeLayout(true);
            }
        }

        // =========================================
        // WINDOWS SAYFASI
        // =========================================

        private void ShowWindowsPage()
        {
            bool dark = IsWindowsDarkTheme();

            pnlContent.SuspendLayout();
            pnlWorkspace.SuspendLayout();

            try
            {
                RemovePlaceholderPage();

                if (_applicationsPage != null)
                {
                    _applicationsPage.Visible = false;
                }

                if (_windowsPage == null ||
                    _windowsPage.IsDisposed)
                {
                    _windowsPage = new WindowsPage(dark);

                    _windowsPage.Dock = DockStyle.Fill;
                    _windowsPage.Margin = Padding.Empty;
                    _windowsPage.Visible = false;

                    EnableDoubleBuffering(_windowsPage);

                    pnlContent.Controls.Add(_windowsPage);
                }
                else
                {
                    _windowsPage.Visible = false;

                    _windowsPage.ApplyTheme(dark);
                    _windowsPage.RefreshWindowsVersions();
                }

                tblDashboard.Visible = false;

                pnlHeader.Visible = false;

                pnlContent.Padding = Padding.Empty;

                _windowsPage.ApplyTheme(dark);
                _windowsPage.Visible = true;
                _windowsPage.BringToFront();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Windows sayfası açılırken hata oluştu.\n\n"
                    + ex.Message,
                    "Windows Sayfası Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                if (_windowsPage != null)
                {
                    pnlContent.Controls.Remove(_windowsPage);
                    _windowsPage.Dispose();
                    _windowsPage = null;
                }

                ShowHomePage();
            }
            finally
            {
                pnlWorkspace.ResumeLayout(true);
                pnlContent.ResumeLayout(true);
            }
        }

        // =========================================
        // UYGULAMALAR SAYFASI
        // =========================================

        private void ShowApplicationsPage()
        {
            bool dark = IsWindowsDarkTheme();

            pnlContent.SuspendLayout();
            pnlWorkspace.SuspendLayout();

            try
            {
                RemovePlaceholderPage();

                if (_windowsPage != null)
                {
                    _windowsPage.Visible = false;
                }

                if (_applicationsPage == null ||
                    _applicationsPage.IsDisposed)
                {
                    // Uygulamalar sayfası ilk kez oluşturulur.
                    _applicationsPage =
                        new ApplicationsPage(dark);

                    _applicationsPage.Dock = DockStyle.Fill;
                    _applicationsPage.Margin = Padding.Empty;

                    // Tema uygulanana kadar gizli tutulur.
                    _applicationsPage.Visible = false;

                    EnableDoubleBuffering(_applicationsPage);

                    pnlContent.Controls.Add(_applicationsPage);
                }
                else
                {
                    _applicationsPage.Visible = false;

                    _applicationsPage.ApplyTheme(dark);
                    _applicationsPage.RefreshApplications();
                }

                // Ana sayfa ve genel başlık gizlenir.
                tblDashboard.Visible = false;
                pnlHeader.Visible = false;

                pnlContent.Padding = Padding.Empty;

                // Son tema uygulanır ve sayfa gösterilir.
                _applicationsPage.ApplyTheme(dark);

                _applicationsPage.Visible = true;
                _applicationsPage.BringToFront();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Uygulamalar sayfası açılırken hata oluştu.\n\n"
                    + ex.Message,
                    "Uygulamalar Sayfası Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                if (_applicationsPage != null)
                {
                    pnlContent.Controls.Remove(_applicationsPage);
                    _applicationsPage.Dispose();
                    _applicationsPage = null;
                }

                ShowHomePage();
            }
            finally
            {
                pnlWorkspace.ResumeLayout(true);
                pnlContent.ResumeLayout(true);
            }
        }

        // =========================================
        // AYARLAR SAYFASI
        // =========================================

        private void ShowSettingsPage()
        {
            ShowPlaceholderPage(
                "Ayarlar",
                "Uygulama ayarlarını ve Windows kataloğunu buradan yönetebilirsiniz."
            );
        }

        // =========================================
        // WINDOWS SÜRÜMLERİNİ YÖNETME EKRANI
        // =========================================

        private void OpenWindowsManagementForm_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                using (WindowsManagementForm managementForm =
                    new WindowsManagementForm(IsWindowsDarkTheme()))
                {
                    managementForm.ShowDialog(this);
                }

                if (_windowsPage != null &&
                    !_windowsPage.IsDisposed)
                {
                    _windowsPage.RefreshWindowsVersions();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Windows yönetim ekranı açılırken hata oluştu.\n\n"
                    + ex.Message,
                    "Yönetim Ekranı Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // =========================================
        // GEÇİCİ SAYFALAR VE AYARLAR ARAYÜZÜ
        // =========================================

        private void ShowPlaceholderPage(
            string pageTitle,
            string pageDescription)
        {
            bool dark = IsWindowsDarkTheme();

            Color surface = dark
                ? Color.FromArgb(27, 38, 56)
                : Color.White;

            Color primaryText = dark
                ? Color.FromArgb(235, 241, 249)
                : Color.FromArgb(31, 48, 72);

            Color mutedText = dark
                ? Color.FromArgb(164, 178, 199)
                : Color.FromArgb(105, 122, 145);

            pnlContent.SuspendLayout();

            try
            {
                RemovePlaceholderPage();

                if (_windowsPage != null)
                {
                    _windowsPage.Visible = false;
                }

                if (_applicationsPage != null)
                {
                    _applicationsPage.Visible = false;
                }

                tblDashboard.Visible = false;

                pnlHeader.Visible = true;
                pnlContent.Padding = new Padding(16);

                lblMainTitle.Text = pageTitle;
                lblMainSubtitle.Text = pageDescription;

                _placeholderPage = new Panel
                {
                    Name = "pnlPlaceholderPage",
                    Dock = DockStyle.Fill,
                    BackColor = surface,
                    BorderStyle = BorderStyle.FixedSingle,
                    Tag = "card",
                    Visible = false
                };

                Label lblTitle = new Label
                {
                    Name = "lblPlaceholderTitle",
                    AutoSize = false,
                    Location = new Point(20, 30),
                    Size = new Size(600, 45),
                    Text = pageTitle,
                    Font = new Font(
                        "Segoe UI",
                        19F,
                        FontStyle.Bold
                    ),
                    ForeColor = primaryText,
                    BackColor = Color.Transparent,
                    Tag = "primary"
                };

                Label lblDescription = new Label
                {
                    Name = "lblPlaceholderDescription",
                    AutoSize = false,
                    Location = new Point(22, 85),
                    Size = new Size(750, 55),
                    Text = pageDescription,
                    Font = new Font("Segoe UI", 10F),
                    ForeColor = mutedText,
                    BackColor = Color.Transparent,
                    Tag = "muted"
                };

                Label lblStatus = new Label
                {
                    Name = "lblPlaceholderStatus",
                    AutoSize = false,
                    Location = new Point(22, 155),
                    Size = new Size(650, 35),
                    Text = pageTitle == "Ayarlar"
                        ? "Windows sürümlerini yönetmek için aşağıdaki düğmeyi kullanın."
                        : "Bu bölüm henüz hazırlanıyor.",
                    Font = new Font(
                        "Segoe UI",
                        10F,
                        FontStyle.Bold
                    ),
                    ForeColor = Color.FromArgb(25, 112, 220),
                    BackColor = Color.Transparent,
                    Tag = "primary"
                };

                _placeholderPage.Controls.Add(lblTitle);
                _placeholderPage.Controls.Add(lblDescription);
                _placeholderPage.Controls.Add(lblStatus);

                // Yalnızca Ayarlar sayfasında yönetim butonu oluşturulur.
                if (pageTitle == "Ayarlar")
                {
                    Button btnManageWindows = new Button
                    {
                        Name = "btnManageWindows",
                        Text = "Windows Sürümlerini Yönet",
                        Location = new Point(22, 210),
                        Size = new Size(270, 44),
                        Font = new Font(
                            "Segoe UI",
                            10F,
                            FontStyle.Bold
                        ),
                        BackColor = Color.FromArgb(25, 112, 220),
                        ForeColor = Color.White,
                        FlatStyle = FlatStyle.Flat,
                        Cursor = Cursors.Hand,
                        Tag = "accentButton",
                        UseVisualStyleBackColor = false
                    };

                    btnManageWindows.FlatAppearance.BorderSize = 0;

                    btnManageWindows.Click +=
                        OpenWindowsManagementForm_Click;

                    _placeholderPage.Controls.Add(btnManageWindows);
                }

                EnableDoubleBuffering(_placeholderPage);

                pnlContent.Controls.Add(_placeholderPage);

                ApplySystemTheme();

                _placeholderPage.Visible = true;
                _placeholderPage.BringToFront();
            }
            finally
            {
                pnlContent.ResumeLayout(true);
            }
        }

        private void RemovePlaceholderPage()
        {
            if (_placeholderPage == null)
                return;

            _placeholderPage.Visible = false;

            pnlContent.Controls.Remove(_placeholderPage);

            _placeholderPage.Dispose();

            _placeholderPage = null;
        }

        // =========================================
        // GENEL ARAMA KUTUSU
        // =========================================

        private void ConnectSearchEvents()
        {
            txtSearch.Enter += delegate
            {
                if (txtSearch.Text == "Ara...")
                {
                    txtSearch.Clear();
                }
            };

            txtSearch.Leave += delegate
            {
                if (string.IsNullOrWhiteSpace(txtSearch.Text))
                {
                    txtSearch.Text = "Ara...";
                }
            };

            txtSearch.KeyDown -= MainSearch_KeyDown;
            txtSearch.KeyDown += MainSearch_KeyDown;
        }

        private void MainSearch_KeyDown(
            object sender,
            KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter)
                return;

            e.Handled = true;
            e.SuppressKeyPress = true;

            string query = txtSearch.Text.Trim();

            if (string.IsNullOrWhiteSpace(query) ||
                query == "Ara...")
            {
                return;
            }

            string normalized = query.ToLowerInvariant();

            if (IsWindowsSearch(normalized))
            {
                SelectNavigationButton(btnWindows);

                if (_windowsPage != null)
                {
                    _windowsPage.SetSearchText(query);
                }

                return;
            }

            if (normalized.Contains("indirilen") ||
                normalized.Contains("download"))
            {
                SelectNavigationButton(btnDownloads);
                return;
            }

            if (normalized.Contains("geçmiş") ||
                normalized.Contains("history"))
            {
                SelectNavigationButton(btnHistory);
                return;
            }

            if (normalized.Contains("ayar") ||
                normalized.Contains("settings"))
            {
                SelectNavigationButton(btnSettings);
                return;
            }

            if (normalized.Contains("hakkında") ||
                normalized.Contains("about"))
            {
                SelectNavigationButton(btnAbout);
                return;
            }

            // Diğer aramalar uygulama kataloğunda yapılır.
            SelectNavigationButton(btnApplications);

            if (_applicationsPage != null)
            {
                _applicationsPage.SetSearchText(query);
            }
        }

        private bool IsWindowsSearch(string query)
        {
            return query == "xp" ||
                   query == "vista" ||
                   query.StartsWith("windows ") ||
                   query == "windows" ||
                   query.StartsWith("win ") ||
                   query.Contains("windows");
        }

        // =========================================
        // SİSTEM TEMASI
        // =========================================

        private void ApplySystemTheme()
        {
            if (_isApplyingTheme || IsDisposed)
                return;

            _isApplyingTheme = true;

            try
            {
                bool dark = IsWindowsDarkTheme();

                ApplyTitleBarTheme(dark);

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

                Color accent = Color.FromArgb(25, 112, 220);

                Color blueCard = dark
                    ? Color.FromArgb(34, 58, 88)
                    : Color.FromArgb(230, 240, 253);

                Color purpleCard = dark
                    ? Color.FromArgb(55, 48, 82)
                    : Color.FromArgb(241, 237, 251);

                Color purple = Color.FromArgb(112, 82, 205);

                BackColor = background;

                ApplyThemeToControls(
                    this,
                    background,
                    surface,
                    surfaceAlt,
                    primaryText,
                    mutedText,
                    accent,
                    blueCard,
                    purpleCard,
                    purple
                );

                if (_windowsPage != null &&
                    !_windowsPage.IsDisposed)
                {
                    _windowsPage.ApplyTheme(dark);
                }

                if (_applicationsPage != null &&
                    !_applicationsPage.IsDisposed)
                {
                    _applicationsPage.ApplyTheme(dark);
                }

                lblThemeIcon.Text = dark ? "☾" : "☼";

                lblThemeIcon.ForeColor = dark
                    ? Color.FromArgb(166, 195, 255)
                    : Color.FromArgb(205, 153, 40);

                lblThemeTitle.Text = dark
                    ? "Otomatik tema · Koyu"
                    : "Otomatik tema · Açık";
            }
            finally
            {
                _isApplyingTheme = false;
            }
        }

        // =========================================
        // WINDOWS TEMA BİLGİSİ
        // =========================================

        private bool IsWindowsDarkTheme()
        {
            try
            {
                using (RegistryKey key =
                    Registry.CurrentUser.OpenSubKey(
                        @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize"))
                {
                    if (key == null)
                        return false;

                    object value =
                        key.GetValue("AppsUseLightTheme", 1);

                    return Convert.ToInt32(value) == 0;
                }
            }
            catch
            {
                return false;
            }
        }

        // =========================================
        // ANA FORM TEMASI
        // =========================================

        private void ApplyThemeToControls(
            Control parent,
            Color background,
            Color surface,
            Color surfaceAlt,
            Color primaryText,
            Color mutedText,
            Color accent,
            Color blueCard,
            Color purpleCard,
            Color purple)
        {
            foreach (Control control in parent.Controls)
            {
                string role = control.Tag as string;

                switch (role)
                {
                    case "background":
                        control.BackColor = background;
                        break;

                    case "surface":
                        control.BackColor = surface;
                        break;

                    case "surfaceAlt":
                        control.BackColor = surfaceAlt;
                        break;

                    case "card":
                        control.BackColor = surface;
                        break;

                    case "primary":
                        control.ForeColor = primaryText;
                        break;

                    case "muted":
                        control.ForeColor = mutedText;
                        break;

                    case "blueCard":
                        control.BackColor = blueCard;
                        break;

                    case "purpleCard":
                        control.BackColor = purpleCard;
                        break;

                    case "hero":
                        control.BackColor =
                            Color.FromArgb(12, 55, 112);
                        break;

                    case "white":
                        control.ForeColor = Color.White;
                        break;

                    case "nav":
                        StyleNavigationButton(
                            control as Button,
                            false,
                            surfaceAlt,
                            primaryText,
                            accent
                        );
                        break;

                    case "nav-selected":
                        StyleNavigationButton(
                            control as Button,
                            true,
                            surfaceAlt,
                            primaryText,
                            accent
                        );
                        break;

                    case "accentButton":
                        StyleActionButton(
                            control as Button,
                            accent,
                            Color.White
                        );
                        break;

                    case "purpleButton":
                        StyleActionButton(
                            control as Button,
                            purple,
                            Color.White
                        );
                        break;

                    case "heroButton":
                        StyleActionButton(
                            control as Button,
                            Color.White,
                            Color.FromArgb(20, 85, 160)
                        );
                        break;

                    case "secondaryButton":
                        StyleActionButton(
                            control as Button,
                            surfaceAlt,
                            primaryText
                        );
                        break;

                    case "search":
                        control.BackColor = surfaceAlt;
                        control.ForeColor = mutedText;
                        break;
                }

                ApplyThemeToControls(
                    control,
                    background,
                    surface,
                    surfaceAlt,
                    primaryText,
                    mutedText,
                    accent,
                    blueCard,
                    purpleCard,
                    purple
                );
            }
        }

        // =========================================
        // MENÜ BUTONU TASARIMI
        // =========================================

        private void StyleNavigationButton(
            Button button,
            bool selected,
            Color hoverColor,
            Color textColor,
            Color accent)
        {
            if (button == null)
                return;

            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;

            button.FlatAppearance.MouseOverBackColor =
                selected
                    ? ControlPaint.Light(accent, 0.08f)
                    : hoverColor;

            button.FlatAppearance.MouseDownBackColor = accent;

            button.BackColor = selected
                ? accent
                : Color.Transparent;

            button.ForeColor = selected
                ? Color.White
                : textColor;

            button.Font = new Font(
                "Segoe UI",
                10F,
                selected
                    ? FontStyle.Bold
                    : FontStyle.Regular
            );

            button.TextAlign = ContentAlignment.MiddleLeft;
            button.UseVisualStyleBackColor = false;

            button.Image = GetNavigationIcon(
                button.Name,
                selected
            );

            button.ImageAlign = ContentAlignment.MiddleLeft;

            button.TextImageRelation =
                TextImageRelation.ImageBeforeText;

            button.Padding = new Padding(12, 0, 4, 0);
        }

        // =========================================
        // MENÜ İKONLARI
        // =========================================

        private Image GetNavigationIcon(
            string buttonName,
            bool selected)
        {
            switch (buttonName)
            {
                case "btnHome":
                    return selected
                        ? Properties.Resources.NavHomeSelected
                        : Properties.Resources.NavHome;

                case "btnWindows":
                    return selected
                        ? Properties.Resources.NavWindowsSelected
                        : Properties.Resources.NavWindows;

                case "btnApplications":
                    return selected
                        ? Properties.Resources.NavApplicationsSelected
                        : Properties.Resources.NavApplications;

                case "btnDownloads":
                    return selected
                        ? Properties.Resources.NavDownloadsSelected
                        : Properties.Resources.NavDownloads;

                case "btnHistory":
                    return selected
                        ? Properties.Resources.NavHistorySelected
                        : Properties.Resources.NavHistory;

                case "btnSettings":
                    return selected
                        ? Properties.Resources.NavSettingsSelected
                        : Properties.Resources.NavSettings;

                case "btnAbout":
                    return selected
                        ? Properties.Resources.NavAboutSelected
                        : Properties.Resources.NavAbout;

                default:
                    return null;
            }
        }

        // =========================================
        // İŞLEM BUTONU TASARIMI
        // =========================================

        private void StyleActionButton(
            Button button,
            Color backColor,
            Color foreColor)
        {
            if (button == null)
                return;

            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;

            button.FlatAppearance.MouseOverBackColor =
                ControlPaint.Light(backColor, 0.10F);

            button.FlatAppearance.MouseDownBackColor =
                ControlPaint.Dark(backColor, 0.08F);

            button.BackColor = backColor;
            button.ForeColor = foreColor;

            button.UseVisualStyleBackColor = false;
        }

        // =========================================
        // WINDOWS TEMA DEĞİŞİKLİĞİ
        // =========================================

        private void SystemEvents_UserPreferenceChanged(
            object sender,
            UserPreferenceChangedEventArgs e)
        {
            if (IsDisposed || !IsHandleCreated)
                return;

            try
            {
                BeginInvoke(
                    (MethodInvoker)delegate
                    {
                        ApplySystemTheme();
                    }
                );
            }
            catch (InvalidOperationException)
            {
                // Form kapanırken gelen tema bildirimi yok sayılır.
            }
        }

        // =========================================
        // WINDOWS MESAJLARI
        // =========================================

        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);

            if (_themeEventConnected &&
                (
                    m.Msg == WM_SETTINGCHANGE ||
                    m.Msg == WM_THEMECHANGED ||
                    m.Msg == WM_SYSCOLORCHANGE
                ))
            {
                if (!IsDisposed && IsHandleCreated)
                {
                    try
                    {
                        BeginInvoke(
                            (MethodInvoker)delegate
                            {
                                ApplySystemTheme();
                            }
                        );
                    }
                    catch (InvalidOperationException)
                    {
                        // Form kapanırken gelen Windows tema bildirimi yok sayılır.
                    }
                }
            }
        }

        // =========================================
        // FORM KAPANIŞI
        // =========================================

        protected override void OnFormClosed(
            FormClosedEventArgs e)
        {
            if (_themeEventConnected)
            {
                SystemEvents.UserPreferenceChanged -=
                    SystemEvents_UserPreferenceChanged;

                _themeEventConnected = false;
            }

            base.OnFormClosed(e);
        }
    }
}
