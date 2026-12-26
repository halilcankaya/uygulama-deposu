
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

using UygulamaDeposu.Data.Repositories;
using UygulamaDeposu.Services;

namespace UygulamaDeposu.Pages
{
    public partial class ApplicationsPage : UserControl
    {
        private readonly ApplicationsRepository _repository;
        private readonly WingetInstaller _wingetInstaller;

        private bool _darkTheme;
        private bool _loadingCategories;

        private readonly Color _activeUnderlineColor =
            Color.FromArgb(25, 112, 220);

        public ApplicationsPage() : this(false)
        {
        }

        public ApplicationsPage(bool darkTheme)
        {
            InitializeComponent();

            _repository = new ApplicationsRepository();
            _wingetInstaller = new WingetInstaller();

            _darkTheme = darkTheme;

            ConfigureControls();
            ConnectEvents();

            LoadCategories();
            ApplyTheme(_darkTheme);
            RefreshApplications();
        }

        // =========================================
        // KONTROLLERİ HAZIRLA
        // =========================================

        private void ConfigureControls()
        {
            txtSearch.BorderStyle = BorderStyle.None;

            cmbCategory.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cmbCategory.DrawMode =
                DrawMode.OwnerDrawFixed;

            cmbCategory.FlatStyle =
                FlatStyle.Flat;

            cmbCategory.ItemHeight = 24;

            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.UseVisualStyleBackColor = false;

            // Kontrollerin konumlarını pencere genişliğine
            // göre kendimiz ayarlayacağız.
            txtSearch.Anchor =
                AnchorStyles.Top | AnchorStyles.Left;

            cmbCategory.Anchor =
                AnchorStyles.Top | AnchorStyles.Left;

            btnRefresh.Anchor =
                AnchorStyles.Top | AnchorStyles.Left;

            pnlSearchUnderline.Anchor =
                AnchorStyles.Top | AnchorStyles.Left;

            pnlCategoryUnderline.Anchor =
                AnchorStyles.Top | AnchorStyles.Left;

            pnlRefreshUnderline.Anchor =
                AnchorStyles.Top | AnchorStyles.Left;

            LayoutFilterControls();
            UpdateUnderlineColors();
        }

        // =========================================
        // KONTROLLERİN OTOMATİK YERLEŞİMİ
        // =========================================

        private void LayoutFilterControls()
        {
            if (pnlHeader == null)
                return;

            int headerWidth = pnlHeader.ClientSize.Width;

            if (headerWidth <= 0)
                return;

            const int rightMargin = 20;
            const int leftReserved = 155;
            const int categoryWidth = 175;
            const int refreshWidth = 85;
            const int gap = 12;

            // Arama kutusu genişliği mevcut alana göre hesaplanır.
            int availableSearchWidth =
                headerWidth
                - rightMargin
                - leftReserved
                - categoryWidth
                - refreshWidth
                - (gap * 2);

            int searchWidth = Math.Max(
                140,
                Math.Min(250, availableSearchWidth));

            int refreshX =
                headerWidth - rightMargin - refreshWidth;

            int categoryX =
                refreshX - gap - categoryWidth;

            int searchX =
                categoryX - gap - searchWidth;

            // Arama kutusu
            txtSearch.SetBounds(
                searchX,
                85,
                searchWidth,
                20);

            pnlSearchUnderline.SetBounds(
                searchX,
                110,
                searchWidth,
                2);

            // Kategori
            cmbCategory.SetBounds(
                categoryX,
                82,
                categoryWidth,
                25);

            pnlCategoryUnderline.SetBounds(
                categoryX,
                110,
                categoryWidth,
                2);

            // Yenile
            btnRefresh.SetBounds(
                refreshX,
                82,
                refreshWidth,
                25);

            pnlRefreshUnderline.SetBounds(
                refreshX,
                110,
                refreshWidth,
                2);
        }

        // =========================================
        // OLAY BAĞLANTILARI
        // =========================================

        private void ConnectEvents()
        {
            pnlHeader.Resize += PnlHeader_Resize;

            btnRefresh.Click += BtnRefresh_Click;

            txtSearch.TextChanged += TxtSearch_TextChanged;

            cmbCategory.SelectedIndexChanged +=
                CmbCategory_SelectedIndexChanged;

            cmbCategory.DrawItem += CmbCategory_DrawItem;

            txtSearch.Enter += FilterControl_Enter;
            txtSearch.Leave += FilterControl_Leave;

            cmbCategory.Enter += FilterControl_Enter;
            cmbCategory.Leave += FilterControl_Leave;

            cmbCategory.DropDown += FilterControl_Enter;
            cmbCategory.DropDownClosed += FilterControl_Leave;

            btnRefresh.Enter += FilterControl_Enter;
            btnRefresh.Leave += FilterControl_Leave;
        }

        private void PnlHeader_Resize(object sender, EventArgs e)
        {
            LayoutFilterControls();
            UpdateUnderlineColors();
        }

