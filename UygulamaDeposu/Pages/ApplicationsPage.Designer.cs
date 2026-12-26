
namespace UygulamaDeposu.Pages
{
    partial class ApplicationsPage
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Label lblResultCount;
        private System.Windows.Forms.Panel pnlResults;
        private System.Windows.Forms.FlowLayoutPanel flpApplications;
        private System.Windows.Forms.Label lblEmpty;

        // Kontrollerin alt çizgileri
        private System.Windows.Forms.Panel pnlSearchUnderline;
        private System.Windows.Forms.Panel pnlCategoryUnderline;
        private System.Windows.Forms.Panel pnlRefreshUnderline;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.lblResultCount = new System.Windows.Forms.Label();
            this.pnlSearchUnderline = new System.Windows.Forms.Panel();
            this.pnlCategoryUnderline = new System.Windows.Forms.Panel();
            this.pnlRefreshUnderline = new System.Windows.Forms.Panel();
            this.pnlResults = new System.Windows.Forms.Panel();
            this.flpApplications = new System.Windows.Forms.FlowLayoutPanel();
            this.lblEmpty = new System.Windows.Forms.Label();

            this.pnlHeader.SuspendLayout();
            this.pnlResults.SuspendLayout();
            this.SuspendLayout();

            // pnlHeader
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblDescription);
            this.pnlHeader.Controls.Add(this.lblResultCount);
            this.pnlHeader.Controls.Add(this.txtSearch);
            this.pnlHeader.Controls.Add(this.cmbCategory);
            this.pnlHeader.Controls.Add(this.btnRefresh);

            this.pnlHeader.Controls.Add(this.pnlSearchUnderline);
            this.pnlHeader.Controls.Add(this.pnlCategoryUnderline);
            this.pnlHeader.Controls.Add(this.pnlRefreshUnderline);

            this.pnlHeader.Dock =
                System.Windows.Forms.DockStyle.Top;

            this.pnlHeader.Height = 125;
            this.pnlHeader.Padding =
                new System.Windows.Forms.Padding(20);

            this.pnlHeader.Name = "pnlHeader";

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font(
                "Segoe UI",
                18F,
                System.Drawing.FontStyle.Bold);

            this.lblTitle.Location =
                new System.Drawing.Point(20, 12);

            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "Uygulamalar";

            // lblDescription
            this.lblDescription.AutoSize = true;
            this.lblDescription.Font = new System.Drawing.Font(
                "Segoe UI",
                9F);

            this.lblDescription.Location =
                new System.Drawing.Point(23, 49);

            this.lblDescription.Name = "lblDescription";

            this.lblDescription.Text =
                "Bilgisayarınıza uygulama bulun, indirin ve kurun.";

            // lblResultCount
            this.lblResultCount.AutoSize = false;

            this.lblResultCount.Font = new System.Drawing.Font(
                "Segoe UI",
                9F);

            this.lblResultCount.Location =
                new System.Drawing.Point(23, 88);

            this.lblResultCount.Name = "lblResultCount";
            this.lblResultCount.Size =
                new System.Drawing.Size(240, 20);

            this.lblResultCount.Text = "0 uygulama";

            this.lblResultCount.TextAlign =
                System.Drawing.ContentAlignment.MiddleLeft;

            // txtSearch
            this.txtSearch.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right;

            this.txtSearch.BorderStyle =
                System.Windows.Forms.BorderStyle.None;

            this.txtSearch.Font = new System.Drawing.Font(
                "Segoe UI",
                9F);

            this.txtSearch.Location =
                new System.Drawing.Point(296, 85);

            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size =
                new System.Drawing.Size(250, 20);

            this.txtSearch.TabIndex = 0;

            // cmbCategory
            this.cmbCategory.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right;

            this.cmbCategory.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.cmbCategory.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;

            this.cmbCategory.Font = new System.Drawing.Font(
                "Segoe UI",
                9F);

            this.cmbCategory.Location =
                new System.Drawing.Point(558, 82);

            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.Size =
                new System.Drawing.Size(175, 25);

            this.cmbCategory.TabIndex = 1;

            // btnRefresh
            this.btnRefresh.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right;

            this.btnRefresh.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;

            this.btnRefresh.FlatAppearance.BorderSize = 0;

            this.btnRefresh.Font = new System.Drawing.Font(
                "Segoe UI",
                9F);

            this.btnRefresh.Location =
                new System.Drawing.Point(745, 82);

            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size =
                new System.Drawing.Size(85, 25);

            this.btnRefresh.TabIndex = 2;
            this.btnRefresh.Text = "Yenile";

            this.btnRefresh.UseVisualStyleBackColor = false;

            // Arama alt çizgisi
            this.pnlSearchUnderline.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right;

            this.pnlSearchUnderline.Location =
                new System.Drawing.Point(296, 110);

            this.pnlSearchUnderline.Name =
                "pnlSearchUnderline";

            this.pnlSearchUnderline.Size =
                new System.Drawing.Size(250, 2);

            this.pnlSearchUnderline.BackColor =
                System.Drawing.Color.FromArgb(78, 78, 78);

            // Kategori alt çizgisi
            this.pnlCategoryUnderline.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right;

            this.pnlCategoryUnderline.Location =
                new System.Drawing.Point(558, 110);

            this.pnlCategoryUnderline.Name =
                "pnlCategoryUnderline";

            this.pnlCategoryUnderline.Size =
                new System.Drawing.Size(175, 2);

            this.pnlCategoryUnderline.BackColor =
                System.Drawing.Color.FromArgb(78, 78, 78);

            // Yenile alt çizgisi
            this.pnlRefreshUnderline.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right;

            this.pnlRefreshUnderline.Location =
                new System.Drawing.Point(745, 110);

            this.pnlRefreshUnderline.Name =
                "pnlRefreshUnderline";

            this.pnlRefreshUnderline.Size =
                new System.Drawing.Size(85, 2);

            this.pnlRefreshUnderline.BackColor =
                System.Drawing.Color.FromArgb(78, 78, 78);

            // pnlResults
            this.pnlResults.Controls.Add(this.flpApplications);
            this.pnlResults.Controls.Add(this.lblEmpty);

            this.pnlResults.Dock =
                System.Windows.Forms.DockStyle.Fill;

            this.pnlResults.Name = "pnlResults";

            // flpApplications
            this.flpApplications.AutoScroll = true;

            this.flpApplications.Dock =
                System.Windows.Forms.DockStyle.Fill;

            this.flpApplications.FlowDirection =
                System.Windows.Forms.FlowDirection.LeftToRight;

            this.flpApplications.Name = "flpApplications";

            this.flpApplications.Padding =
                new System.Windows.Forms.Padding(15);

            this.flpApplications.WrapContents = true;

            // lblEmpty
            this.lblEmpty.Dock =
                System.Windows.Forms.DockStyle.Fill;

            this.lblEmpty.Font = new System.Drawing.Font(
                "Segoe UI",
                11F);

            this.lblEmpty.Name = "lblEmpty";

            this.lblEmpty.Text =
                "Henüz listelenecek bir uygulama bulunmuyor.";

            this.lblEmpty.TextAlign =
                System.Drawing.ContentAlignment.MiddleCenter;

            this.lblEmpty.Visible = false;

            // ApplicationsPage
            this.AutoScaleDimensions =
                new System.Drawing.SizeF(7F, 15F);

            this.AutoScaleMode =
                System.Windows.Forms.AutoScaleMode.Font;

            this.Controls.Add(this.pnlResults);
            this.Controls.Add(this.pnlHeader);

            this.Name = "ApplicationsPage";

            this.Size =
                new System.Drawing.Size(850, 550);

            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();

            this.pnlResults.ResumeLayout(false);

            this.ResumeLayout(false);
        }
    }
}
