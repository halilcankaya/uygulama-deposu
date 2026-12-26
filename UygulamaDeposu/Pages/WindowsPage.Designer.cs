
namespace UygulamaDeposu.Pages
{
    partial class WindowsPage
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel pnlScroll;
        private System.Windows.Forms.TableLayoutPanel tlpRoot;

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Panel pnlHero;
        private System.Windows.Forms.Panel pnlFilter;

        private System.Windows.Forms.Panel pnlSupportedList;
        private System.Windows.Forms.Panel pnlUnsupportedList;

        private System.Windows.Forms.FlowLayoutPanel flpSupported;
        private System.Windows.Forms.FlowLayoutPanel flpUnsupported;

        private System.Windows.Forms.PictureBox picHeroLogo;

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;

        private System.Windows.Forms.Label lblHeroTitle;
        private System.Windows.Forms.Label lblHeroDescription;

        private System.Windows.Forms.Label lblSupportedTitle;
        private System.Windows.Forms.Label lblUnsupportedTitle;

        private System.Windows.Forms.Label lblSupportedEmpty;
        private System.Windows.Forms.Label lblUnsupportedEmpty;

        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.ComboBox cmbStatus;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlScroll = new System.Windows.Forms.Panel();
            this.tlpRoot = new System.Windows.Forms.TableLayoutPanel();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.pnlHero = new System.Windows.Forms.Panel();
            this.picHeroLogo = new System.Windows.Forms.PictureBox();
            this.lblHeroTitle = new System.Windows.Forms.Label();
            this.lblHeroDescription = new System.Windows.Forms.Label();
            this.pnlFilter = new System.Windows.Forms.Panel();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.lblSupportedTitle = new System.Windows.Forms.Label();
            this.pnlSupportedList = new System.Windows.Forms.Panel();
            this.flpSupported = new System.Windows.Forms.FlowLayoutPanel();
            this.lblSupportedEmpty = new System.Windows.Forms.Label();
            this.lblUnsupportedTitle = new System.Windows.Forms.Label();
            this.pnlUnsupportedList = new System.Windows.Forms.Panel();
            this.flpUnsupported = new System.Windows.Forms.FlowLayoutPanel();
            this.lblUnsupportedEmpty = new System.Windows.Forms.Label();
            this.pnlScroll.SuspendLayout();
            this.tlpRoot.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.pnlHero.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picHeroLogo)).BeginInit();
            this.pnlFilter.SuspendLayout();
            this.pnlSupportedList.SuspendLayout();
            this.pnlUnsupportedList.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlScroll
            // 
            this.pnlScroll.AutoScroll = true;
            this.pnlScroll.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(245)))), ((int)(((byte)(250)))));
            this.pnlScroll.Controls.Add(this.tlpRoot);
            this.pnlScroll.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlScroll.Location = new System.Drawing.Point(0, 0);
            this.pnlScroll.Name = "pnlScroll";
            this.pnlScroll.Size = new System.Drawing.Size(1000, 700);
            this.pnlScroll.TabIndex = 0;
            this.pnlScroll.Tag = "background";
            // 
            // tlpRoot
            // 
            this.tlpRoot.AutoSize = true;
            this.tlpRoot.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tlpRoot.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(245)))), ((int)(((byte)(250)))));
            this.tlpRoot.ColumnCount = 1;
            this.tlpRoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRoot.Controls.Add(this.pnlHeader, 0, 0);
            this.tlpRoot.Controls.Add(this.pnlHero, 0, 1);
            this.tlpRoot.Controls.Add(this.pnlFilter, 0, 2);
            this.tlpRoot.Controls.Add(this.lblSupportedTitle, 0, 3);
            this.tlpRoot.Controls.Add(this.pnlSupportedList, 0, 4);
            this.tlpRoot.Controls.Add(this.lblUnsupportedTitle, 0, 5);
            this.tlpRoot.Controls.Add(this.pnlUnsupportedList, 0, 6);
            this.tlpRoot.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpRoot.Location = new System.Drawing.Point(0, 0);
            this.tlpRoot.Name = "tlpRoot";
            this.tlpRoot.Padding = new System.Windows.Forms.Padding(8);
            this.tlpRoot.RowCount = 7;
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 75F));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 140F));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 58F));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 220F));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 300F));
            this.tlpRoot.Size = new System.Drawing.Size(979, 881);
            this.tlpRoot.TabIndex = 0;
            this.tlpRoot.Tag = "background";
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.Transparent;
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblSubtitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlHeader.Location = new System.Drawing.Point(13, 13);
            this.pnlHeader.Margin = new System.Windows.Forms.Padding(5);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(953, 65);
            this.pnlHeader.TabIndex = 0;
            this.pnlHeader.Tag = "background";
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 21F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(12, 3);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(500, 38);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Tag = "primary";
            this.lblTitle.Text = "Windows";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSubtitle.Location = new System.Drawing.Point(15, 43);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(760, 25);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Tag = "muted";
            this.lblSubtitle.Text = "Windows XP\'den Windows 11\'e kadar işletim sistemlerini keşfedin.";
            // 
            // pnlHero
            // 
            this.pnlHero.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(55)))), ((int)(((byte)(112)))));
            this.pnlHero.Controls.Add(this.picHeroLogo);
            this.pnlHero.Controls.Add(this.lblHeroTitle);
            this.pnlHero.Controls.Add(this.lblHeroDescription);
            this.pnlHero.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlHero.Location = new System.Drawing.Point(13, 88);
            this.pnlHero.Margin = new System.Windows.Forms.Padding(5);
            this.pnlHero.Name = "pnlHero";
            this.pnlHero.Padding = new System.Windows.Forms.Padding(15);
            this.pnlHero.Size = new System.Drawing.Size(953, 130);
            this.pnlHero.TabIndex = 1;
            this.pnlHero.Tag = "hero";
            // 
            // picHeroLogo
            // 
            this.picHeroLogo.BackColor = System.Drawing.Color.Transparent;
            this.picHeroLogo.Image = global::UygulamaDeposu.Properties.Resources.images1;
            this.picHeroLogo.Location = new System.Drawing.Point(20, 22);
            this.picHeroLogo.Name = "picHeroLogo";
            this.picHeroLogo.Size = new System.Drawing.Size(105, 100);
            this.picHeroLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picHeroLogo.TabIndex = 0;
            this.picHeroLogo.TabStop = false;
            // 
            // lblHeroTitle
            // 
            this.lblHeroTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblHeroTitle.ForeColor = System.Drawing.Color.White;
            this.lblHeroTitle.Location = new System.Drawing.Point(145, 24);
            this.lblHeroTitle.Name = "lblHeroTitle";
            this.lblHeroTitle.Size = new System.Drawing.Size(680, 42);
            this.lblHeroTitle.TabIndex = 1;
            this.lblHeroTitle.Tag = "white";
            this.lblHeroTitle.Text = "Windows sürümlerini keşfedin";
            // 
            // lblHeroDescription
            // 
            this.lblHeroDescription.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblHeroDescription.ForeColor = System.Drawing.Color.White;
            this.lblHeroDescription.Location = new System.Drawing.Point(148, 76);
            this.lblHeroDescription.Name = "lblHeroDescription";
            this.lblHeroDescription.Size = new System.Drawing.Size(680, 48);
            this.lblHeroDescription.TabIndex = 2;
            this.lblHeroDescription.Tag = "white";
            this.lblHeroDescription.Text = "İhtiyacınız olan Windows sürümünü bulun ve indirme seçeneklerini inceleyin.";
            // 
            // pnlFilter
            // 
            this.pnlFilter.BackColor = System.Drawing.Color.White;
            this.pnlFilter.Controls.Add(this.txtSearch);
            this.pnlFilter.Controls.Add(this.cmbStatus);
            this.pnlFilter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlFilter.Location = new System.Drawing.Point(13, 228);
            this.pnlFilter.Margin = new System.Windows.Forms.Padding(5);
            this.pnlFilter.Name = "pnlFilter";
            this.pnlFilter.Padding = new System.Windows.Forms.Padding(10);
            this.pnlFilter.Size = new System.Drawing.Size(953, 48);
            this.pnlFilter.TabIndex = 2;
            this.pnlFilter.Tag = "surface";
            // 
            // txtSearch
            // 
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSearch.Location = new System.Drawing.Point(12, 13);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(390, 30);
            this.txtSearch.TabIndex = 0;
            this.txtSearch.Tag = "search";
            this.txtSearch.Text = "Windows ara...";
            // 
            // cmbStatus
            // 
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbStatus.Items.AddRange(new object[] {
            "Tüm Windows",
            "Desteklenen",
            "Desteklenmeyen"});
            this.cmbStatus.Location = new System.Drawing.Point(420, 13);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(240, 29);
            this.cmbStatus.TabIndex = 1;
            this.cmbStatus.Tag = "surfaceAlt";
            // 
            // lblSupportedTitle
            // 
            this.lblSupportedTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSupportedTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSupportedTitle.Location = new System.Drawing.Point(11, 281);
            this.lblSupportedTitle.Name = "lblSupportedTitle";
            this.lblSupportedTitle.Size = new System.Drawing.Size(957, 36);
            this.lblSupportedTitle.TabIndex = 3;
            this.lblSupportedTitle.Tag = "primary";
            this.lblSupportedTitle.Text = "●  DESTEKLENEN WINDOWS";
            this.lblSupportedTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlSupportedList
            // 
            this.pnlSupportedList.BackColor = System.Drawing.Color.White;
            this.pnlSupportedList.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlSupportedList.Controls.Add(this.flpSupported);
            this.pnlSupportedList.Controls.Add(this.lblSupportedEmpty);
            this.pnlSupportedList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSupportedList.Location = new System.Drawing.Point(13, 322);
            this.pnlSupportedList.Margin = new System.Windows.Forms.Padding(5);
            this.pnlSupportedList.Name = "pnlSupportedList";
            this.pnlSupportedList.Size = new System.Drawing.Size(953, 210);
            this.pnlSupportedList.TabIndex = 4;
            this.pnlSupportedList.Tag = "surface";
            // 
            // flpSupported
            // 
            this.flpSupported.AutoScroll = true;
            this.flpSupported.BackColor = System.Drawing.Color.White;
            this.flpSupported.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpSupported.Location = new System.Drawing.Point(0, 0);
            this.flpSupported.Name = "flpSupported";
            this.flpSupported.Padding = new System.Windows.Forms.Padding(5);
            this.flpSupported.Size = new System.Drawing.Size(951, 208);
            this.flpSupported.TabIndex = 0;
            this.flpSupported.Tag = "surface";
            // 
            // lblSupportedEmpty
            // 
            this.lblSupportedEmpty.BackColor = System.Drawing.Color.White;
            this.lblSupportedEmpty.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSupportedEmpty.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSupportedEmpty.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(130)))), ((int)(((byte)(140)))));
            this.lblSupportedEmpty.Location = new System.Drawing.Point(0, 0);
            this.lblSupportedEmpty.Name = "lblSupportedEmpty";
            this.lblSupportedEmpty.Size = new System.Drawing.Size(951, 208);
            this.lblSupportedEmpty.TabIndex = 1;
            this.lblSupportedEmpty.Tag = "muted";
            this.lblSupportedEmpty.Text = "Henüz desteklenen Windows eklenmedi.\n\nWindows sürümlerini Ayarlar bölümünden ekle" +
    "yebilirsiniz.";
            this.lblSupportedEmpty.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblUnsupportedTitle
            // 
            this.lblUnsupportedTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblUnsupportedTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblUnsupportedTitle.Location = new System.Drawing.Point(11, 537);
            this.lblUnsupportedTitle.Name = "lblUnsupportedTitle";
            this.lblUnsupportedTitle.Size = new System.Drawing.Size(957, 36);
            this.lblUnsupportedTitle.TabIndex = 5;
            this.lblUnsupportedTitle.Tag = "primary";
            this.lblUnsupportedTitle.Text = "●  DESTEKLENMEYEN WINDOWS";
            this.lblUnsupportedTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlUnsupportedList
            // 
            this.pnlUnsupportedList.BackColor = System.Drawing.Color.White;
            this.pnlUnsupportedList.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlUnsupportedList.Controls.Add(this.flpUnsupported);
            this.pnlUnsupportedList.Controls.Add(this.lblUnsupportedEmpty);
            this.pnlUnsupportedList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlUnsupportedList.Location = new System.Drawing.Point(13, 578);
            this.pnlUnsupportedList.Margin = new System.Windows.Forms.Padding(5);
            this.pnlUnsupportedList.Name = "pnlUnsupportedList";
            this.pnlUnsupportedList.Size = new System.Drawing.Size(953, 290);
            this.pnlUnsupportedList.TabIndex = 6;
            this.pnlUnsupportedList.Tag = "surface";
            // 
            // flpUnsupported
            // 
            this.flpUnsupported.AutoScroll = true;
            this.flpUnsupported.BackColor = System.Drawing.Color.White;
            this.flpUnsupported.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpUnsupported.Location = new System.Drawing.Point(0, 0);
            this.flpUnsupported.Name = "flpUnsupported";
            this.flpUnsupported.Padding = new System.Windows.Forms.Padding(5);
            this.flpUnsupported.Size = new System.Drawing.Size(951, 288);
            this.flpUnsupported.TabIndex = 0;
            this.flpUnsupported.Tag = "surface";
            // 
            // lblUnsupportedEmpty
            // 
            this.lblUnsupportedEmpty.BackColor = System.Drawing.Color.White;
            this.lblUnsupportedEmpty.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblUnsupportedEmpty.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblUnsupportedEmpty.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(130)))), ((int)(((byte)(140)))));
            this.lblUnsupportedEmpty.Location = new System.Drawing.Point(0, 0);
            this.lblUnsupportedEmpty.Name = "lblUnsupportedEmpty";
            this.lblUnsupportedEmpty.Size = new System.Drawing.Size(951, 288);
            this.lblUnsupportedEmpty.TabIndex = 1;
            this.lblUnsupportedEmpty.Tag = "muted";
            this.lblUnsupportedEmpty.Text = "Henüz desteklenmeyen Windows eklenmedi.\n\nWindows sürümlerini Ayarlar bölümünden e" +
    "kleyebilirsiniz.";
            this.lblUnsupportedEmpty.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // WindowsPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(245)))), ((int)(((byte)(250)))));
            this.Controls.Add(this.pnlScroll);
            this.Name = "WindowsPage";
            this.Size = new System.Drawing.Size(1000, 700);
            this.pnlScroll.ResumeLayout(false);
            this.pnlScroll.PerformLayout();
            this.tlpRoot.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHero.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picHeroLogo)).EndInit();
            this.pnlFilter.ResumeLayout(false);
            this.pnlFilter.PerformLayout();
            this.pnlSupportedList.ResumeLayout(false);
            this.pnlUnsupportedList.ResumeLayout(false);
            this.ResumeLayout(false);

        }
    }
}
 