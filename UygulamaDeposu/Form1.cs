using System;
using System.Drawing;
using System.ComponentModel;
using System.Windows.Forms;
using Microsoft.Win32;

namespace UygulamaDeposu
{
    public partial class MainForm : Form
    {
        private bool _isApplyingTheme;
        private bool _themeEventConnected;

        private const int WM_SETTINGCHANGE = 0x001A;
        private const int WM_THEMECHANGED = 0x031A;
        private const int WM_SYSCOLORCHANGE = 0x0015;

        public MainForm()
        {
            InitializeComponent();

            // Visual Studio Form Designer açılırken sistem olaylarına
            // abone olmayız ve kontrollerin tasarım görünümünü değiştirmeyiz.
            if (IsDesignEnvironment())
                return;

            ConnectNavigationEvents();
            ConnectSearchEvents();
            ApplySystemTheme();

            SystemEvents.UserPreferenceChanged += SystemEvents_UserPreferenceChanged;
            _themeEventConnected = true;
        }

        private bool IsDesignEnvironment()
        {
            return LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode;
        }

        private void ConnectNavigationEvents()
        {
            btnHome.Click += NavigationButton_Click;
            btnWindows.Click += NavigationButton_Click;
            btnApplications.Click += NavigationButton_Click;
            btnDownloads.Click += NavigationButton_Click;
            btnHistory.Click += NavigationButton_Click;
            btnSettings.Click += NavigationButton_Click;
            btnAbout.Click += NavigationButton_Click;

            btnHeroExplore.Click += delegate { SelectNavigationButton(btnWindows); };
            btnWindowsExplore.Click += delegate { SelectNavigationButton(btnWindows); };
            btnAppsExplore.Click += delegate { SelectNavigationButton(btnApplications); };
        }

        private void NavigationButton_Click(object sender, EventArgs e)
        {
            SelectNavigationButton(sender as Button);
        }

        private void SelectNavigationButton(Button selectedButton)
        {
            if (selectedButton == null)
                return;

            foreach (Control control in flpNavigation.Controls)
            {
                Button navigationButton = control as Button;
                if (navigationButton == null)
                    continue;

                navigationButton.Tag = Object.ReferenceEquals(navigationButton, selectedButton)
                    ? "nav-selected"
                    : "nav";
            }

            ApplySystemTheme();
        }

        private void ConnectSearchEvents()
        {
            txtSearch.Enter += delegate
            {
                if (txtSearch.Text == "Ara...")
                    txtSearch.Clear();
            };

            txtSearch.Leave += delegate
            {
                if (String.IsNullOrWhiteSpace(txtSearch.Text))
                    txtSearch.Text = "Ara...";
            };
        }

        private void ApplySystemTheme()
        {
            if (_isApplyingTheme || IsDisposed)
                return;

            _isApplyingTheme = true;
            try
            {
                bool dark = IsWindowsDarkTheme();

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
                ApplyThemeToControls(this, background, surface, surfaceAlt,
                    primaryText, mutedText, accent, blueCard, purpleCard, purple);

                lblThemeIcon.Text = dark ? "☾" : "☼";
                lblThemeIcon.ForeColor = dark
                    ? Color.FromArgb(166, 195, 255)
                    : Color.FromArgb(205, 153, 40);
                lblThemeTitle.Text = dark ? "Otomatik tema · Koyu" : "Otomatik tema · Açık";
            }
            finally
            {
                _isApplyingTheme = false;
            }
        }

        private bool IsWindowsDarkTheme()
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(
                    @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize"))
                {
                    if (key == null)
                        return false;

                    // Uygulama temasını belirleyen değer AppsUseLightTheme'tir.
                    // Windows modu koyu, uygulama modu açık (Özel/Custom) ise
                    // uygulamanın açık temada kalması için yalnızca bu değer okunur.
                    int appsUseLightTheme = ReadThemeValue(key, "AppsUseLightTheme", 1);
                    return appsUseLightTheme == 0;
                }
            }
            catch
            {
                // Kayıt defteri okunamazsa güvenli varsayılan: açık tema.
                return false;
            }
        }

