
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.Win32;

using UygulamaDeposu.Data.Repositories;

namespace UygulamaDeposu.Pages
{
    public class WindowsManagementForm : Form
    {
        private readonly WindowsRepository _repository;

        private readonly List<WindowsVersionItem> _allItems =
            new List<WindowsVersionItem>();

        private readonly string _imagesFolder;

        private bool _darkTheme;
        private bool _loadingList;
        private bool _themeEventConnected;

        // YENİ KAYIT / DÜZENLEME KONTROLÜ
        private bool _isNewRecord = true;
        private long? _editingWindowsVersionId;

        private bool? _lastTitleBarTheme;

        private string _selectedLogoSourcePath;

        private SplitContainer _mainSplit;

        private TextBox txtSearch;
        private ListBox lstWindows;

        private TextBox txtName;
        private TextBox txtDownloadUrl;
        private TextBox txtLogoFileName;
        private TextBox txtDescription;
        private TextBox txtSupportNote;

        private CheckBox chkSupported;
        private CheckBox chkEnabled;

        private PictureBox picLogo;

        private Button btnNew;
        private Button btnSave;
        private Button btnDelete;
        private Button btnRefresh;
        private Button btnChooseLogo;
        private Button btnClose;

        private Label lblListInfo;

        // =========================================
        // WINDOWS BAŞLIK ÇUBUĞU API
        // =========================================

        private const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;
        private const int DWMWA_USE_IMMERSIVE_DARK_MODE_LEGACY = 19;

        private const int WM_SETTINGCHANGE = 0x001A;
        private const int WM_THEMECHANGED = 0x031A;
        private const int WM_SYSCOLORCHANGE = 0x0015;

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(
            IntPtr hwnd,
            int dwAttribute,
            ref int pvAttribute,
            int cbAttribute
        );

        // =========================================
        // RENKLER
        // =========================================

        private readonly Color LightBack =
            Color.FromArgb(245, 247, 251);

        private readonly Color LightPanel =
            Color.White;

        private readonly Color LightText =
            Color.FromArgb(35, 42, 55);

        private readonly Color LightMuted =
            Color.FromArgb(105, 115, 130);

        private readonly Color DarkBack =
            Color.FromArgb(27, 30, 38);

        private readonly Color DarkPanel =
            Color.FromArgb(36, 40, 50);

        private readonly Color DarkText =
            Color.FromArgb(235, 238, 245);

        private readonly Color DarkMuted =
            Color.FromArgb(165, 173, 188);

        private readonly Color Accent =
            Color.FromArgb(0, 120, 215);

        // =========================================
        // CONSTRUCTOR
        // =========================================

        public WindowsManagementForm(bool darkTheme = false)
        {
            _repository = new WindowsRepository();

            _darkTheme = darkTheme;

            _imagesFolder = Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData),
                "UygulamaDeposu",
                "Images",
                "Windows"
            );

            Directory.CreateDirectory(_imagesFolder);

            InitializeInterface();

            ApplyTheme(IsWindowsDarkTheme());

            Load += WindowsManagementForm_Load;
            Shown += WindowsManagementForm_Shown;

            FormClosed += WindowsManagementForm_FormClosed;

            SystemEvents.UserPreferenceChanged +=
                SystemEvents_UserPreferenceChanged;

