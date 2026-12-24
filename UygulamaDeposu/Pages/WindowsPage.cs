
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;

using UygulamaDeposu.Data.Database;
using UygulamaDeposu.Data.Repositories;

namespace UygulamaDeposu.Pages
{
    public partial class WindowsPage : UserControl
    {
        private readonly WindowsRepository _repository;

        private bool _isDarkTheme;
        private bool _isSearchPlaceholder;
        private bool _isUpdatingSearchText;
        private bool _isApplyingFilters;

        private const string SearchPlaceholder = "Windows ara...";

        private const uint MinimumDarkScrollbarBuild = 17763;

        public event EventHandler<WindowsDownloadRequestedEventArgs>
            DownloadRequested;

        // =========================================
        // WINDOWS SÜRÜM BİLGİSİ
        // =========================================

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct RTL_OSVERSIONINFOEX
        {
            public uint dwOSVersionInfoSize;
            public uint dwMajorVersion;
            public uint dwMinorVersion;
            public uint dwBuildNumber;
            public uint dwPlatformId;

            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
            public string szCSDVersion;

            public ushort wServicePackMajor;
            public ushort wServicePackMinor;
            public ushort wSuiteMask;
            public byte wProductType;
            public byte wReserved;
        }

        [DllImport("ntdll.dll", CharSet = CharSet.Unicode)]
        private static extern int RtlGetVersion(
            ref RTL_OSVERSIONINFOEX versionInfo
        );

        // =========================================
        // WINDOWS YEREL TEMA API'Sİ
        // =========================================

        [DllImport(
            "uxtheme.dll",
            CharSet = CharSet.Unicode,
            ExactSpelling = true)]
        private static extern int SetWindowTheme(
            IntPtr hWnd,
            string pszSubAppName,
            string pszSubIdList
        );

        // =========================================
        // CONSTRUCTOR
        // =========================================

        public WindowsPage() : this(false)
        {
        }

        public WindowsPage(bool darkTheme)
        {
            InitializeComponent();

            _repository = new WindowsRepository();
            _isDarkTheme = darkTheme;

            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true
            );

            UpdateStyles();

            EnableDoubleBuffering(this);
            EnableDoubleBuffering(flpSupported);
            EnableDoubleBuffering(flpUnsupported);

            if (System.ComponentModel.LicenseManager.UsageMode ==
                System.ComponentModel.LicenseUsageMode.Designtime ||
                DesignMode)
            {
                return;
            }

            ConfigureControls();
            ConnectEvents();

            ApplyTheme(darkTheme);
            RefreshWindowsVersions();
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
        // KONTROLLERİ HAZIRLA
        // =========================================

        private void ConfigureControls()
        {
            if (cmbStatus.Items.Count == 0)
            {
                cmbStatus.Items.Add("Tüm Windows");
                cmbStatus.Items.Add("Desteklenen");
                cmbStatus.Items.Add("Desteklenmeyen");
            }

            if (cmbStatus.SelectedIndex < 0)
            {
                cmbStatus.SelectedIndex = 0;
            }

            flpSupported.FlowDirection = FlowDirection.TopDown;
            flpSupported.WrapContents = false;
            flpSupported.AutoScroll = true;

            flpUnsupported.FlowDirection = FlowDirection.TopDown;
            flpUnsupported.WrapContents = false;
            flpUnsupported.AutoScroll = true;

            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                txtSearch.Text = SearchPlaceholder;
            }

            _isSearchPlaceholder = string.Equals(
                txtSearch.Text,
                SearchPlaceholder,
                StringComparison.OrdinalIgnoreCase
            );

            HideDesignerEmptyLabels();
        }

        private void HideDesignerEmptyLabels()
        {
            string[] names =
            {
                "lblSupportedEmpty",
                "lblUnsupportedEmpty",
                "lblSupportedEmptyMessage",
                "lblUnsupportedEmptyMessage"
            };

            foreach (string name in names)
            {
                Control[] controls = Controls.Find(name, true);

                foreach (Control control in controls)
                {
                    control.Visible = false;
                }
            }
        }

        // =========================================
        // EVENT BAĞLANTILARI
        // =========================================

