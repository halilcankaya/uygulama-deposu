
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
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

        // Mevcut kontrollerin üst panelleri.
        private Control _searchBorderParent;
        private Control _statusBorderParent;

        // ComboBox özel ok çizimi.
        private Panel _statusArrowOverlay;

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
            EnableDoubleBuffering(tlpRoot);

            if (System.ComponentModel.LicenseManager.UsageMode ==
                System.ComponentModel.LicenseUsageMode.Designtime ||
                DesignMode)
            {
                return;
            }

            ConfigureControls();
            ConnectEvents();
            ConfigureInputDrawing();

            HandleCreated += WindowsPage_HandleCreated;
            VisibleChanged += WindowsPage_VisibleChanged;
            SizeChanged += WindowsPage_SizeChanged;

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
                    property.SetValue(control, true, null);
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
            // Arama kutusu.
            txtSearch.BorderStyle = BorderStyle.None;

            if (string.IsNullOrWhiteSpace(txtSearch.Text))
                txtSearch.Text = SearchPlaceholder;

            _isSearchPlaceholder = string.Equals(
                txtSearch.Text,
                SearchPlaceholder,
                StringComparison.OrdinalIgnoreCase
            );

            // Filtre kutusu.
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.DrawMode = DrawMode.OwnerDrawFixed;
            cmbStatus.FlatStyle = FlatStyle.Flat;
            cmbStatus.ItemHeight = 24;

            if (cmbStatus.Items.Count == 0)
            {
                cmbStatus.Items.Add("Tüm Windows");
                cmbStatus.Items.Add("Desteklenen");
                cmbStatus.Items.Add("Desteklenmeyen");
            }

            if (cmbStatus.SelectedIndex < 0)
                cmbStatus.SelectedIndex = 0;

            // Desteklenen Windows listesi.
            flpSupported.FlowDirection = FlowDirection.TopDown;
            flpSupported.WrapContents = false;
            flpSupported.AutoScroll = true;

            // Desteklenmeyen Windows listesi.
            flpUnsupported.FlowDirection = FlowDirection.TopDown;
            flpUnsupported.WrapContents = false;
            flpUnsupported.AutoScroll = true;

            // Designer boş mesajları kullanılmıyor.
            HideDesignerEmptyLabels();
        }

        // =========================================
        // DESIGNER BOŞ ETİKETLERİNİ GİZLE
        // =========================================

        private void HideDesignerEmptyLabels()
        {
            lblSupportedEmpty.Visible = false;
            lblUnsupportedEmpty.Visible = false;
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

            cmbStatus.DrawItem -= cmbStatus_DrawItem;
            cmbStatus.DrawItem += cmbStatus_DrawItem;

            txtSearch.Enter += InputControl_FocusChanged;
            txtSearch.Leave += InputControl_FocusChanged;

            cmbStatus.Enter += InputControl_FocusChanged;
            cmbStatus.Leave += InputControl_FocusChanged;

            txtSearch.HandleCreated += InputControl_HandleCreated;
            cmbStatus.HandleCreated += InputControl_HandleCreated;

            flpSupported.SizeChanged += FlowPanel_SizeChanged;
            flpUnsupported.SizeChanged += FlowPanel_SizeChanged;
        }

        // =========================================
        // ÖZEL ARAMA VE FİLTRE ÇİZİMİ
        // =========================================

        private void ConfigureInputDrawing()
        {
            // Kontrollerin yerleri değiştirilmez.
            _searchBorderParent = txtSearch.Parent;
            _statusBorderParent = cmbStatus.Parent;

            AttachBorderPaint(_searchBorderParent);

            if (_statusBorderParent != _searchBorderParent)
                AttachBorderPaint(_statusBorderParent);

            // Özel ComboBox ok paneli.
            _statusArrowOverlay = new Panel
            {
                Name = "pnlWindowsStatusArrowOverlay",
                Visible = false,
                Cursor = Cursors.Hand,
                Margin = Padding.Empty,
                Padding = Padding.Empty,
                TabStop = false,
                Tag = "status-arrow-overlay"
            };

            EnableDoubleBuffering(_statusArrowOverlay);

            _statusArrowOverlay.Paint +=
                StatusArrowOverlay_Paint;

            _statusArrowOverlay.MouseDown +=
                StatusArrowOverlay_MouseDown;

            Controls.Add(_statusArrowOverlay);

            SubscribePositionEvents(cmbStatus);

            UpdateStatusArrowOverlay();
        }

        private void AttachBorderPaint(Control parent)
        {
            if (parent == null || parent.IsDisposed)
                return;

            parent.Paint -= InputParent_Paint;
            parent.Paint += InputParent_Paint;

            EnableDoubleBuffering(parent);
        }

        // =========================================
        // ARAMA VE FİLTRE KENARLIKLARI
        // =========================================

        private void InputParent_Paint(
            object sender,
            PaintEventArgs e)
        {
            Control parent = sender as Control;

            if (parent == null)
                return;

            if (_searchBorderParent == parent)
                DrawInputBorder(e.Graphics, txtSearch);

            if (_statusBorderParent == parent)
                DrawInputBorder(e.Graphics, cmbStatus);
        }

        private void DrawInputBorder(
            Graphics graphics,
            Control input)
        {
            if (input == null ||
                input.IsDisposed ||
                !input.Visible)
            {
                return;
            }

            Rectangle bounds = input.Bounds;
            bounds.Inflate(1, 1);

            Color borderColor;

            if (_isDarkTheme)
            {
                borderColor = input.Focused
                    ? Color.FromArgb(65, 137, 220)
                    : Color.FromArgb(65, 82, 105);
            }
            else
            {
                borderColor = input.Focused
                    ? Color.FromArgb(25, 112, 220)
                    : Color.FromArgb(195, 205, 218);
            }

            using (Pen pen = new Pen(borderColor, 1F))
            {
                graphics.DrawRectangle(
                    pen,
                    bounds.X,
                    bounds.Y,
                    Math.Max(0, bounds.Width - 1),
                    Math.Max(0, bounds.Height - 1)
                );
            }
        }

        private void InvalidateInputParents()
        {
            if (_searchBorderParent != null &&
                !_searchBorderParent.IsDisposed)
            {
                _searchBorderParent.Invalidate();
            }

            if (_statusBorderParent != null &&
                !_statusBorderParent.IsDisposed &&
                _statusBorderParent != _searchBorderParent)
            {
                _statusBorderParent.Invalidate();
            }
        }

        private void InputControl_FocusChanged(
            object sender,
            EventArgs e)
        {
            InvalidateInputParents();
        }

        private void InputControl_HandleCreated(
            object sender,
            EventArgs e)
        {
            ApplyNativeInputTheme(sender as Control);
        }

        private void ApplyNativeInputTheme(Control control)
        {
            if (control == null ||
                control.IsDisposed ||
                !control.IsHandleCreated)
            {
                return;
            }

            try
            {
                SetWindowTheme(
                    control.Handle,
                    _isDarkTheme ? "DarkMode_Explorer" : null,
                    null
                );

                control.Invalidate();
            }
            catch
            {
                // Kontrolün normal çizimi korunur.
            }
        }

        private void ApplyNativeInputThemes()
        {
            ApplyNativeInputTheme(txtSearch);
            ApplyNativeInputTheme(cmbStatus);
        }

        // =========================================
        // COMBOBOX OKUNUN KONUMUNU İZLE
        // =========================================

        private void SubscribePositionEvents(Control control)
        {
            Control current = control;

            while (current != null)
            {
                current.LocationChanged += InputLayoutChanged;
                current.SizeChanged += InputLayoutChanged;
                current.VisibleChanged += InputLayoutChanged;
                current.Layout += InputLayoutChanged;

                ScrollableControl scrollable =
                    current as ScrollableControl;

                if (scrollable != null)
                    scrollable.Scroll += InputScrollChanged;

                current = current.Parent;
            }

            SizeChanged += InputLayoutChanged;
            Layout += InputLayoutChanged;
        }

        private void InputLayoutChanged(
            object sender,
            EventArgs e)
        {
            UpdateStatusArrowOverlay();
            InvalidateInputParents();
        }

        private void InputScrollChanged(
            object sender,
            ScrollEventArgs e)
        {
            UpdateStatusArrowOverlay();
            InvalidateInputParents();
        }

        private void WindowsPage_HandleCreated(
            object sender,
            EventArgs e)
        {
            UpdateStatusArrowOverlay();
        }

        private void WindowsPage_VisibleChanged(
            object sender,
            EventArgs e)
        {
            UpdateStatusArrowOverlay();
        }

        private void WindowsPage_SizeChanged(
            object sender,
            EventArgs e)
        {
            UpdateStatusArrowOverlay();
        }

        private void UpdateStatusArrowOverlay()
        {
            if (_statusArrowOverlay == null ||
                _statusArrowOverlay.IsDisposed ||
                cmbStatus == null ||
                cmbStatus.IsDisposed)
            {
                return;
            }

            if (!cmbStatus.Visible ||
                cmbStatus.Parent == null ||
                !IsHandleCreated ||
                !cmbStatus.IsHandleCreated)
            {
                _statusArrowOverlay.Visible = false;
                return;
            }

            try
            {
                Rectangle screenBounds =
                    cmbStatus.RectangleToScreen(
                        cmbStatus.ClientRectangle
                    );

                Rectangle pageBounds =
                    RectangleToClient(screenBounds);

                int arrowWidth = Math.Min(
                    25,
                    Math.Max(18, cmbStatus.Width / 4)
                );

                _statusArrowOverlay.Bounds = new Rectangle(
                    pageBounds.Right - arrowWidth - 1,
                    pageBounds.Top + 1,
                    arrowWidth,
                    Math.Max(1, pageBounds.Height - 2)
                );

                _statusArrowOverlay.Visible = true;
                _statusArrowOverlay.BringToFront();
                _statusArrowOverlay.Invalidate();
            }
            catch
            {
                _statusArrowOverlay.Visible = false;
            }
        }

        // =========================================
        // COMBOBOX OKUNU ÇİZ
        // =========================================

        private void StatusArrowOverlay_Paint(
            object sender,
            PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;

            graphics.SmoothingMode =
                SmoothingMode.AntiAlias;

            Rectangle bounds =
                _statusArrowOverlay.ClientRectangle;

            Color background = _isDarkTheme
                ? Color.FromArgb(34, 47, 68)
                : Color.FromArgb(245, 247, 250);

            Color arrowColor = _isDarkTheme
                ? Color.FromArgb(235, 241, 249)
                : Color.FromArgb(55, 65, 80);

            Color separatorColor = _isDarkTheme
                ? Color.FromArgb(65, 82, 105)
                : Color.FromArgb(195, 205, 218);

            using (SolidBrush brush = new SolidBrush(background))
            {
                graphics.FillRectangle(brush, bounds);
            }

            using (Pen separator = new Pen(separatorColor, 1F))
            {
                graphics.DrawLine(
                    separator,
                    0,
                    3,
                    0,
                    Math.Max(3, bounds.Height - 4)
                );
            }

            float centerX = bounds.Width / 2F;
            float centerY = bounds.Height / 2F;

            PointF[] arrow =
            {
                new PointF(centerX - 4.5F, centerY - 2F),
                new PointF(centerX, centerY + 2.5F),
                new PointF(centerX + 4.5F, centerY - 2F)
            };

            using (Pen pen = new Pen(arrowColor, 1.8F))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                pen.LineJoin = LineJoin.Round;

                graphics.DrawLines(pen, arrow);
            }
        }

        private void StatusArrowOverlay_MouseDown(
            object sender,
            MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
                return;

            if (cmbStatus == null ||
                cmbStatus.IsDisposed ||
                !cmbStatus.Enabled)
            {
                return;
            }

            try
            {
                cmbStatus.Focus();
                cmbStatus.DroppedDown = true;
            }
            catch
            {
                // Varsayılan davranış korunur.
            }
        }

        // =========================================
        // COMBOBOX AÇILIR LİSTE ÇİZİMİ
        // =========================================

        private void cmbStatus_DrawItem(
            object sender,
            DrawItemEventArgs e)
        {
            if (cmbStatus == null ||
                cmbStatus.Items.Count == 0)
            {
                return;
            }

            int index = e.Index;

            // Kapalı kutunun seçili metni de çizilir.
            if (index < 0)
                index = cmbStatus.SelectedIndex;

            if (index < 0 ||
                index >= cmbStatus.Items.Count)
            {
                return;
            }

            bool selected =
                (e.State & DrawItemState.Selected) ==
                DrawItemState.Selected;

            Color background;
            Color foreground;

            if (_isDarkTheme)
            {
                background = selected
                    ? Color.FromArgb(45, 76, 115)
                    : Color.FromArgb(34, 47, 68);

                foreground = Color.FromArgb(235, 241, 249);
            }
            else
            {
                background = selected
                    ? Color.FromArgb(220, 234, 250)
                    : Color.White;

                foreground = Color.FromArgb(31, 48, 72);
            }

            using (SolidBrush brush = new SolidBrush(background))
            {
                e.Graphics.FillRectangle(brush, e.Bounds);
            }

            string itemText =
                cmbStatus.Items[index].ToString();

            Rectangle textBounds = e.Bounds;
            textBounds.X += 7;
            textBounds.Width -= 9;

            TextRenderer.DrawText(
                e.Graphics,
                itemText,
                e.Font ?? cmbStatus.Font,
                textBounds,
                foreground,
                TextFormatFlags.Left |
                TextFormatFlags.VerticalCenter |
                TextFormatFlags.EndEllipsis |
                TextFormatFlags.NoPrefix
            );

            if ((e.State & DrawItemState.Focus) ==
                DrawItemState.Focus)
            {
                e.DrawFocusRectangle();
            }
        }

        // =========================================
        // WINDOWS ARAMA
        // =========================================

        private void txtSearch_Enter(
            object sender,
            EventArgs e)
        {
            if (!_isSearchPlaceholder)
                return;

            _isUpdatingSearchText = true;
            _isSearchPlaceholder = false;

            txtSearch.Clear();

            _isUpdatingSearchText = false;

            ApplySearchTheme();
        }

        private void txtSearch_Leave(
            object sender,
            EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                _isUpdatingSearchText = true;
                _isSearchPlaceholder = true;

                txtSearch.Text = SearchPlaceholder;

                _isUpdatingSearchText = false;
            }

            ApplySearchTheme();
        }

        private void txtSearch_TextChanged(
            object sender,
            EventArgs e)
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
                    txtSearch.SelectionStart = txtSearch.TextLength;
            }
        }

        // =========================================
        // ARAMA KUTUSU TEMASI
        // =========================================

        private void ApplySearchTheme()
        {
            if (txtSearch == null || txtSearch.IsDisposed)
                return;

            txtSearch.BorderStyle = BorderStyle.None;

            txtSearch.BackColor = _isDarkTheme
                ? Color.FromArgb(34, 47, 68)
                : Color.White;

            txtSearch.ForeColor = _isSearchPlaceholder
                ? (_isDarkTheme
                    ? Color.FromArgb(164, 178, 199)
                    : Color.FromArgb(105, 122, 145))
                : (_isDarkTheme
                    ? Color.FromArgb(235, 241, 249)
                    : Color.FromArgb(31, 48, 72));

            InvalidateInputParents();
        }

        // =========================================
        // FİLTRE KUTUSU TEMASI
        // =========================================

        private void ApplyStatusComboTheme()
        {
            if (cmbStatus == null || cmbStatus.IsDisposed)
                return;

            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.DrawMode = DrawMode.OwnerDrawFixed;
            cmbStatus.FlatStyle = FlatStyle.Flat;
            cmbStatus.ItemHeight = 24;

            cmbStatus.BackColor = _isDarkTheme
                ? Color.FromArgb(34, 47, 68)
                : Color.White;

            cmbStatus.ForeColor = _isDarkTheme
                ? Color.FromArgb(235, 241, 249)
                : Color.FromArgb(31, 48, 72);

            cmbStatus.Invalidate();

            ApplyNativeInputTheme(cmbStatus);

            if (_statusArrowOverlay != null &&
                !_statusArrowOverlay.IsDisposed)
            {
                _statusArrowOverlay.Invalidate();
            }

            InvalidateInputParents();
        }

        private void ApplyInputControlThemes()
        {
            ApplySearchTheme();
            ApplyStatusComboTheme();
            ApplyNativeInputThemes();
            UpdateStatusArrowOverlay();
        }

        // =========================================
        // WINDOWS VERİTABANI KAYITLARI
        // =========================================

        public void RefreshWindowsVersions()
        {
            ApplyFilters();
        }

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

                // Filtreyi ComboBox üzerinden belirle.
                bool? supportFilter = GetSupportFilter();

                // Önce bütün eşleşen kayıtları getir.
                // Destek filtresini burada uygulamıyoruz.
                List<WindowsVersionItem> versions =
                    _repository.Search(
                        searchText,
                        null
                    );

                List<WindowsVersionItem> supported =
                    new List<WindowsVersionItem>();

                List<WindowsVersionItem> unsupported =
                    new List<WindowsVersionItem>();

                foreach (WindowsVersionItem item in versions)
                {
                    if (item.IsSupported)
                        supported.Add(item);
                    else
                        unsupported.Add(item);
                }

                bool showSupported =
                    !supportFilter.HasValue ||
                    supportFilter.Value;

                bool showUnsupported =
                    !supportFilter.HasValue ||
                    !supportFilter.Value;

                SuspendLayout();
                tlpRoot.SuspendLayout();

                flpSupported.SuspendLayout();
                flpUnsupported.SuspendLayout();

                try
                {
                    // Grup görünürlüğü ve satır yükseklikleri.
                    UpdateWindowsGroupVisibility(
                        showSupported,
                        showUnsupported
                    );

                    // Yalnızca seçilmiş grupların kartlarını oluştur.
                    if (showSupported)
                    {
                        RenderGroup(
                            flpSupported,
                            supported,
                            true
                        );
                    }
                    else
                    {
                        ClearFlowPanel(flpSupported);
                    }

                    if (showUnsupported)
                    {
                        RenderGroup(
                            flpUnsupported,
                            unsupported,
                            false
                        );
                    }
                    else
                    {
                        ClearFlowPanel(flpUnsupported);
                    }

                    ApplyTheme(_isDarkTheme);
                }
                finally
                {
                    flpSupported.ResumeLayout(true);
                    flpUnsupported.ResumeLayout(true);

                    tlpRoot.ResumeLayout(true);
                    ResumeLayout(true);

                    // Kaydırma alanını yeniden hesapla.
                    pnlScroll.PerformLayout();
                    tlpRoot.PerformLayout();

                    UpdateStatusArrowOverlay();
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

        // =========================================
        // SEÇİLEN FİLTREYİ BELİRLE
        // =========================================

        private bool? GetSupportFilter()
        {
            // Designer sırası:
            // 0 = Tüm Windows
            // 1 = Desteklenen
            // 2 = Desteklenmeyen

            switch (cmbStatus.SelectedIndex)
            {
                case 1:
                    return true;

                case 2:
                    return false;

                default:
                    return null;
            }
        }

        // =========================================
        // WINDOWS GRUPLARINI GÖSTER / GİZLE
        // BOŞ ALANI KALDIR VE KALAN GRUBU GENİŞLET
        // =========================================

        private void UpdateWindowsGroupVisibility(
            bool showSupported,
            bool showUnsupported)
        {
            if (tlpRoot == null ||
                tlpRoot.IsDisposed ||
                tlpRoot.RowStyles.Count < 7)
            {
                return;
            }

            tlpRoot.SuspendLayout();

            try
            {
                // Desteklenen grup.
                lblSupportedTitle.Visible = showSupported;
                pnlSupportedList.Visible = showSupported;
                flpSupported.Visible = showSupported;

                // Desteklenmeyen grup.
                lblUnsupportedTitle.Visible = showUnsupported;
                pnlUnsupportedList.Visible = showUnsupported;
                flpUnsupported.Visible = showUnsupported;

                if (showSupported && showUnsupported)
                {
                    // TÜM WINDOWS
                    SetWindowsRowHeight(3, 36);
                    SetWindowsRowHeight(4, 220);
                    SetWindowsRowHeight(5, 36);
                    SetWindowsRowHeight(6, 300);
                }
                else if (showSupported)
                {
                    // YALNIZCA DESTEKLENEN
                    // Diğer grubun alanı desteklenene aktarılır.
                    SetWindowsRowHeight(3, 36);
                    SetWindowsRowHeight(4, 556);
                    SetWindowsRowHeight(5, 0);
                    SetWindowsRowHeight(6, 0);
                }
                else if (showUnsupported)
                {
                    // YALNIZCA DESTEKLENMEYEN
                    // Desteklenen grubun alanı diğerine aktarılır.
                    SetWindowsRowHeight(3, 0);
                    SetWindowsRowHeight(4, 0);
                    SetWindowsRowHeight(5, 36);
                    SetWindowsRowHeight(6, 556);
                }
                else
                {
                    // Hiçbir grup seçilmemişse alanları daralt.
                    SetWindowsRowHeight(3, 0);
                    SetWindowsRowHeight(4, 0);
                    SetWindowsRowHeight(5, 0);
                    SetWindowsRowHeight(6, 0);
                }
            }
            finally
            {
                tlpRoot.ResumeLayout(true);
            }

            tlpRoot.PerformLayout();
            pnlScroll.PerformLayout();

            tlpRoot.Invalidate(true);
            pnlScroll.Invalidate(true);
        }

        // =========================================
        // TABLO SATIR YÜKSEKLİĞİ
        // =========================================

        private void SetWindowsRowHeight(
            int rowIndex,
            float height)
        {
            if (tlpRoot == null ||
                rowIndex < 0 ||
                rowIndex >= tlpRoot.RowStyles.Count)
            {
                return;
            }

            RowStyle row = tlpRoot.RowStyles[rowIndex];

            row.SizeType = SizeType.Absolute;
            row.Height = height;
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

            if (versions == null || versions.Count == 0)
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
                    control.Width = width;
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
                DisposeControlImages(child);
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

                return version.dwMajorVersion == 10 &&
                       version.dwBuildNumber >= MinimumDarkScrollbarBuild;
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
                ApplyNativeScrollBarTheme(parent, dark);

            foreach (Control child in parent.Controls)
                ApplyNativeScrollBarThemes(child, dark);
        }

        private void ApplyNativeScrollBarTheme(
            Control control,
            bool dark)
        {
            if (control == null || control.IsDisposed)
                return;

            try
            {
                SetWindowTheme(
                    control.Handle,
                    dark ? "DarkMode_Explorer" : null,
                    dark ? "ScrollBar" : null
                );

                control.Invalidate(true);
            }
            catch
            {
                // Varsayılan kaydırma çubuğu korunur.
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

            BackColor = dark
                ? Color.FromArgb(20, 28, 42)
                : Color.FromArgb(242, 245, 250);

            ApplyThemeToControls(this, dark, false);

            ApplyInputControlThemes();

            bool useDarkScrollBars =
                dark && SupportsDarkNativeScrollBars();

            ApplyNativeScrollBarThemes(
                this,
                useDarkScrollBars
            );

            UpdateStatusArrowOverlay();
            InvalidateInputParents();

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
                    else if (
                        tag == "muted" ||
                        tag == "empty-message")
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
                    control.ForeColor = primaryText;

                    TextBox textBox = control as TextBox;

                    if (textBox != null && textBox == txtSearch)
                        textBox.BorderStyle = BorderStyle.None;
                }
                else if (control is ComboBox)
                {
                    control.BackColor = surfaceAlt;
                    control.ForeColor = primaryText;

                    ComboBox comboBox = (ComboBox)control;

                    comboBox.DrawMode = DrawMode.OwnerDrawFixed;
                    comboBox.FlatStyle = FlatStyle.Flat;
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
                    if (tag == "status-arrow-overlay")
                    {
                        control.BackColor = dark
                            ? Color.FromArgb(34, 47, 68)
                            : Color.FromArgb(245, 247, 250);
                    }
                    else if (childInsideHero)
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
                        control.BackColor = surface;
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
                    File.Delete(logoPath);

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