        // =========================================
        // ALT ÇİZGİLER
        // =========================================

        private void FilterControl_Enter(object sender, EventArgs e)
        {
            UpdateUnderlineColors();
        }

        private void FilterControl_Leave(object sender, EventArgs e)
        {
            UpdateUnderlineColors();
        }

        private void UpdateUnderlineColors()
        {
            if (pnlSearchUnderline == null)
                return;

            Color normalColor = _darkTheme
                ? Color.FromArgb(78, 78, 78)
                : Color.FromArgb(145, 145, 145);

            pnlSearchUnderline.BackColor =
                txtSearch.Focused
                    ? _activeUnderlineColor
                    : normalColor;

            pnlCategoryUnderline.BackColor =
                cmbCategory.Focused
                    ? _activeUnderlineColor
                    : normalColor;

            pnlRefreshUnderline.BackColor =
                btnRefresh.Focused
                    ? _activeUnderlineColor
                    : normalColor;
        }

        // =========================================
        // KATEGORİLER
        // =========================================

        private void LoadCategories()
        {
            _loadingCategories = true;

            try
            {
                cmbCategory.Items.Clear();

                cmbCategory.Items.Add("Tüm Kategoriler");

                IEnumerable<string> categories =
                    _repository.GetCategories(false);

                if (categories != null)
                {
                    foreach (string category in categories)
                    {
                        if (!string.IsNullOrWhiteSpace(category))
                        {
                            cmbCategory.Items.Add(category);
                        }
                    }
                }

                cmbCategory.SelectedIndex = 0;
            }
            finally
            {
                _loadingCategories = false;
            }

            UpdateUnderlineColors();
        }

        private void CmbCategory_DrawItem(
            object sender,
            DrawItemEventArgs e)
        {
            if (e.Bounds.Width <= 0 || e.Bounds.Height <= 0)
                return;

            bool selected =
                (e.State & DrawItemState.Selected) ==
                DrawItemState.Selected;

            Color background = _darkTheme
                ? Color.FromArgb(45, 45, 45)
                : Color.WhiteSmoke;

            Color foreground = _darkTheme
                ? Color.White
                : Color.FromArgb(35, 35, 35);

            if (selected)
            {
                background = _darkTheme
                    ? Color.FromArgb(60, 60, 60)
                    : Color.FromArgb(230, 230, 230);
            }

            using (SolidBrush backgroundBrush =
                new SolidBrush(background))
            {
                e.Graphics.FillRectangle(
                    backgroundBrush,
                    e.Bounds);
            }

            string itemText = e.Index >= 0
                ? cmbCategory.Items[e.Index].ToString()
                : cmbCategory.Text;

            Rectangle textBounds = e.Bounds;
            textBounds.X += 7;
            textBounds.Width -= 10;

            using (SolidBrush foregroundBrush =
                new SolidBrush(foreground))
            using (StringFormat format = new StringFormat())
            {
                format.LineAlignment = StringAlignment.Center;
                format.Trimming =
                    StringTrimming.EllipsisCharacter;

                e.Graphics.DrawString(
                    itemText,
                    e.Font ?? cmbCategory.Font,
                    foregroundBrush,
                    textBounds,
                    format);
            }
        }

        // =========================================
        // UYGULAMALARI YÜKLE
        // =========================================

        private void RefreshApplications()
        {
            flpApplications.SuspendLayout();

            try
            {
                while (flpApplications.Controls.Count > 0)
                {
                    Control oldControl =
                        flpApplications.Controls[0];

                    flpApplications.Controls.Remove(oldControl);
                    oldControl.Dispose();
                }

                string category = null;

                if (cmbCategory.SelectedIndex > 0 &&
                    cmbCategory.SelectedItem != null)
                {
                    category =
                        cmbCategory.SelectedItem.ToString();
                }

                IEnumerable<ApplicationItem> applications =
                    _repository.Search(
                        txtSearch.Text.Trim(),
                        category,
                        true,
                        false);

                int count = 0;

                if (applications != null)
                {
                    foreach (ApplicationItem item in applications)
                    {
                        if (item == null)
                            continue;

                        ApplicationCard card =
                            new ApplicationCard();

                        card.Width = 310;
                        card.Margin = new Padding(8);

                        card.Bind(item);
                        card.ApplyTheme(_darkTheme);

                        card.ActionRequested += async (sender, e) =>
                        {
                            await HandleApplicationActionAsync(
                                e.Application,
                                card);
                        };

                        flpApplications.Controls.Add(card);
                        count++;
                    }
                }

                lblResultCount.Text = count + " uygulama";

                lblEmpty.Visible = count == 0;
                flpApplications.Visible = count > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Uygulamalar yüklenirken bir hata oluştu:\n\n"
                    + ex.Message,
                    "Uygulama Deposu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                lblEmpty.Visible = true;
                flpApplications.Visible = false;
            }
            finally
            {
                flpApplications.ResumeLayout();
                UpdateUnderlineColors();
            }
        }