        private void ConnectEvents()
        {
            txtSearch.TextChanged -= txtSearch_TextChanged;
            txtSearch.TextChanged += txtSearch_TextChanged;

            txtSearch.Enter -= txtSearch_Enter;
            txtSearch.Enter += txtSearch_Enter;

            txtSearch.Leave -= txtSearch_Leave;
            txtSearch.Leave += txtSearch_Leave;

            cmbStatus.SelectedIndexChanged -=
                cmbStatus_SelectedIndexChanged;

            cmbStatus.SelectedIndexChanged +=
                cmbStatus_SelectedIndexChanged;

            flpSupported.SizeChanged += FlowPanel_SizeChanged;
            flpUnsupported.SizeChanged += FlowPanel_SizeChanged;
        }

        // =========================================
        // WINDOWS ARAMA
        // ÖNEMLİ: Yer tutucu değişimi listeyi yenilemez.
        // =========================================

        private void txtSearch_Enter(object sender, EventArgs e)
        {
            if (!_isSearchPlaceholder)
                return;

            _isUpdatingSearchText = true;
            _isSearchPlaceholder = false;

            txtSearch.Clear();

            _isUpdatingSearchText = false;

            // Burada ApplyFilters ÇAĞRILMAZ.
            // Yer tutucunun silinmesi arama sorgusunu değiştirmez.
            // Kartların yeniden oluşturulması önlenir.
            ApplySearchTheme();
        }

