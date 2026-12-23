
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;

using UygulamaDeposu.Data.Database;
using UygulamaDeposu.Data.Repositories;

namespace UygulamaDeposu.Pages
{
    public partial class WindowsPage : UserControl
    {
        private readonly WindowsRepository _repository;

        public event EventHandler<WindowsDownloadRequestedEventArgs>
            DownloadRequested;

        // =========================================
        // CONSTRUCTOR
        // =========================================

        public WindowsPage()
        {
            InitializeComponent();

            _repository = new WindowsRepository();

            ConfigureControls();
            ConnectEvents();

            RefreshWindowsVersions();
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

            HideDesignerEmptyLabels();
        }

        // =========================================
        // TASARIMDAKİ BOŞ LİSTE MESAJLARI
        // =========================================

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

            cmbStatus.SelectedIndexChanged -=
                cmbStatus_SelectedIndexChanged;

            cmbStatus.SelectedIndexChanged +=
                cmbStatus_SelectedIndexChanged;

            flpSupported.SizeChanged += FlowPanel_SizeChanged;
            flpUnsupported.SizeChanged += FlowPanel_SizeChanged;
        }

        private void txtSearch_TextChanged(
            object sender,
            EventArgs e)
        {
            ApplyFilters();
        }

        private void cmbStatus_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            ApplyFilters();
        }

        // =========================================
        // VERİTABANINDAN KAYITLARI YÜKLE
        // =========================================

        public void RefreshWindowsVersions()
        {
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            try
            {
                bool? supportFilter = GetSupportFilter();

                List<WindowsVersionItem> versions =
                    _repository.Search(
                        txtSearch.Text,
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
        }

        // =========================================
        // DURUM FİLTRESİ
        // =========================================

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
        // LİSTE GRUPLARINI OLUŞTUR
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
                    AutoSize = false,
                    Width = GetCardWidth(flowPanel),
                    Height = 65,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Font = new Font("Segoe UI", 10F),
                    ForeColor = Color.Gray,
                    BackColor = Color.Transparent,

                    Text = isSupportedGroup
                        ? "Henüz desteklenen Windows sürümü eklenmedi."
                        : "Henüz desteklenmeyen Windows sürümü eklenmedi."
                };

                flowPanel.Controls.Add(emptyLabel);
                return;
            }

            foreach (WindowsVersionItem item in versions)
            {
                Panel card = CreateWindowsCard(
                    item,
                    flowPanel
                );

                flowPanel.Controls.Add(card);
            }
        }

        // =========================================
        // WINDOWS KARTI OLUŞTUR
        // =========================================

        private Panel CreateWindowsCard(
            WindowsVersionItem item,
            FlowLayoutPanel flowPanel)
        {
            int cardWidth = GetCardWidth(flowPanel);

            Panel card = new Panel
            {
                Width = cardWidth,
                Height = 132,
                Margin = new Padding(5, 5, 5, 8),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Tag = item.WindowsVersionId
            };

            // Windows logosu.
            PictureBox picLogo = new PictureBox
            {
                Location = new Point(12, 18),
                Size = new Size(82, 82),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.White
            };

            Image logo = LoadWindowsLogo(item.LogoFileName);

            if (logo != null)
            {
                picLogo.Image = logo;
            }
            else
            {
                picLogo.BackColor = Color.FromArgb(240, 243, 248);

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
                    ForeColor = Color.Gray
                };

                picLogo.Controls.Add(placeholder);
            }

            card.Controls.Add(picLogo);

            int textWidth = Math.Max(150, cardWidth - 245);

            // Windows adı.
            Label lblName = new Label
            {
                Location = new Point(110, 13),
                Size = new Size(textWidth, 27),
                Text = item.Name,
                Font = new Font(
                    "Segoe UI",
                    12F,
                    FontStyle.Bold
                ),
                ForeColor = Color.FromArgb(35, 42, 55),
                AutoEllipsis = true
            };

            card.Controls.Add(lblName);

            // Destek durumu.
            Label lblStatus = new Label
            {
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
                    : Color.FromArgb(190, 65, 65)
            };

            card.Controls.Add(lblStatus);

            // Açıklama ve destek notu.
            string note = !string.IsNullOrWhiteSpace(item.SupportNote)
                ? item.SupportNote
                : item.Description;

            Label lblNote = new Label
            {
                Location = new Point(111, 70),
                Size = new Size(textWidth, 45),

                Text = string.IsNullOrWhiteSpace(note)
                    ? " "
                    : note,

                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.FromArgb(95, 102, 115),
                AutoEllipsis = true
            };

            card.Controls.Add(lblNote);

            // İndirme butonu.
            Button btnDownload = new Button
            {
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
                Tag = item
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
            {
                width = 700;
            }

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

            if (flowPanel == null)
            {
                return;
            }

            int width = GetCardWidth(flowPanel);

            foreach (Control control in flowPanel.Controls)
            {
                control.Width = width;
            }
        }

        // =========================================
        // WINDOWS LOGOSUNU YÜKLE
        // =========================================

        private Image LoadWindowsLogo(string logoFileName)
        {
            if (string.IsNullOrWhiteSpace(logoFileName))
            {
                return null;
            }

            try
            {
                string logoPath = Path.Combine(
                    DatabaseManager.WindowsImagesDirectory,
                    logoFileName
                );

                if (!File.Exists(logoPath))
                {
                    return null;
                }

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
            foreach (Control control in flowPanel.Controls)
            {
                DisposeControlImages(control);
                control.Dispose();
            }

            flowPanel.Controls.Clear();
        }

        private void DisposeControlImages(Control control)
        {
            PictureBox pictureBox = control as PictureBox;

            if (pictureBox != null && pictureBox.Image != null)
            {
                pictureBox.Image.Dispose();
                pictureBox.Image = null;
            }

            foreach (Control child in control.Controls)
            {
                DisposeControlImages(child);
            }
        }

        // =========================================
        // WINDOWS İNDİRME BUTONU
        // =========================================

        private void WindowsDownloadButton_Click(
            object sender,
            EventArgs e)
        {
            Button button = sender as Button;

            if (button == null)
            {
                return;
            }

            WindowsVersionItem item =
                button.Tag as WindowsVersionItem;

            if (item == null)
            {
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
                Process.Start(new ProcessStartInfo
                {
                    FileName = item.DownloadUrl,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "İndirme bağlantısı açılamadı.\n\n"
                    + ex.Message,
                    "İndirme Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // =========================================
        // WINDOWS SÜRÜMÜ EKLE
        // =========================================

        public long AddWindowsVersion(WindowsVersionItem item)
        {
            long newId = _repository.Add(item);

            RefreshWindowsVersions();

            return newId;
        }

        // Eski AddWindowsVersion metodu ile uyumluluk.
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
                if (logo != null)
                {
                    Directory.CreateDirectory(
                        DatabaseManager.WindowsImagesDirectory
                    );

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
        // WINDOWS SÜRÜMÜ DÜZENLE
        // =========================================

        public void UpdateWindowsVersion(WindowsVersionItem item)
        {
            _repository.Update(item);

            RefreshWindowsVersions();
        }

        // =========================================
        // WINDOWS SÜRÜMÜ SİL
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
