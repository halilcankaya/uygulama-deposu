
namespace UygulamaDeposu.Pages
{
    partial class ApplicationCard
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel pnlCard;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.Label lblInstallMethod;
        private System.Windows.Forms.Button btnAction;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlCard = new System.Windows.Forms.Panel();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.lblName = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this.lblCategory = new System.Windows.Forms.Label();
            this.lblInstallMethod = new System.Windows.Forms.Label();
            this.btnAction = new System.Windows.Forms.Button();

            this.pnlCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.SuspendLayout();

            // pnlCard
            this.pnlCard.BorderStyle =
                System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCard.Controls.Add(this.picLogo);
            this.pnlCard.Controls.Add(this.lblName);
            this.pnlCard.Controls.Add(this.lblDescription);
            this.pnlCard.Controls.Add(this.lblCategory);
            this.pnlCard.Controls.Add(this.lblInstallMethod);
            this.pnlCard.Controls.Add(this.btnAction);
            this.pnlCard.Dock =
                System.Windows.Forms.DockStyle.Fill;
            this.pnlCard.Location = new System.Drawing.Point(0, 0);
            this.pnlCard.Name = "pnlCard";
            this.pnlCard.Padding = new System.Windows.Forms.Padding(8);
            this.pnlCard.Size = new System.Drawing.Size(700, 132);
            this.pnlCard.TabIndex = 0;

            // picLogo
            this.picLogo.BackColor =
                System.Drawing.Color.WhiteSmoke;
            this.picLogo.Location = new System.Drawing.Point(16, 20);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(88, 88);
            this.picLogo.SizeMode =
                System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabIndex = 0;
            this.picLogo.TabStop = false;

            // lblName
            this.lblName.AutoEllipsis = true;
            this.lblName.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    12F,
                    System.Drawing.FontStyle.Bold
                );
            this.lblName.Location = new System.Drawing.Point(122, 13);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(310, 27);
            this.lblName.TabIndex = 1;
            this.lblName.Text = "Uygulama Adı";

            // lblDescription
            this.lblDescription.AutoEllipsis = true;
            this.lblDescription.Font =
                new System.Drawing.Font("Segoe UI", 9F);
            this.lblDescription.Location =
                new System.Drawing.Point(123, 44);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size =
                new System.Drawing.Size(390, 38);
            this.lblDescription.TabIndex = 2;
            this.lblDescription.Text = "Uygulama açıklaması";

            // lblCategory
            this.lblCategory.AutoEllipsis = true;
            this.lblCategory.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    8F,
                    System.Drawing.FontStyle.Bold
                );
            this.lblCategory.Location =
                new System.Drawing.Point(123, 91);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size =
                new System.Drawing.Size(135, 22);
            this.lblCategory.TabIndex = 3;
            this.lblCategory.Text = "Kategori";

            // lblInstallMethod
            this.lblInstallMethod.AutoEllipsis = true;
            this.lblInstallMethod.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    8F,
                    System.Drawing.FontStyle.Bold
                );
            this.lblInstallMethod.Location =
                new System.Drawing.Point(268, 91);
            this.lblInstallMethod.Name = "lblInstallMethod";
            this.lblInstallMethod.Size =
                new System.Drawing.Size(125, 22);
            this.lblInstallMethod.TabIndex = 4;
            this.lblInstallMethod.Text = "Yükleme Yöntemi";

            // btnAction
            this.btnAction.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right;
            this.btnAction.BackColor =
                System.Drawing.Color.FromArgb(112, 82, 226);
            this.btnAction.FlatAppearance.BorderSize = 0;
            this.btnAction.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;
            this.btnAction.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    9F,
                    System.Drawing.FontStyle.Bold
                );
            this.btnAction.ForeColor =
                System.Drawing.Color.White;
            this.btnAction.Location =
                new System.Drawing.Point(558, 47);
            this.btnAction.Name = "btnAction";
            this.btnAction.Size =
                new System.Drawing.Size(120, 40);
            this.btnAction.TabIndex = 5;
            this.btnAction.Text = "İndir";
            this.btnAction.UseVisualStyleBackColor = false;
            this.btnAction.Cursor =
                System.Windows.Forms.Cursors.Hand;

            // ApplicationCard
            this.AutoScaleDimensions =
                new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode =
                System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.pnlCard);
            this.Font =
                new System.Drawing.Font("Segoe UI", 9F);
            this.Margin =
                new System.Windows.Forms.Padding(5);
            this.Name = "ApplicationCard";
            this.Size = new System.Drawing.Size(700, 132);

            this.pnlCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