            _themeEventConnected = true;
        }

        // =========================================
        // ARAYÜZÜ OLUŞTUR
        // =========================================

        private void InitializeInterface()
        {
            Text = "Windows Sürümlerini Yönet";

            StartPosition = FormStartPosition.CenterParent;

            Size = new Size(1100, 740);

            MinimumSize = new Size(900, 620);

            Font = new Font("Segoe UI", 9F);

            ShowIcon = true;

            Icon = SystemIcons.Application;

            Panel root = new Panel();

            root.Dock = DockStyle.Fill;
            root.Padding = new Padding(18);

            Controls.Add(root);

            TableLayoutPanel mainLayout =
                new TableLayoutPanel();

            mainLayout.Dock = DockStyle.Fill;

            mainLayout.ColumnCount = 1;
            mainLayout.RowCount = 2;

            mainLayout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 76));

            mainLayout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            root.Controls.Add(mainLayout);

            // Üst başlık
            Panel header = new Panel();

            header.Dock = DockStyle.Fill;

            mainLayout.Controls.Add(header, 0, 0);

            Label lblTitle = new Label();

            lblTitle.Text = "Windows Sürümlerini Yönet";

            lblTitle.Font = new Font(
                "Segoe UI",
                17F,
                FontStyle.Bold
            );

            lblTitle.AutoSize = true;

            lblTitle.Location = new Point(0, 1);

            header.Controls.Add(lblTitle);

            Label lblSubtitle = new Label();

            lblSubtitle.Text =
                "Windows kataloğuna sürüm ekleyebilir, düzenleyebilir veya silebilirsiniz.";

            lblSubtitle.AutoSize = true;

            lblSubtitle.Location = new Point(2, 39);

            header.Controls.Add(lblSubtitle);

            // Ana paneller
            _mainSplit = new SplitContainer();

            _mainSplit.Dock = DockStyle.Fill;

            _mainSplit.Orientation =
                Orientation.Vertical;

            _mainSplit.Panel1MinSize = 0;
            _mainSplit.Panel2MinSize = 0;

            mainLayout.Controls.Add(_mainSplit, 0, 1);

            BuildListPanel(_mainSplit.Panel1);

            BuildEditorPanel(_mainSplit.Panel2);

            AcceptButton = btnSave;

            CancelButton = btnClose;

            // İlk açılışta yeni kayıt modu.
            _isNewRecord = true;
            _editingWindowsVersionId = null;
        }

        // =========================================
        // PENCERE GÖSTERİLDİĞİNDE
        // =========================================

        private void WindowsManagementForm_Shown(
            object sender,
            EventArgs e)
        {
            CopyOwnerIcon();

            ApplyTheme(IsWindowsDarkTheme());

            ConfigureSplitter();
        }

        // =========================================
        // ANA PENCERE SİMGESİ
        // =========================================

        private void CopyOwnerIcon()
        {
            try
            {
                if (Owner != null && Owner.Icon != null)
                {
                    Icon = Owner.Icon;
                    ShowIcon = true;
                }
            }
            catch
            {
                // Varsayılan simge korunur.
            }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);

            CopyOwnerIcon();

            ApplyTitleBarTheme(IsWindowsDarkTheme());
        }

        // =========================================
        // SPLITTER BOYUTLANDIRMA
        // =========================================

        private void ConfigureSplitter()
        {
            if (_mainSplit == null ||
                _mainSplit.IsDisposed)
            {
                return;
            }

            int availableWidth =
                _mainSplit.ClientSize.Width -
                _mainSplit.SplitterWidth;

            if (availableWidth <= 0)
                return;

            int leftMinimum = 260;
            int rightMinimum = 450;

            int preferredDistance = 345;

            if (availableWidth >=
                leftMinimum + rightMinimum)
            {
                int distance = Math.Max(
                    leftMinimum,
                    Math.Min(
                        preferredDistance,
                        availableWidth - rightMinimum
                    )
                );

                _mainSplit.SplitterDistance = distance;

                _mainSplit.Panel1MinSize = leftMinimum;
                _mainSplit.Panel2MinSize = rightMinimum;
            }
            else
            {
                _mainSplit.Panel1MinSize = 0;
                _mainSplit.Panel2MinSize = 0;

                _mainSplit.SplitterDistance =
                    Math.Min(
                        preferredDistance,
                        availableWidth
                    );
            }
        }

        // =========================================
        // SOL PANEL: WINDOWS LİSTESİ
        // =========================================

        private void BuildListPanel(Control parent)
        {
            Panel panel = new Panel();

            panel.Dock = DockStyle.Fill;
            panel.Padding = new Padding(10);

            parent.Controls.Add(panel);

            TableLayoutPanel layout =
                new TableLayoutPanel();

            layout.Dock = DockStyle.Fill;

            layout.ColumnCount = 1;
            layout.RowCount = 4;

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 35));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 39));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            layout.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 75));

            panel.Controls.Add(layout);

            Label lblTitle = new Label();

            lblTitle.Text = "Windows Listesi";

            lblTitle.Font = new Font(
                "Segoe UI",
                11F,
                FontStyle.Bold
            );

            lblTitle.Dock = DockStyle.Fill;

            lblTitle.TextAlign =
                ContentAlignment.MiddleLeft;

            layout.Controls.Add(lblTitle, 0, 0);

            txtSearch = new TextBox();

            txtSearch.Dock = DockStyle.Fill;

            txtSearch.Margin =
                new Padding(0, 3, 0, 5);

            txtSearch.TextChanged +=
                (s, e) => ApplySearch();

            layout.Controls.Add(txtSearch, 0, 1);

            lstWindows = new ListBox();

            lstWindows.Dock = DockStyle.Fill;

            lstWindows.BorderStyle =
                BorderStyle.FixedSingle;

            lstWindows.IntegralHeight = false;

            lstWindows.SelectedIndexChanged +=
                LstWindows_SelectedIndexChanged;

            layout.Controls.Add(lstWindows, 0, 2);

            lblListInfo = new Label();

            lblListInfo.Text =
                "Kayıtlı Windows sürümü bulunmuyor.";

            lblListInfo.Dock = DockStyle.Top;

            lblListInfo.Height = 24;

            lblListInfo.TextAlign =
                ContentAlignment.MiddleLeft;

            FlowLayoutPanel listButtons =
                new FlowLayoutPanel();

            listButtons.Dock = DockStyle.Fill;

            listButtons.FlowDirection =
                FlowDirection.LeftToRight;

            listButtons.WrapContents = true;

            listButtons.Padding =
                new Padding(0, 7, 0, 0);

            btnNew = CreateButton(
                "Yeni Ekle",
                Accent,
                Color.White
            );

            btnRefresh = CreateButton(
                "Yenile",
                Color.FromArgb(105, 115, 130),
                Color.White
            );

            btnNew.Width = 130;
            btnRefresh.Width = 130;

            btnNew.Click +=
                (s, e) => BeginNewRecord();

            btnRefresh.Click +=
                (s, e) => RefreshList();

            listButtons.Controls.Add(btnNew);
            listButtons.Controls.Add(btnRefresh);

            Panel bottom = new Panel();

            bottom.Dock = DockStyle.Fill;

            bottom.Controls.Add(listButtons);
            bottom.Controls.Add(lblListInfo);

            layout.Controls.Add(bottom, 0, 3);
        }

        // =========================================
        // SAĞ PANEL: KAYIT FORMU
        // =========================================

        private void BuildEditorPanel(Control parent)
        {
            Panel panel = new Panel();

            panel.Dock = DockStyle.Fill;
            panel.Padding = new Padding(15);

            parent.Controls.Add(panel);

            TableLayoutPanel main =
                new TableLayoutPanel();

            main.Dock = DockStyle.Fill;

            main.ColumnCount = 1;
            main.RowCount = 2;

            main.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            main.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 55));

            panel.Controls.Add(main);

            Panel scrollPanel = new Panel();

            scrollPanel.Dock = DockStyle.Fill;
            scrollPanel.AutoScroll = true;

            main.Controls.Add(scrollPanel, 0, 0);

            TableLayoutPanel fields =
                new TableLayoutPanel();

            fields.Dock = DockStyle.Top;

            fields.AutoSize = true;

            fields.AutoSizeMode =
                AutoSizeMode.GrowAndShrink;

            fields.ColumnCount = 2;

            fields.Padding =
                new Padding(0, 0, 10, 0);

            fields.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 135));

            fields.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100));

            scrollPanel.Controls.Add(fields);

            AddFieldRow(
                fields,
                "Windows Sürümü",
                CreateTextBox(),
                42,
                out txtName
            );

            AddFieldRow(
                fields,
                "İndirme Bağlantısı",
                CreateTextBox(),
                42,
                out txtDownloadUrl
            );

            // Logo alanı
            Panel logoPanel = new Panel();

            logoPanel.Dock = DockStyle.Fill;

            txtLogoFileName = CreateTextBox();

            txtLogoFileName.ReadOnly = true;

            txtLogoFileName.Dock = DockStyle.Fill;

            btnChooseLogo = CreateButton(
                "Logo Seç",
                Accent,
                Color.White
            );

            btnChooseLogo.Dock = DockStyle.Right;

            btnChooseLogo.Width = 100;

            btnChooseLogo.Click +=
                BtnChooseLogo_Click;

            logoPanel.Controls.Add(txtLogoFileName);
            logoPanel.Controls.Add(btnChooseLogo);

            AddFieldRow(
                fields,
                "Logo Dosyası",
                logoPanel,
                45
            );

            // Logo önizleme
            picLogo = new PictureBox();

            picLogo.SizeMode =
                PictureBoxSizeMode.Zoom;

            picLogo.BorderStyle =
                BorderStyle.FixedSingle;

            AddFieldRow(
                fields,
                "Logo Önizleme",
                picLogo,
                110
            );

            // Açıklama
            AddFieldRow(
                fields,
                "Açıklama",
                CreateMultilineTextBox(),
                85,
                out txtDescription
            );

            // Destek notu
            AddFieldRow(
                fields,
                "Destek Notu",
                CreateMultilineTextBox(),
                85,
                out txtSupportNote
            );

            // Durum seçenekleri
            FlowLayoutPanel statusPanel =
                new FlowLayoutPanel();

            statusPanel.Dock = DockStyle.Fill;

            statusPanel.FlowDirection =
                FlowDirection.LeftToRight;

            statusPanel.WrapContents = false;

            chkSupported = new CheckBox();

            chkSupported.Text =
                "Desteklenen Windows";

            chkSupported.AutoSize = true;

            chkSupported.Checked = true;

            chkSupported.Margin =
                new Padding(0, 8, 22, 0);

            chkEnabled = new CheckBox();

            chkEnabled.Text =
                "Listede Aktif";

            chkEnabled.AutoSize = true;

            chkEnabled.Checked = true;

            chkEnabled.Margin =
                new Padding(0, 8, 0, 0);

            statusPanel.Controls.Add(chkSupported);
            statusPanel.Controls.Add(chkEnabled);

            AddFieldRow(
                fields,
                "Durum",
                statusPanel,
                42
            );

            // Alt işlem butonları
            FlowLayoutPanel commands =
                new FlowLayoutPanel();

            commands.Dock = DockStyle.Fill;

            commands.FlowDirection =
                FlowDirection.RightToLeft;

            commands.WrapContents = false;

            commands.Padding =
                new Padding(0, 8, 0, 0);

            btnClose = CreateButton(
                "Kapat",
                Color.FromArgb(105, 115, 130),
                Color.White
            );

            btnDelete = CreateButton(
                "Sil",
                Color.FromArgb(190, 55, 55),
                Color.White
            );

            btnSave = CreateButton(
                "Kaydet",
                Accent,
                Color.White
            );

            btnClose.Width = 105;
            btnDelete.Width = 105;
            btnSave.Width = 125;

            btnClose.Click +=
                (s, e) => Close();

            btnDelete.Click +=
                BtnDelete_Click;

            btnSave.Click +=
                BtnSave_Click;

            commands.Controls.Add(btnClose);
            commands.Controls.Add(btnDelete);
            commands.Controls.Add(btnSave);

            main.Controls.Add(commands, 0, 1);

            // Yeni kayıt modunda silme kapalı.
            btnDelete.Enabled = false;
        }

        // =========================================
        // YARDIMCI KONTROLLER
        // =========================================

        private TextBox CreateTextBox()
        {
            TextBox box = new TextBox();

            box.Dock = DockStyle.Fill;

            box.Margin =
                new Padding(3, 5, 3, 5);

            return box;
        }

        private TextBox CreateMultilineTextBox()
        {
            TextBox box = CreateTextBox();

            box.Multiline = true;

            box.ScrollBars =
                ScrollBars.Vertical;

            return box;
        }

        private Button CreateButton(
            string text,
            Color backColor,
            Color foreColor)
        {
            Button button = new Button();

            button.Text = text;

            button.BackColor = backColor;

            button.ForeColor = foreColor;

            button.FlatStyle =
                FlatStyle.Flat;

            button.FlatAppearance.BorderSize = 0;

            button.Height = 34;

            button.Width = 115;

            button.Cursor = Cursors.Hand;

            button.Margin =
                new Padding(4, 3, 4, 3);

            return button;
        }

        private void AddFieldRow(
            TableLayoutPanel table,
            string labelText,
            Control control,
            int height)
        {
            int row = table.RowCount;

            table.RowCount++;

            table.RowStyles.Add(
                new RowStyle(SizeType.Absolute, height));

            Label label = new Label();

            label.Text = labelText;

            label.Dock = DockStyle.Fill;

            label.TextAlign =
                ContentAlignment.MiddleLeft;

            label.Margin =
                new Padding(0, 3, 8, 3);

            control.Dock = DockStyle.Fill;

            control.Margin =
                new Padding(3, 5, 3, 5);

            table.Controls.Add(label, 0, row);

            table.Controls.Add(control, 1, row);
        }

        private void AddFieldRow(
            TableLayoutPanel table,
            string labelText,
            Control control,
            int height,
            out TextBox textBox)
        {
            textBox = control as TextBox;

            if (textBox == null)
            {
                throw new InvalidOperationException(
                    "Bu alan TextBox olmalıdır.");
            }

            AddFieldRow(
                table,
                labelText,
                control,
                height
            );
        }

        // =========================================
        // FORM AÇILIŞI
        // =========================================

        private void WindowsManagementForm_Load(
            object sender,
            EventArgs e)
        {
            RefreshList();

            // Liste yüklense bile ilk kayıt seçilmez.
            // Form her zaman boş yeni kayıt modunda açılır.
            BeginNewRecord();
        }

        // =========================================
        // YENİ KAYIT MODU
        // =========================================

        private void BeginNewRecord()
        {
            _isNewRecord = true;

            _editingWindowsVersionId = null;

            _selectedLogoSourcePath = null;

            _loadingList = true;

            try
            {
                // ListBox'ın otomatik seçim yapmasını engelle.
                lstWindows.SelectedIndex = -1;
                lstWindows.ClearSelected();
            }
            finally
            {
                _loadingList = false;
            }

            txtName.Clear();
            txtDownloadUrl.Clear();
            txtLogoFileName.Clear();

            txtDescription.Clear();
            txtSupportNote.Clear();

            chkSupported.Checked = true;
            chkEnabled.Checked = true;

            SetLogoPreview(null);

            btnSave.Text = "Kaydet";

            // Yeni kayıt modunda mevcut kayıt silinemez.
            btnDelete.Enabled = false;

            txtName.Focus();
        }

        // =========================================
        // LİSTEYİ YENİLE
        // =========================================

        private void RefreshList()
        {
            try
            {
                long? selectedId = _isNewRecord
                    ? (long?)null
                    : _editingWindowsVersionId;

                _allItems.Clear();

                // Yönetim ekranında aktif ve devre dışı
                // kayıtların tamamı gösterilir.
                foreach (WindowsVersionItem item in
                    _repository.GetAll(true))
                {
                    _allItems.Add(item);
                }

                ApplySearch(selectedId);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Windows listesi yüklenirken hata oluştu:\n"
                    + ex.Message,
                    "Veritabanı Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // =========================================
        // LİSTE ARAMA
        // =========================================

        private void ApplySearch()
        {
            long? selectedId = _isNewRecord
                ? (long?)null
                : _editingWindowsVersionId;

            ApplySearch(selectedId);
        }

        private void ApplySearch(long? selectedId)
        {
            if (lstWindows == null)
                return;

            string search = txtSearch == null
                ? ""
                : txtSearch.Text.Trim();

            List<WindowsVersionItem> filtered =
                _allItems.Where(item =>
                    string.IsNullOrWhiteSpace(search) ||
                    (!string.IsNullOrEmpty(item.Name) &&
                     item.Name.IndexOf(
                         search,
                         StringComparison.OrdinalIgnoreCase
                     ) >= 0)
                ).ToList();

            _loadingList = true;

            try
            {
                lstWindows.DataSource = null;

                lstWindows.DisplayMember = "Name";

                lstWindows.DataSource = filtered;

                // DataSource atandığında ListBox ilk satırı
                // otomatik seçebilir. Bu seçimi kaldırıyoruz.
                lstWindows.SelectedIndex = -1;

                // Yalnızca düzenleme modundaysak önceki
                // düzenlenen kaydı tekrar seç.
                if (!_isNewRecord && selectedId.HasValue)
                {
                    for (int i = 0;
                         i < lstWindows.Items.Count;
                         i++)
                    {
                        WindowsVersionItem item =
                            lstWindows.Items[i] as WindowsVersionItem;

                        if (item != null &&
                            item.WindowsVersionId == selectedId.Value)
                        {
                            lstWindows.SelectedIndex = i;
                            break;
                        }
                    }
                }
            }
            finally
            {
                _loadingList = false;
            }

            // YENİ GÖSTERİM:
            // Örnek: 2 Kayıt Bulundu
            lblListInfo.Text =
                filtered.Count + " Kayıt Bulundu";
        }

        // =========================================
        // LİSTEDE KAYIT SEÇİMİ
        // =========================================

        private void LstWindows_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            if (_loadingList)
                return;

            WindowsVersionItem item =
                lstWindows.SelectedItem as WindowsVersionItem;

            if (item == null)
                return;

            LoadItem(item);
        }

        // =========================================
        // SEÇİLEN KAYDI FORMDA GÖSTER
        // =========================================

        private void LoadItem(WindowsVersionItem item)
        {
            if (item == null)
                return;

            _isNewRecord = false;

            _editingWindowsVersionId =
                item.WindowsVersionId;

            _selectedLogoSourcePath = null;

            txtName.Text = item.Name ?? "";

            txtDownloadUrl.Text =
                item.DownloadUrl ?? "";

            txtLogoFileName.Text =
                item.LogoFileName ?? "";

            txtDescription.Text =
                item.Description ?? "";

            txtSupportNote.Text =
                item.SupportNote ?? "";

            chkSupported.Checked =
                item.IsSupported;

            chkEnabled.Checked =
                item.IsEnabled;

            LoadLogoPreview(item.LogoFileName);

            btnSave.Text = "Güncelle";

            btnDelete.Enabled = !item.IsBuiltIn;
        }

        // =========================================
        // LOGO SEÇİMİ
        // =========================================

        private void BtnChooseLogo_Click(
            object sender,
            EventArgs e)
        {
            using (OpenFileDialog dialog =
                new OpenFileDialog())
            {
                dialog.Title = "Windows logosu seç";

                dialog.Filter =
                    "Resim Dosyaları|*.png;*.jpg;*.jpeg;*.bmp;*.ico|" +
                    "Tüm Dosyalar|*.*";

                if (dialog.ShowDialog(this) !=
                    DialogResult.OK)
                {
                    return;
                }

                try
                {
                    _selectedLogoSourcePath =
                        dialog.FileName;

                    txtLogoFileName.Text =
                        Path.GetFileName(dialog.FileName);

                    LoadLogoPreview(dialog.FileName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Logo açılamadı:\n" + ex.Message,
                        "Logo Hatası",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
        }

        // =========================================
        // LOGO ÖNİZLEME
        // =========================================

        private void LoadLogoPreview(string fileNameOrPath)
        {
            if (string.IsNullOrWhiteSpace(fileNameOrPath))
            {
                SetLogoPreview(null);
                return;
            }

            string path = fileNameOrPath;

            if (!Path.IsPathRooted(path))
            {
                path = Path.Combine(
                    _imagesFolder,
                    path
                );
            }

            if (!File.Exists(path))
            {
                SetLogoPreview(null);
                return;
            }

            try
            {
                using (Image source = Image.FromFile(path))
                {
                    SetLogoPreview(new Bitmap(source));
                }
            }
            catch
            {
                SetLogoPreview(null);
            }
        }

        private void SetLogoPreview(Image image)
        {
            if (picLogo == null || picLogo.IsDisposed)
            {
                if (image != null)
                    image.Dispose();

                return;
            }

            Image oldImage = picLogo.Image;

            picLogo.Image = image;

            if (oldImage != null)
                oldImage.Dispose();
        }

        // =========================================
        // LOGOYU UYGULAMA KLASÖRÜNE KAYDET
        // =========================================

        private bool EnsureLogoStored()
        {
            string fileName =
                txtLogoFileName.Text.Trim();

            if (string.IsNullOrWhiteSpace(fileName))
            {
                MessageBox.Show(
                    "Lütfen bir Windows logosu seçin.",
                    "Logo Gerekli",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return false;
            }

            if (!string.IsNullOrWhiteSpace(
                _selectedLogoSourcePath))
            {
                if (!File.Exists(_selectedLogoSourcePath))
                {
                    MessageBox.Show(
                        "Seçilen logo dosyası bulunamadı.");

                    return false;
                }

                string safeFileName =
                    Path.GetFileName(
                        _selectedLogoSourcePath
                    );

                string destination =
                    Path.Combine(
                        _imagesFolder,
                        safeFileName
                    );

                string sourceFullPath =
                    Path.GetFullPath(
                        _selectedLogoSourcePath
                    );

                string destinationFullPath =
                    Path.GetFullPath(destination);

                if (!string.Equals(
                    sourceFullPath,
                    destinationFullPath,
                    StringComparison.OrdinalIgnoreCase))
                {
                    File.Copy(
                        _selectedLogoSourcePath,
                        destination,
                        true
                    );
                }

                txtLogoFileName.Text = safeFileName;
            }

            string savedFileName =
                Path.GetFileName(
                    txtLogoFileName.Text
                );

            string savedLogo =
                Path.Combine(
                    _imagesFolder,
                    savedFileName
                );

            if (!File.Exists(savedLogo))
            {
                MessageBox.Show(
                    "Logo dosyası uygulamanın Windows resimleri " +
                    "klasöründe bulunamadı. Lütfen tekrar logo seçin.",
                    "Logo Bulunamadı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return false;
            }

            txtLogoFileName.Text = savedFileName;

            return true;
        }

        // =========================================
        // KAYDET / GÜNCELLE
        // =========================================

        private void BtnSave_Click(
            object sender,
            EventArgs e)
        {
            string name = txtName.Text.Trim();

            string downloadUrl =
                txtDownloadUrl.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show(
                    "Windows sürümünün adını girin.");

                txtName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(downloadUrl))
            {
                MessageBox.Show(
                    "Windows indirme bağlantısını girin.");

                txtDownloadUrl.Focus();
                return;
            }

            Uri uri;

            if (!Uri.TryCreate(
                downloadUrl,
                UriKind.Absolute,
                out uri) ||
                (uri.Scheme != Uri.UriSchemeHttp &&
                 uri.Scheme != Uri.UriSchemeHttps))
            {
                MessageBox.Show(
                    "Geçerli bir HTTP veya HTTPS indirme bağlantısı girin.",
                    "Bağlantı Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtDownloadUrl.Focus();
                return;
            }

            // Yeni kayıt ve düzenleme modları birbirinden
            // tamamen bağımsızdır.
            bool isCreatingNewRecord = _isNewRecord;

            long? editingId = _editingWindowsVersionId;

            if (!isCreatingNewRecord &&
                (!editingId.HasValue || editingId.Value <= 0))
            {
                MessageBox.Show(
                    "Düzenlenecek kayıt seçili değil. " +
                    "Yeni kayıt eklemek için Yeni Ekle düğmesine basın.",
                    "Kayıt Seçimi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            // Aynı isimde başka kayıt var mı?
            if (_repository.ExistsByName(
                name,
                isCreatingNewRecord ? null : editingId))
            {
                MessageBox.Show(
                    "Bu isimde başka bir Windows sürümü zaten kayıtlı.",
                    "Tekrarlanan Kayıt",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            if (!EnsureLogoStored())
                return;

            try
            {
                WindowsVersionItem item =
                    new WindowsVersionItem();

                item.Name = name;

                item.DownloadUrl = downloadUrl;

                item.LogoFileName =
                    txtLogoFileName.Text.Trim();

                item.IsSupported =
                    chkSupported.Checked;

                item.IsEnabled =
                    chkEnabled.Checked;

                item.Description =
                    txtDescription.Text.Trim();

                item.SupportNote =
                    txtSupportNote.Text.Trim();

                if (isCreatingNewRecord)
                {
                    // YENİ KAYIT:
                    // Her zaman INSERT çalışır.
                    // Kayıt numarası kullanıcıya gösterilmez.
                    _repository.Add(item);

                    MessageBox.Show(
                        "Windows sürümü başarıyla eklendi.",
                        "İşlem Tamamlandı",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
                else
                {
                    // GÜNCELLEME:
                    // Yalnızca açıkça seçilen kayıt güncellenir.
                    item.WindowsVersionId = editingId.Value;

                    _repository.Update(item);

                    MessageBox.Show(
                        "Windows sürümü başarıyla güncellendi.",
                        "İşlem Tamamlandı",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }

                // Listeyi yenile.
                RefreshList();

                // Kayıt işleminden sonra yeni kayıt moduna dön.
                BeginNewRecord();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Kayıt sırasında hata oluştu:\n" +
                    ex.Message,
                    "Kayıt Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // =========================================
        // KAYIT SİL
        // =========================================

        private void BtnDelete_Click(
            object sender,
            EventArgs e)
        {
            if (_isNewRecord ||
                !_editingWindowsVersionId.HasValue)
            {
                MessageBox.Show(
                    "Önce silinecek Windows sürümünü seçin.");

                return;
            }

            WindowsVersionItem item =
                _repository.GetById(
                    _editingWindowsVersionId.Value
                );

            if (item == null)
            {
                MessageBox.Show(
                    "Silinecek Windows sürümü bulunamadı.",
                    "Kayıt Bulunamadı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                RefreshList();
                BeginNewRecord();

                return;
            }

            if (item.IsBuiltIn)
            {
                MessageBox.Show(
                    "Bu kayıt uygulamanın varsayılan kaydıdır ve silinemez.",
                    "Silme Engellendi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            DialogResult result = MessageBox.Show(
                "\"" + item.Name +
                "\" kaydını silmek istediğinize emin misiniz?",
                "Windows Sürümünü Sil",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result != DialogResult.Yes)
                return;

            try
            {
                _repository.Delete(item.WindowsVersionId);

                MessageBox.Show(
                    "Windows sürümü silindi.",
                    "İşlem Tamamlandı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                RefreshList();

                BeginNewRecord();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Silme sırasında hata oluştu:\n" +
                    ex.Message,
                    "Silme Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // =========================================
        // WINDOWS TEMASINI OKU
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
                        return _darkTheme;

                    object value =
                        key.GetValue(
                            "AppsUseLightTheme",
                            _darkTheme ? 0 : 1
                        );

                    return Convert.ToInt32(value) == 0;
                }
            }
            catch
            {
                return _darkTheme;
            }
        }

        // =========================================
        // BAŞLIK ÇUBUĞU TEMASI
        // =========================================

        private void ApplyTitleBarTheme(bool dark)
        {
            if (!IsHandleCreated || IsDisposed)
                return;

            if (_lastTitleBarTheme.HasValue &&
                _lastTitleBarTheme.Value == dark)
            {
                return;
            }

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

                _lastTitleBarTheme = dark;
            }
            catch
            {
                // Desteklenmeyen Windows sürümlerinde varsayılan tema kullanılır.
            }
        }

        // =========================================
        // GENEL AÇIK / KOYU TEMA
        // =========================================

        public void ApplyTheme(bool dark)
        {
            _darkTheme = dark;

            Color back = dark
                ? DarkBack
                : LightBack;

            Color panel = dark
                ? DarkPanel
                : LightPanel;

            Color text = dark
                ? DarkText
                : LightText;

            Color muted = dark
                ? DarkMuted
                : LightMuted;

            BackColor = back;
            ForeColor = text;

            ApplyThemeToControls(
                this,
                back,
                panel,
                text,
                muted
            );

            btnNew.BackColor = Accent;
            btnNew.ForeColor = Color.White;

            btnSave.BackColor = Accent;
            btnSave.ForeColor = Color.White;

            btnChooseLogo.BackColor = Accent;
            btnChooseLogo.ForeColor = Color.White;

            btnDelete.BackColor =
                Color.FromArgb(190, 55, 55);

            btnDelete.ForeColor = Color.White;

            btnRefresh.BackColor =
                Color.FromArgb(105, 115, 130);

            btnRefresh.ForeColor = Color.White;

            btnClose.BackColor =
                Color.FromArgb(105, 115, 130);

            btnClose.ForeColor = Color.White;

            // Yeni kayıt modunda silme kapalı kalır.
            if (_isNewRecord)
                btnDelete.Enabled = false;

            ApplyTitleBarTheme(dark);

            Invalidate(true);
            Update();
        }

        // =========================================
        // KONTROLLERİN TEMASINI GÜNCELLE
        // =========================================

        private void ApplyThemeToControls(
            Control parent,
            Color back,
            Color panel,
            Color text,
            Color muted)
        {
            foreach (Control control in parent.Controls)
            {
                if (control is TextBox ||
                    control is ListBox)
                {
                    control.BackColor =
                        _darkTheme
                            ? DarkBack
                            : Color.White;

                    control.ForeColor = text;
                }
                else if (control is PictureBox)
                {
                    control.BackColor = panel;
                }
                else if (control is Label)
                {
                    control.BackColor = Color.Transparent;
                    control.ForeColor = text;
                }
                else if (control is CheckBox)
                {
                    control.BackColor = Color.Transparent;
                    control.ForeColor = text;
                }
                else if (control is Button)
                {
                    control.ForeColor = Color.White;
                }
                else if (control is Panel ||
                         control is TableLayoutPanel ||
                         control is FlowLayoutPanel ||
                         control is SplitContainer)
                {
                    control.BackColor = panel;
                    control.ForeColor = text;
                }
                else
                {
                    control.BackColor = back;
                    control.ForeColor = text;
                }

                ApplyThemeToControls(
                    control,
                    back,
                    panel,
                    text,
                    muted
                );
            }
        }

        // =========================================
        // WINDOWS TEMA DEĞİŞİKLİĞİ EVENTİ
        // =========================================

        private void SystemEvents_UserPreferenceChanged(
            object sender,
            UserPreferenceChangedEventArgs e)
        {
            QueueThemeRefresh();
        }

        private void QueueThemeRefresh()
        {
            if (IsDisposed ||
                Disposing ||
                !IsHandleCreated)
            {
                return;
            }

            try
            {
                if (InvokeRequired)
                {
                    BeginInvoke(
                        (MethodInvoker)delegate
                        {
                            RefreshThemeFromWindows();
                        }
                    );
                }
                else
                {
                    RefreshThemeFromWindows();
                }
            }
            catch
            {
                // Form kapanırken gelen tema bildirimi yok sayılır.
            }
        }

        private void RefreshThemeFromWindows()
        {
            if (IsDisposed || Disposing)
                return;

            bool currentDark = IsWindowsDarkTheme();

            if (_darkTheme != currentDark)
            {
                ApplyTheme(currentDark);
            }
            else
            {
                ApplyTitleBarTheme(currentDark);
            }
        }

        // =========================================
        // WINDOWS TEMA MESAJLARI
        // =========================================

        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);

            if (m.Msg == WM_SETTINGCHANGE ||
                m.Msg == WM_THEMECHANGED ||
                m.Msg == WM_SYSCOLORCHANGE)
            {
                QueueThemeRefresh();
            }
        }

        // =========================================
        // FORM KAPANIŞI
        // =========================================

        private void WindowsManagementForm_FormClosed(
            object sender,
            FormClosedEventArgs e)
        {
            if (_themeEventConnected)
            {
                SystemEvents.UserPreferenceChanged -=
                    SystemEvents_UserPreferenceChanged;

                _themeEventConnected = false;
            }

            if (picLogo != null &&
                picLogo.Image != null)
            {
                Image image = picLogo.Image;

                picLogo.Image = null;

                image.Dispose();
            }
        }
    }
}