        private int ReadThemeValue(RegistryKey key, string valueName, int defaultValue)
        {
            object value = key.GetValue(valueName, defaultValue);
            return Convert.ToInt32(value);
        }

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
                        // Tanıtım alanı iki temada da mavi kalır.
                        control.BackColor = Color.FromArgb(12, 55, 112);
                        break;
                    case "white":
                        control.ForeColor = Color.White;
                        break;
                    case "nav":
                        StyleNavigationButton(control as Button, false, surfaceAlt, primaryText, accent);
                        break;
                    case "nav-selected":
                        StyleNavigationButton(control as Button, true, surfaceAlt, primaryText, accent);
                        break;
                    case "accentButton":
                        StyleActionButton(control as Button, accent, Color.White);
                        break;
                    case "purpleButton":
                        StyleActionButton(control as Button, purple, Color.White);
                        break;
                    case "heroButton":
                        StyleActionButton(control as Button, Color.White, Color.FromArgb(20, 85, 160));
                        break;
                    case "secondaryButton":
                        StyleActionButton(control as Button, surfaceAlt, primaryText);
                        break;
                    case "search":
                        control.BackColor = surfaceAlt;
                        control.ForeColor = mutedText;
                        break;
                }

                ApplyThemeToControls(control, background, surface, surfaceAlt,
                    primaryText, mutedText, accent, blueCard, purpleCard, purple);
            }
        }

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
            button.FlatAppearance.MouseOverBackColor = selected
                ? ControlPaint.Light(accent, 0.08f)
                : hoverColor;
            button.FlatAppearance.MouseDownBackColor = accent;
            button.BackColor = selected ? accent : Color.Transparent;
            button.ForeColor = selected ? Color.White : textColor;
            button.Font = new Font("Segoe UI", 10F,
                selected ? FontStyle.Bold : FontStyle.Regular);
            button.TextAlign = ContentAlignment.MiddleLeft;
            button.UseVisualStyleBackColor = false;
            button.Image = GetNavigationIcon(button.Name, selected);
            button.ImageAlign = ContentAlignment.MiddleLeft;
            button.TextImageRelation = TextImageRelation.ImageBeforeText;
            button.Padding = new Padding(12, 0, 4, 0);
        }

        private Image GetNavigationIcon(string buttonName, bool selected)
        {
            switch (buttonName)
            {
                case "btnHome": return selected ? Properties.Resources.NavHomeSelected : Properties.Resources.NavHome;
                case "btnWindows": return selected ? Properties.Resources.NavWindowsSelected : Properties.Resources.NavWindows;
                case "btnApplications": return selected ? Properties.Resources.NavApplicationsSelected : Properties.Resources.NavApplications;
                case "btnDownloads": return selected ? Properties.Resources.NavDownloadsSelected : Properties.Resources.NavDownloads;
                case "btnHistory": return selected ? Properties.Resources.NavHistorySelected : Properties.Resources.NavHistory;
                case "btnSettings": return selected ? Properties.Resources.NavSettingsSelected : Properties.Resources.NavSettings;
                case "btnAbout": return selected ? Properties.Resources.NavAboutSelected : Properties.Resources.NavAbout;
                default: return null;
            }
        }

        private void StyleActionButton(Button button, Color backColor, Color foreColor)
        {
            if (button == null)
                return;

            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = ControlPaint.Light(backColor, 0.10f);
            button.FlatAppearance.MouseDownBackColor = ControlPaint.Dark(backColor, 0.08f);
            button.BackColor = backColor;
            button.ForeColor = foreColor;
            button.UseVisualStyleBackColor = false;
        }

        private void SystemEvents_UserPreferenceChanged(object sender, UserPreferenceChangedEventArgs e)
        {
            if (IsDisposed || !IsHandleCreated)
                return;

            try
            {
                BeginInvoke((MethodInvoker)delegate { ApplySystemTheme(); });
            }
            catch (InvalidOperationException)
            {
                // Form kapanırken gelen tema bildirimi yok sayılır.
            }
        }

        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);

            if (_themeEventConnected &&
                (m.Msg == WM_SETTINGCHANGE || m.Msg == WM_THEMECHANGED || m.Msg == WM_SYSCOLORCHANGE))
            {
                if (!IsDisposed && IsHandleCreated)
                {
                    try
                    {
                        BeginInvoke((MethodInvoker)delegate { ApplySystemTheme(); });
                    }
                    catch (InvalidOperationException)
                    {
                        // Form kapanırken gelen Windows tema bildirimi yok sayılır.
                    }
                }
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (_themeEventConnected)
            {
                SystemEvents.UserPreferenceChanged -= SystemEvents_UserPreferenceChanged;
                _themeEventConnected = false;
            }

            base.OnFormClosed(e);
        }
    }
}
