namespace rest
{
    partial class frmKasaIslemleri
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnAylikRapor = new System.Windows.Forms.Button();
            this.btnZrapor = new System.Windows.Forms.Button();
            this.rpvAylik = new Microsoft.Reporting.WinForms.ReportViewer();
            this.label1 = new System.Windows.Forms.Label();
            this.rpvGunluk = new Microsoft.Reporting.WinForms.ReportViewer();
            this.btnCikis = new System.Windows.Forms.Button();
            this.btnGeriDon = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnAylikRapor
            // 
            this.btnAylikRapor.BackgroundImage = global::rest.Properties.Resources.indir__3_;
            this.btnAylikRapor.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnAylikRapor.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnAylikRapor.Location = new System.Drawing.Point(38, 141);
            this.btnAylikRapor.Name = "btnAylikRapor";
            this.btnAylikRapor.Size = new System.Drawing.Size(214, 140);
            this.btnAylikRapor.TabIndex = 0;
            this.btnAylikRapor.UseVisualStyleBackColor = true;
            this.btnAylikRapor.Click += new System.EventHandler(this.btnAylikRapor_Click);
            // 
            // btnZrapor
            // 
            this.btnZrapor.BackgroundImage = global::rest.Properties.Resources.indir__44_;
            this.btnZrapor.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnZrapor.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnZrapor.Location = new System.Drawing.Point(63, 315);
            this.btnZrapor.Name = "btnZrapor";
            this.btnZrapor.Size = new System.Drawing.Size(150, 123);
            this.btnZrapor.TabIndex = 1;
            this.btnZrapor.UseVisualStyleBackColor = true;
            this.btnZrapor.Click += new System.EventHandler(this.btnZrapor_Click);
            // 
            // rpvAylik
            // 
            this.rpvAylik.Location = new System.Drawing.Point(275, 73);
            this.rpvAylik.Name = "rpvAylik";
            this.rpvAylik.ProcessingMode = Microsoft.Reporting.WinForms.ProcessingMode.Remote;
            this.rpvAylik.ServerReport.BearerToken = null;
            this.rpvAylik.ServerReport.ReportServerUrl = new System.Uri("", System.UriKind.Relative);
            this.rpvAylik.Size = new System.Drawing.Size(875, 529);
            this.rpvAylik.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Constantia", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(551, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(201, 35);
            this.label1.TabIndex = 3;
            this.label1.Text = "AYLIK REPOR";
            // 
            // rpvGunluk
            // 
            this.rpvGunluk.DocumentMapWidth = 21;
            this.rpvGunluk.Location = new System.Drawing.Point(275, 73);
            this.rpvGunluk.Name = "rpvGunluk";
            this.rpvGunluk.ServerReport.BearerToken = null;
            this.rpvGunluk.Size = new System.Drawing.Size(865, 529);
            this.rpvGunluk.TabIndex = 4;
            // 
            // btnCikis
            // 
            this.btnCikis.BackColor = System.Drawing.Color.Transparent;
            this.btnCikis.BackgroundImage = global::rest.Properties.Resources.images__4_;
            this.btnCikis.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnCikis.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCikis.Font = new System.Drawing.Font("Microsoft YaHei", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnCikis.ForeColor = System.Drawing.Color.SteelBlue;
            this.btnCikis.Location = new System.Drawing.Point(143, 513);
            this.btnCikis.Name = "btnCikis";
            this.btnCikis.Size = new System.Drawing.Size(82, 72);
            this.btnCikis.TabIndex = 31;
            this.btnCikis.UseVisualStyleBackColor = false;
            this.btnCikis.Click += new System.EventHandler(this.btnCikis_Click);
            // 
            // btnGeriDon
            // 
            this.btnGeriDon.BackColor = System.Drawing.Color.Transparent;
            this.btnGeriDon.BackgroundImage = global::rest.Properties.Resources.撤消免费图标;
            this.btnGeriDon.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnGeriDon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGeriDon.Font = new System.Drawing.Font("Microsoft YaHei", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnGeriDon.ForeColor = System.Drawing.Color.SteelBlue;
            this.btnGeriDon.Location = new System.Drawing.Point(50, 513);
            this.btnGeriDon.Name = "btnGeriDon";
            this.btnGeriDon.Size = new System.Drawing.Size(87, 72);
            this.btnGeriDon.TabIndex = 30;
            this.btnGeriDon.UseVisualStyleBackColor = false;
            this.btnGeriDon.Click += new System.EventHandler(this.btnGeriDon_Click);
            // 
            // frmKasaIslemleri
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::rest.Properties.Resources.Everything_will_be_as_it_should_be;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1260, 742);
            this.Controls.Add(this.btnCikis);
            this.Controls.Add(this.btnGeriDon);
            this.Controls.Add(this.rpvGunluk);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.rpvAylik);
            this.Controls.Add(this.btnZrapor);
            this.Controls.Add(this.btnAylikRapor);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmKasaIslemleri";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmKasaIslemleri";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmKasaIslemleri_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnAylikRapor;
        private System.Windows.Forms.Button btnZrapor;
        private Microsoft.Reporting.WinForms.ReportViewer rpvAylik;
        private System.Windows.Forms.Label label1;
        private Microsoft.Reporting.WinForms.ReportViewer rpvGunluk;
        private System.Windows.Forms.Button btnCikis;
        private System.Windows.Forms.Button btnGeriDon;
    }
}