        private void txtSearch_Leave(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtSearch.Text))
                return;

            _isUpdatingSearchText = true;
            _isSearchPlaceholder = true;

            txtSearch.Text = SearchPlaceholder;

            _isUpdatingSearchText = false;

            // KRİTİK DÜZELTME:
            // Burada ApplyFilters ÇAĞRILMAZ.
            //
            // Arama kutusu boşken yer tutucu gösterilmesi,
            // arama sonuçlarını değiştirmez.
            //
            // Önceki kod burada kartları ve İndir düğmelerini
            // siliyor, fare tıklaması sırasında Button
            // nesnesinin Dispose edilmesine neden oluyordu.

            ApplySearchTheme();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (_isUpdatingSearchText)
                return;

            _isSearchPlaceholder = string.Equals(
                txtSearch.Text,
                SearchPlaceholder,
                StringComparison.OrdinalIgnoreCase
            );

            ApplyFilters();
            ApplySearchTheme();
        }

        private void cmbStatus_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            ApplyFilters();
        }

        public void SetSearchText(string searchText)
        {
            string value = searchText ?? string.Empty;

            _isUpdatingSearchText = true;

            _isSearchPlaceholder =
                string.IsNullOrWhiteSpace(value);

            txtSearch.Text = _isSearchPlaceholder
                ? SearchPlaceholder
                : value;

            _isUpdatingSearchText = false;

            ApplyFilters();
            ApplySearchTheme();

            if (Visible)
            {
                txtSearch.Focus();

                if (!_isSearchPlaceholder)
                {
                    txtSearch.SelectionStart = txtSearch.TextLength;
                }
            }
        }

        private void ApplySearchTheme()
        {
            if (txtSearch == null || txtSearch.IsDisposed)
                return;

            txtSearch.ForeColor = _isSearchPlaceholder
                ? (_isDarkTheme
                    ? Color.FromArgb(164, 178, 199)
                    : Color.FromArgb(105, 122, 145))
                : (_isDarkTheme
                    ? Color.FromArgb(235, 241, 249)
                    : Color.FromArgb(31, 48, 72));
        }

        // =========================================
        // VERİTABANI KAYITLARI
        // =========================================

        public void RefreshWindowsVersions()
        {
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            if (IsDisposed || Disposing || _isApplyingFilters)
                return;

            _isApplyingFilters = true;

            try
            {
                string searchText = _isSearchPlaceholder
                    ? string.Empty
                    : txtSearch.Text.Trim();

                bool? supportFilter = GetSupportFilter();

                List<WindowsVersionItem> versions =
                    _repository.Search(
                        searchText,
                        supportFilter
                    );

                List<WindowsVersionItem> supported =
                    new List<WindowsVersionItem>();

                List<WindowsVersionItem> unsupported =
                    new List<WindowsVersionItem>();

                foreach (WindowsVersionItem item in versions)
                {
                    if (item.IsSupported)
                    {
                        supported.Add(item);
                    }
                    else
                    {
                        unsupported.Add(item);
                    }
                }

                SuspendLayout();
                flpSupported.SuspendLayout();
                flpUnsupported.SuspendLayout();

                try
                {
                    RenderGroup(
                        flpSupported,
                        supported,
                        true
                    );

                    RenderGroup(
                        flpUnsupported,
                        unsupported,
                        false
                    );

                    ApplyTheme(_isDarkTheme);
                }
                finally
                {
                    flpSupported.ResumeLayout(true);
                    flpUnsupported.ResumeLayout(true);
                    ResumeLayout(true);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Windows kayıtları yüklenirken hata oluştu.\n\n"
                    + ex.Message,
                    "Veritabanı Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            finally
            {
                _isApplyingFilters = false;
            }
        }

        private bool? GetSupportFilter()
        {
            string selectedStatus = cmbStatus.Text.Trim();

            if (string.Equals(
                selectedStatus,
                "Desteklenen",
                StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            if (string.Equals(
                selectedStatus,
                "Desteklenmeyen",
                StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            return null;
        }

        // =========================================
        // WINDOWS LİSTE GRUPLARI
        // =========================================

        private void RenderGroup(
            FlowLayoutPanel flowPanel,
            List<WindowsVersionItem> versions,
            bool isSupportedGroup)
        {
            ClearFlowPanel(flowPanel);

            if (versions.Count == 0)
            {
                Label emptyLabel = new Label
                {
                    Name = "lblEmptyMessage",
                    AutoSize = false,
                    Width = GetCardWidth(flowPanel),
                    Height = 65,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Font = new Font("Segoe UI", 10F),
                    BackColor = _isDarkTheme
                        ? Color.FromArgb(27, 38, 56)
                        : Color.White,
                    ForeColor = _isDarkTheme
                        ? Color.FromArgb(164, 178, 199)
                        : Color.FromArgb(105, 122, 145),
                    Tag = "empty-message",

                    Text = isSupportedGroup
                        ? "Henüz desteklenen Windows sürümü eklenmedi."
                        : "Henüz desteklenmeyen Windows sürümü eklenmedi."
                };

                flowPanel.Controls.Add(emptyLabel);
                return;
            }

            foreach (WindowsVersionItem item in versions)
            {
                Panel card = CreateWindowsCard(item, flowPanel);
                flowPanel.Controls.Add(card);
            }
        }

        // =========================================
        // WINDOWS KARTI
        // =========================================

        private Panel CreateWindowsCard(
            WindowsVersionItem item,
            FlowLayoutPanel flowPanel)
        {
            Color surface = _isDarkTheme
                ? Color.FromArgb(27, 38, 56)
                : Color.White;

            Color primaryText = _isDarkTheme
                ? Color.FromArgb(235, 241, 249)
                : Color.FromArgb(35, 42, 55);

            Color mutedText = _isDarkTheme
                ? Color.FromArgb(164, 178, 199)
                : Color.FromArgb(95, 102, 115);

            int cardWidth = GetCardWidth(flowPanel);

            Panel card = new Panel
            {
                Name = "cardWindows" + item.WindowsVersionId,
                Width = cardWidth,
                Height = 132,
                Margin = new Padding(5, 5, 5, 8),
                BackColor = surface,
                BorderStyle = BorderStyle.FixedSingle,
                Tag = "windows-card"
            };

            PictureBox picLogo = new PictureBox
            {
                Name = "picWindowsLogo",
                Location = new Point(12, 18),
                Size = new Size(82, 82),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = surface
            };

            Image logo = LoadWindowsLogo(item.LogoFileName);

            if (logo != null)
            {
                picLogo.Image = logo;
            }
            else
            {
                picLogo.BackColor = _isDarkTheme
                    ? Color.FromArgb(34, 47, 68)
                    : Color.FromArgb(240, 243, 248);

                Label placeholder = new Label
                {
                    Dock = DockStyle.Fill,
                    Text = "WIN",
                    TextAlign = ContentAlignment.MiddleCenter,
                    Font = new Font(
                        "Segoe UI",
                        14F,
                        FontStyle.Bold
                    ),
                    ForeColor = mutedText,
                    BackColor = Color.Transparent
                };

                picLogo.Controls.Add(placeholder);
            }

            card.Controls.Add(picLogo);

            int textWidth = Math.Max(150, cardWidth - 245);

            Label lblName = new Label
            {
                Name = "lblWindowsName",
                Location = new Point(110, 13),
                Size = new Size(textWidth, 27),
                Text = item.Name,
                Font = new Font(
                    "Segoe UI",
                    12F,
                    FontStyle.Bold
                ),
                ForeColor = primaryText,
                AutoEllipsis = true,
                Tag = "primary"
            };

            card.Controls.Add(lblName);

            Label lblStatus = new Label
            {
                Name = "lblWindowsStatus",
                Location = new Point(111, 43),
                Size = new Size(textWidth, 22),
                Text = item.IsSupported
                    ? "Destekleniyor"
                    : "Desteklenmiyor",
                Font = new Font(
                    "Segoe UI",
                    9F,
                    FontStyle.Bold
                ),
                ForeColor = item.IsSupported
                    ? Color.FromArgb(30, 145, 85)
                    : Color.FromArgb(190, 65, 65),
                Tag = item.IsSupported
                    ? "supported-status"
                    : "unsupported-status"
            };

            card.Controls.Add(lblStatus);

            string note = !string.IsNullOrWhiteSpace(item.SupportNote)
                ? item.SupportNote
                : item.Description;

            Label lblNote = new Label
            {
                Name = "lblWindowsNote",
                Location = new Point(111, 70),
                Size = new Size(textWidth, 45),
                Text = string.IsNullOrWhiteSpace(note)
                    ? " "
                    : note,
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = mutedText,
                AutoEllipsis = true,
                Tag = "muted"
            };

            card.Controls.Add(lblNote);

            Button btnDownload = new Button
            {
                Name = "btnWindowsDownload",
                Location = new Point(cardWidth - 112, 46),
                Size = new Size(98, 37),
                Text = "İndir",
                Font = new Font(
                    "Segoe UI",
                    9F,
                    FontStyle.Bold
                ),
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Tag = item,
                UseVisualStyleBackColor = false
            };

            btnDownload.FlatAppearance.BorderSize = 0;

            btnDownload.Click += WindowsDownloadButton_Click;

            card.Controls.Add(btnDownload);

            return card;
        }

        // =========================================
        // KART GENİŞLİĞİ
        // =========================================

        private int GetCardWidth(FlowLayoutPanel flowPanel)
        {
            int width = flowPanel.ClientSize.Width;

            if (width <= 0)
                width = 700;

            width -= SystemInformation.VerticalScrollBarWidth;
            width -= 20;

            return Math.Max(460, width);
        }

        private void FlowPanel_SizeChanged(
            object sender,
            EventArgs e)
        {
            FlowLayoutPanel flowPanel =
                sender as FlowLayoutPanel;

            if (flowPanel == null || flowPanel.IsDisposed)
                return;

            int width = GetCardWidth(flowPanel);

            foreach (Control control in flowPanel.Controls)
            {
                if (!control.IsDisposed)
                {
                    control.Width = width;
                }
            }
        }

        // =========================================
        // WINDOWS LOGOSU
        // =========================================

        private Image LoadWindowsLogo(string logoFileName)
        {
            if (string.IsNullOrWhiteSpace(logoFileName))
                return null;

            try
            {
                if (Path.GetFileName(logoFileName) != logoFileName)
                    return null;

                string logoPath = Path.Combine(
                    DatabaseManager.WindowsImagesDirectory,
                    logoFileName
                );

                if (!File.Exists(logoPath))
                    return null;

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
        // LİSTEYİ TEMİZLE
        // =========================================

        private void ClearFlowPanel(FlowLayoutPanel flowPanel)
        {
            if (flowPanel == null || flowPanel.IsDisposed)
                return;

            flowPanel.SuspendLayout();

            try
            {
                while (flowPanel.Controls.Count > 0)
                {
                    Control control = flowPanel.Controls[0];

                    flowPanel.Controls.Remove(control);

                    DisposeControlImages(control);

                    control.Dispose();
                }
            }
            finally
            {
                flowPanel.ResumeLayout(true);
            }
        }

        private void DisposeControlImages(Control control)
        {
            if (control == null || control.IsDisposed)
                return;

            PictureBox pictureBox = control as PictureBox;

            if (pictureBox != null && pictureBox.Image != null)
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
        // İŞLETİM SİSTEMİ SÜRÜMÜNÜ ÖĞREN
        // =========================================

        private bool SupportsDarkNativeScrollBars()
        {
            try
            {
                RTL_OSVERSIONINFOEX version =
                    new RTL_OSVERSIONINFOEX();

                version.dwOSVersionInfoSize =
                    (uint)Marshal.SizeOf(
                        typeof(RTL_OSVERSIONINFOEX)
                    );

                version.szCSDVersion = string.Empty;

                int status = RtlGetVersion(ref version);

                if (status != 0)
                    return false;

                if (version.dwMajorVersion > 10)
                    return true;

                if (version.dwMajorVersion == 10 &&
                    version.dwBuildNumber >= MinimumDarkScrollbarBuild)
                {
                    return true;
                }

                return false;
            }
            catch
            {
                return false;
            }
        }

        // =========================================
        // KAYDIRMA ÇUBUĞI TEMASI
        // =========================================

        private void ApplyNativeScrollBarThemes(
            Control parent,
            bool dark)
        {
            if (parent == null || parent.IsDisposed)
                return;

            ScrollableControl scrollable =
                parent as ScrollableControl;

            bool hasScrollBar =
                scrollable != null &&
                (
                    scrollable.AutoScroll ||
                    parent is FlowLayoutPanel
                );

            if (hasScrollBar)
            {
                ApplyNativeScrollBarTheme(parent, dark);
            }

            foreach (Control child in parent.Controls)
            {
                ApplyNativeScrollBarThemes(child, dark);
            }
        }

        private void ApplyNativeScrollBarTheme(
            Control control,
            bool dark)
        {
            if (control == null || control.IsDisposed)
                return;

            try
            {
                IntPtr handle = control.Handle;

                if (dark)
                {
                    SetWindowTheme(
                        handle,
                        "DarkMode_Explorer",
                        "ScrollBar"
                    );
                }
                else
                {
                    SetWindowTheme(
                        handle,
                        null,
                        null
                    );
                }

                control.Invalidate(true);
            }
            catch
            {
                // Kaydırma çubuğu varsayılan şekilde çalışmaya devam eder.
            }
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

            BackColor = background;

            ApplyThemeToControls(this, dark, false);

            ApplySearchTheme();

            bool useDarkScrollBars =
                dark && SupportsDarkNativeScrollBars();

            ApplyNativeScrollBarThemes(
                this,
                useDarkScrollBars
            );

            Invalidate(true);
        }

        // =========================================
        // HERO KONTROLÜ
        // =========================================

        private bool IsHeroControl(Control control)
        {
            if (control == null)
                return false;

            string name = control.Name ?? string.Empty;
            string tag = control.Tag as string;

            return
                name.IndexOf(
                    "hero",
                    StringComparison.OrdinalIgnoreCase
                ) >= 0
                ||
                string.Equals(
                    tag,
                    "hero",
                    StringComparison.OrdinalIgnoreCase
                );
        }

        // =========================================
        // KONTROL TEMASI
        // =========================================

        private void ApplyThemeToControls(
            Control parent,
            bool dark,
            bool insideHero)
        {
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

            Color heroColor = Color.FromArgb(12, 55, 112);
            Color accent = Color.FromArgb(25, 112, 220);

            foreach (Control control in parent.Controls)
            {
                if (control.IsDisposed)
                    continue;

                bool childInsideHero =
                    insideHero || IsHeroControl(control);

                string tag = control.Tag as string;

                if (control is Label)
                {
                    Label label = (Label)control;

                    if (childInsideHero || tag == "white")
                    {
                        label.ForeColor = Color.White;
                    }
                    else if (tag == "supported-status")
                    {
                        label.ForeColor =
                            Color.FromArgb(30, 180, 105);
                    }
                    else if (tag == "unsupported-status")
                    {
                        label.ForeColor =
                            Color.FromArgb(225, 95, 95);
                    }
                    else if (tag == "muted" || tag == "empty-message")
                    {
                        label.ForeColor = mutedText;
                    }
                    else
                    {
                        label.ForeColor = primaryText;
                    }
                }
                else if (control is TextBoxBase)
                {
                    control.BackColor = surfaceAlt;

                    control.ForeColor =
                        control == txtSearch && _isSearchPlaceholder
                            ? mutedText
                            : primaryText;
                }
                else if (control is ComboBox)
                {
                    control.BackColor = surfaceAlt;
                    control.ForeColor = primaryText;
                }
                else if (control is Button)
                {
                    Button button = (Button)control;

                    button.BackColor = accent;
                    button.ForeColor = Color.White;

                    button.FlatStyle = FlatStyle.Flat;

                    button.FlatAppearance.BorderSize = 0;

                    button.UseVisualStyleBackColor = false;
                }
                else if (control is FlowLayoutPanel)
                {
                    control.BackColor = surface;
                }
                else if (control is TableLayoutPanel)
                {
                    control.BackColor = background;
                }
                else if (control is Panel)
                {
                    if (childInsideHero)
                    {
                        control.BackColor = heroColor;
                    }
                    else if (
                        tag == "windows-card" ||
                        ((Panel)control).BorderStyle ==
                            BorderStyle.FixedSingle)
                    {
                        control.BackColor = surface;
                    }
                    else
                    {
                        control.BackColor = background;
                    }
                }
                else if (control is PictureBox)
                {
                    if (control.BackColor != Color.Transparent)
                    {
                        control.BackColor = surface;
                    }
                }

                ApplyThemeToControls(
                    control,
                    dark,
                    childInsideHero
                );
            }
        }

        // =========================================
        // WINDOWS İNDİRME
        // =========================================

        private void WindowsDownloadButton_Click(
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

            WindowsVersionItem item =
                button.Tag as WindowsVersionItem;

            if (item == null)
                return;

            if (string.IsNullOrWhiteSpace(item.DownloadUrl))
            {
                MessageBox.Show(
                    "Bu Windows sürümü için indirme bağlantısı bulunamadı.",
                    "Bağlantı Eksik",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            WindowsDownloadRequestedEventArgs args =
                new WindowsDownloadRequestedEventArgs(
                    item.Name,
                    item.DownloadUrl
                );

            if (DownloadRequested != null)
            {
                DownloadRequested.Invoke(this, args);
                return;
            }

            try
            {
                Uri downloadUri;

                if (!Uri.TryCreate(
                    item.DownloadUrl,
                    UriKind.Absolute,
                    out downloadUri) ||
                    (downloadUri.Scheme != Uri.UriSchemeHttp &&
                     downloadUri.Scheme != Uri.UriSchemeHttps))
                {
                    throw new InvalidOperationException(
                        "Geçerli bir HTTP veya HTTPS indirme bağlantısı bulunamadı."
                    );
                }

                Process.Start(new ProcessStartInfo
                {
                    FileName = downloadUri.AbsoluteUri,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "İndirme bağlantısı açılamadı.\n\n" + ex.Message,
                    "İndirme Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // =========================================
        // WINDOWS EKLE
        // =========================================

        public long AddWindowsVersion(WindowsVersionItem item)
        {
            long newId = _repository.Add(item);

            RefreshWindowsVersions();

            return newId;
        }

        // Eski metot imzasıyla uyumluluk.
        public void AddWindowsVersion(
            string windowsName,
            bool isSupported,
            string note,
            Image logo,
            string downloadUrl)
        {
            string logoFileName =
                "windows_" + Guid.NewGuid().ToString("N") + ".png";

            string logoPath = Path.Combine(
                DatabaseManager.WindowsImagesDirectory,
                logoFileName
            );

            bool logoSaved = false;

            try
            {
                Directory.CreateDirectory(
                    DatabaseManager.WindowsImagesDirectory
                );

                if (logo != null)
                {
                    logo.Save(logoPath, ImageFormat.Png);
                    logoSaved = true;
                }

                WindowsVersionItem item = new WindowsVersionItem
                {
                    Name = windowsName,
                    DownloadUrl = downloadUrl,
                    LogoFileName = logoFileName,
                    IsEnabled = true,
                    IsBuiltIn = false,
                    IsSupported = isSupported,
                    SupportNote = note
                };

                AddWindowsVersion(item);
            }
            catch
            {
                if (logoSaved && File.Exists(logoPath))
                {
                    File.Delete(logoPath);
                }

                throw;
            }
        }

        // =========================================
        // WINDOWS DÜZENLE
        // =========================================

        public void UpdateWindowsVersion(WindowsVersionItem item)
        {
            _repository.Update(item);

            RefreshWindowsVersions();
        }

        // =========================================
        // WINDOWS SİL
        // =========================================

        public void DeleteWindowsVersion(long windowsVersionId)
        {
            _repository.Delete(windowsVersionId);

            RefreshWindowsVersions();
        }

        // =========================================
        // ETKİNLEŞTİR / DEVRE DIŞI BIRAK
        // =========================================

        public void SetWindowsVersionEnabled(
            long windowsVersionId,
            bool isEnabled)
        {
            _repository.SetEnabled(
                windowsVersionId,
                isEnabled
            );

            RefreshWindowsVersions();
        }
    }

    // =============================================
    // WINDOWS İNDİRME EVENT BİLGİLERİ
    // =============================================

    public class WindowsDownloadRequestedEventArgs : EventArgs
    {
        public string WindowsName { get; private set; }

        public string DownloadUrl { get; private set; }

        public WindowsDownloadRequestedEventArgs(
            string windowsName,
            string downloadUrl)
        {
            WindowsName = windowsName;
            DownloadUrl = downloadUrl;
        }
    }
}