        // =========================================
        // KURULUM VE İNDİRME
        // =========================================

        private async Task HandleApplicationActionAsync(
            ApplicationItem item,
            ApplicationCard card)
        {
            if (item == null || card == null || card.IsDisposed)
                return;

            string installMethod = item.InstallMethod ?? "";

            if (installMethod.Equals(
                "Winget",
                StringComparison.OrdinalIgnoreCase))
            {
                if (string.IsNullOrWhiteSpace(item.WingetId))
                {
                    MessageBox.Show(
                        "Bu uygulamanın Winget kimliği tanımlanmamış.",
                        "Kurulum",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                card.Enabled = false;

                try
                {
                    WingetInstallResult result =
                        await _wingetInstaller.InstallAsync(
                            item.WingetId);

                    string message = result.Message;

                    if (!result.Success &&
                        !string.IsNullOrWhiteSpace(result.StandardError))
                    {
                        message +=
                            "\n\nAyrıntı:\n" + result.StandardError;
                    }

                    MessageBox.Show(
                        this,
                        message,
                        result.Success
                            ? "Kurulum Tamamlandı"
                            : "Kurulum Hatası",
                        MessageBoxButtons.OK,
                        result.Success
                            ? MessageBoxIcon.Information
                            : MessageBoxIcon.Warning);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Kurulum sırasında hata oluştu:\n\n"
                        + ex.Message,
                        "Kurulum Hatası",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
                finally
                {
                    if (!card.IsDisposed)
                        card.Enabled = true;
                }

                return;
            }

            if (installMethod.Equals(
                "Browser",
                StringComparison.OrdinalIgnoreCase))
            {
                OpenDownloadPage(item.DownloadUrl);
                return;
            }

            MessageBox.Show(
                "Bu uygulama için geçerli bir kurulum yöntemi tanımlanmamış.",
                "Uygulama Deposu",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        private void OpenDownloadPage(string downloadUrl)
        {
            if (string.IsNullOrWhiteSpace(downloadUrl) ||
                !Uri.TryCreate(
                    downloadUrl,
                    UriKind.Absolute,
                    out Uri uri) ||
                (uri.Scheme != Uri.UriSchemeHttp &&
                 uri.Scheme != Uri.UriSchemeHttps))
            {
                MessageBox.Show(
                    "Uygulamanın indirme bağlantısı geçersiz.",
                    "İndirme",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = uri.AbsoluteUri,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "İndirme sayfası açılamadı:\n\n"
                    + ex.Message,
                    "İndirme Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =========================================
        // TEMA
        // =========================================

        public void ApplyTheme(bool darkTheme)
        {
            _darkTheme = darkTheme;

            Color background = darkTheme
                ? Color.FromArgb(30, 30, 30)
                : Color.White;

            Color foreground = darkTheme
                ? Color.White
                : Color.FromArgb(35, 35, 35);

            Color controlBackground = darkTheme
                ? Color.FromArgb(45, 45, 45)
                : Color.WhiteSmoke;

            BackColor = background;

            pnlHeader.BackColor = background;
            pnlResults.BackColor = background;
            flpApplications.BackColor = background;

            lblTitle.ForeColor = foreground;
            lblDescription.ForeColor = foreground;
            lblResultCount.ForeColor = foreground;

            lblEmpty.ForeColor = foreground;
            lblEmpty.BackColor = background;

            txtSearch.BorderStyle = BorderStyle.None;
            txtSearch.BackColor = controlBackground;
            txtSearch.ForeColor = foreground;

            cmbCategory.FlatStyle = FlatStyle.Flat;
            cmbCategory.DrawMode = DrawMode.OwnerDrawFixed;
            cmbCategory.BackColor = controlBackground;
            cmbCategory.ForeColor = foreground;

            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.UseVisualStyleBackColor = false;

            btnRefresh.BackColor = controlBackground;
            btnRefresh.ForeColor = foreground;

            btnRefresh.FlatAppearance.MouseOverBackColor =
                darkTheme
                    ? Color.FromArgb(60, 60, 60)
                    : Color.FromArgb(225, 230, 238);

            btnRefresh.FlatAppearance.MouseDownBackColor =
                darkTheme
                    ? Color.FromArgb(70, 70, 70)
                    : Color.FromArgb(210, 220, 235);

            LayoutFilterControls();
            UpdateUnderlineColors();

            cmbCategory.Invalidate();
            txtSearch.Invalidate();
            btnRefresh.Invalidate();

            foreach (Control control in flpApplications.Controls)
            {
                ApplicationCard card = control as ApplicationCard;

                if (card != null)
                {
                    card.ApplyTheme(darkTheme);
                }
            }
        }

        // =========================================
        // OLAYLAR
        // =========================================

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadCategories();
            RefreshApplications();
        }

        private void TxtSearch_TextChanged(
            object sender,
            EventArgs e)
        {
            RefreshApplications();
        }

        private void CmbCategory_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            if (_loadingCategories)
                return;

            RefreshApplications();
        }
    }
}
