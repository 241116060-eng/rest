namespace rest
{
    partial class frmRaporlar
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.dtBaslangic = new System.Windows.Forms.DateTimePicker();
            this.dtBitis = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.grpMenuBaslik = new System.Windows.Forms.GroupBox();
            this.btnMakarna = new System.Windows.Forms.Button();
            this.btnAraSicak = new System.Windows.Forms.Button();
            this.btnFastFood = new System.Windows.Forms.Button();
            this.btnCorba = new System.Windows.Forms.Button();
            this.btnSalata = new System.Windows.Forms.Button();
            this.btnTatlilar = new System.Windows.Forms.Button();
            this.BtnIcecekler = new System.Windows.Forms.Button();
            this.btnAnaYemekler = new System.Windows.Forms.Button();
            this.gbİstatistik = new System.Windows.Forms.GroupBox();
            this.lvİstatistik = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.chRapor = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.btnCikis = new System.Windows.Forms.Button();
            this.btnGeriDon = new System.Windows.Forms.Button();
            this.btnZraporu = new System.Windows.Forms.Button();
            this.grpMenuBaslik.SuspendLayout();
            this.gbİstatistik.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chRapor)).BeginInit();
            this.SuspendLayout();
            // 
            // dtBaslangic
            // 
            this.dtBaslangic.CalendarFont = new System.Drawing.Font("Arial", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.dtBaslangic.CalendarForeColor = System.Drawing.Color.Transparent;
            this.dtBaslangic.CalendarMonthBackground = System.Drawing.Color.Transparent;
            this.dtBaslangic.CalendarTitleBackColor = System.Drawing.Color.Transparent;
            this.dtBaslangic.CalendarTitleForeColor = System.Drawing.Color.Transparent;
            this.dtBaslangic.CalendarTrailingForeColor = System.Drawing.Color.Transparent;
            this.dtBaslangic.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.dtBaslangic.Location = new System.Drawing.Point(731, 15);
            this.dtBaslangic.Margin = new System.Windows.Forms.Padding(6);
            this.dtBaslangic.Name = "dtBaslangic";
            this.dtBaslangic.Size = new System.Drawing.Size(377, 38);
            this.dtBaslangic.TabIndex = 0;
            // 
            // dtBitis
            // 
            this.dtBitis.CalendarFont = new System.Drawing.Font("Arial", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.dtBitis.CalendarForeColor = System.Drawing.Color.Transparent;
            this.dtBitis.CalendarMonthBackground = System.Drawing.Color.Transparent;
            this.dtBitis.CalendarTitleBackColor = System.Drawing.Color.Transparent;
            this.dtBitis.CalendarTitleForeColor = System.Drawing.Color.Transparent;
            this.dtBitis.CalendarTrailingForeColor = System.Drawing.Color.Transparent;
            this.dtBitis.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.dtBitis.Location = new System.Drawing.Point(731, 61);
            this.dtBitis.Margin = new System.Windows.Forms.Padding(6);
            this.dtBitis.Name = "dtBitis";
            this.dtBitis.Size = new System.Drawing.Size(377, 38);
            this.dtBitis.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Arial", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(494, 17);
            this.label1.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(225, 32);
            this.label1.TabIndex = 2;
            this.label1.Text = "Başlangıç Tarihi :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Arial", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(564, 63);
            this.label2.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(155, 32);
            this.label2.TabIndex = 3;
            this.label2.Text = "Bitiş Tarihi :";
            // 
            // grpMenuBaslik
            // 
            this.grpMenuBaslik.BackColor = System.Drawing.Color.Transparent;
            this.grpMenuBaslik.Controls.Add(this.btnMakarna);
            this.grpMenuBaslik.Controls.Add(this.btnAraSicak);
            this.grpMenuBaslik.Controls.Add(this.btnFastFood);
            this.grpMenuBaslik.Controls.Add(this.btnCorba);
            this.grpMenuBaslik.Controls.Add(this.btnSalata);
            this.grpMenuBaslik.Controls.Add(this.btnTatlilar);
            this.grpMenuBaslik.Controls.Add(this.BtnIcecekler);
            this.grpMenuBaslik.Controls.Add(this.btnAnaYemekler);
            this.grpMenuBaslik.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.grpMenuBaslik.ForeColor = System.Drawing.Color.White;
            this.grpMenuBaslik.Location = new System.Drawing.Point(28, 61);
            this.grpMenuBaslik.Name = "grpMenuBaslik";
            this.grpMenuBaslik.Size = new System.Drawing.Size(443, 511);
            this.grpMenuBaslik.TabIndex = 4;
            this.grpMenuBaslik.TabStop = false;
            this.grpMenuBaslik.Text = "MENÜ";
            // 
            // btnMakarna
            // 
            this.btnMakarna.BackgroundImage = global::rest.Properties.Resources.A_plate_of_spaghetti_with_marinara_sauce_and_fresh_basil__isolated_on_a_white_background;
            this.btnMakarna.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnMakarna.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMakarna.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnMakarna.Location = new System.Drawing.Point(19, 383);
            this.btnMakarna.Name = "btnMakarna";
            this.btnMakarna.Size = new System.Drawing.Size(198, 111);
            this.btnMakarna.TabIndex = 9;
            this.btnMakarna.UseVisualStyleBackColor = true;
            this.btnMakarna.Click += new System.EventHandler(this.btnMakarna_Click);
            // 
            // btnAraSicak
            // 
            this.btnAraSicak.BackgroundImage = global::rest.Properties.Resources.ab67656300005f1fe85ac7965c53a98c63b34b75;
            this.btnAraSicak.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnAraSicak.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAraSicak.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnAraSicak.Location = new System.Drawing.Point(229, 383);
            this.btnAraSicak.Name = "btnAraSicak";
            this.btnAraSicak.Size = new System.Drawing.Size(198, 111);
            this.btnAraSicak.TabIndex = 8;
            this.btnAraSicak.UseVisualStyleBackColor = true;
            this.btnAraSicak.Click += new System.EventHandler(this.btnAraSicak_Click);
            // 
            // btnFastFood
            // 
            this.btnFastFood.BackgroundImage = global::rest.Properties.Resources.images__7_1;
            this.btnFastFood.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnFastFood.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFastFood.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnFastFood.Location = new System.Drawing.Point(17, 266);
            this.btnFastFood.Name = "btnFastFood";
            this.btnFastFood.Size = new System.Drawing.Size(200, 111);
            this.btnFastFood.TabIndex = 7;
            this.btnFastFood.UseVisualStyleBackColor = true;
            this.btnFastFood.Click += new System.EventHandler(this.btnFastFood_Click);
            // 
            // btnCorba
            // 
            this.btnCorba.BackgroundImage = global::rest.Properties.Resources.indir__38_;
            this.btnCorba.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnCorba.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCorba.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnCorba.Location = new System.Drawing.Point(229, 266);
            this.btnCorba.Name = "btnCorba";
            this.btnCorba.Size = new System.Drawing.Size(198, 111);
            this.btnCorba.TabIndex = 6;
            this.btnCorba.UseVisualStyleBackColor = true;
            this.btnCorba.Click += new System.EventHandler(this.btnCorba_Click);
            // 
            // btnSalata
            // 
            this.btnSalata.BackgroundImage = global::rest.Properties.Resources.images__15_;
            this.btnSalata.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnSalata.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSalata.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnSalata.Location = new System.Drawing.Point(227, 149);
            this.btnSalata.Name = "btnSalata";
            this.btnSalata.Size = new System.Drawing.Size(200, 111);
            this.btnSalata.TabIndex = 5;
            this.btnSalata.UseVisualStyleBackColor = true;
            this.btnSalata.Click += new System.EventHandler(this.btnSalata_Click);
            // 
            // btnTatlilar
            // 
            this.btnTatlilar.BackgroundImage = global::rest.Properties.Resources.Dessert_Logo;
            this.btnTatlilar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnTatlilar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTatlilar.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnTatlilar.Location = new System.Drawing.Point(19, 149);
            this.btnTatlilar.Name = "btnTatlilar";
            this.btnTatlilar.Size = new System.Drawing.Size(198, 111);
            this.btnTatlilar.TabIndex = 4;
            this.btnTatlilar.UseVisualStyleBackColor = true;
            this.btnTatlilar.Click += new System.EventHandler(this.btnTatlilar_Click);
            // 
            // BtnIcecekler
            // 
            this.BtnIcecekler.BackgroundImage = global::rest.Properties.Resources.images__5_;
            this.BtnIcecekler.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.BtnIcecekler.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnIcecekler.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.BtnIcecekler.Location = new System.Drawing.Point(229, 32);
            this.BtnIcecekler.Name = "BtnIcecekler";
            this.BtnIcecekler.Size = new System.Drawing.Size(198, 111);
            this.BtnIcecekler.TabIndex = 3;
            this.BtnIcecekler.UseVisualStyleBackColor = true;
            this.BtnIcecekler.Click += new System.EventHandler(this.BtnIcecekler_Click);
            // 
            // btnAnaYemekler
            // 
            this.btnAnaYemekler.BackgroundImage = global::rest.Properties.Resources.images__14_;
            this.btnAnaYemekler.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnAnaYemekler.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAnaYemekler.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnAnaYemekler.Location = new System.Drawing.Point(17, 32);
            this.btnAnaYemekler.Name = "btnAnaYemekler";
            this.btnAnaYemekler.Size = new System.Drawing.Size(200, 111);
            this.btnAnaYemekler.TabIndex = 2;
            this.btnAnaYemekler.UseVisualStyleBackColor = true;
            this.btnAnaYemekler.Click += new System.EventHandler(this.btnAnaYemekler_Click);
            // 
            // gbİstatistik
            // 
            this.gbİstatistik.BackColor = System.Drawing.Color.Transparent;
            this.gbİstatistik.Controls.Add(this.lvİstatistik);
            this.gbİstatistik.Controls.Add(this.chRapor);
            this.gbİstatistik.ForeColor = System.Drawing.Color.White;
            this.gbİstatistik.Location = new System.Drawing.Point(500, 124);
            this.gbİstatistik.Name = "gbİstatistik";
            this.gbİstatistik.Size = new System.Drawing.Size(778, 598);
            this.gbİstatistik.TabIndex = 5;
            this.gbİstatistik.TabStop = false;
            // 
            // lvİstatistik
            // 
            this.lvİstatistik.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2});
            this.lvİstatistik.HideSelection = false;
            this.lvİstatistik.Location = new System.Drawing.Point(710, 23);
            this.lvİstatistik.Name = "lvİstatistik";
            this.lvİstatistik.Size = new System.Drawing.Size(10, 17);
            this.lvİstatistik.TabIndex = 1;
            this.lvİstatistik.UseCompatibleStateImageBehavior = false;
            this.lvİstatistik.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "Urun Adı";
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "Adedi";
            // 
            // chRapor
            // 
            this.chRapor.BackColor = System.Drawing.Color.Transparent;
            this.chRapor.BorderlineColor = System.Drawing.Color.Transparent;
            chartArea1.Name = "ChartArea1";
            this.chRapor.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chRapor.Legends.Add(legend1);
            this.chRapor.Location = new System.Drawing.Point(23, 46);
            this.chRapor.Name = "chRapor";
            this.chRapor.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.Berry;
            series1.ChartArea = "ChartArea1";
            series1.Label = "#VALX";
            series1.Legend = "Legend1";
            series1.Name = "Satislar";
            this.chRapor.Series.Add(series1);
            this.chRapor.Size = new System.Drawing.Size(734, 529);
            this.chRapor.TabIndex = 0;
            this.chRapor.Text = "chart1";
            // 
            // btnCikis
            // 
            this.btnCikis.BackColor = System.Drawing.Color.Transparent;
            this.btnCikis.BackgroundImage = global::rest.Properties.Resources.images__4_;
            this.btnCikis.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnCikis.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCikis.Font = new System.Drawing.Font("Microsoft YaHei", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnCikis.ForeColor = System.Drawing.Color.SteelBlue;
            this.btnCikis.Location = new System.Drawing.Point(99, 716);
            this.btnCikis.Name = "btnCikis";
            this.btnCikis.Size = new System.Drawing.Size(66, 61);
            this.btnCikis.TabIndex = 23;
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
            this.btnGeriDon.Location = new System.Drawing.Point(27, 716);
            this.btnGeriDon.Name = "btnGeriDon";
            this.btnGeriDon.Size = new System.Drawing.Size(66, 61);
            this.btnGeriDon.TabIndex = 22;
            this.btnGeriDon.UseVisualStyleBackColor = false;
            this.btnGeriDon.Click += new System.EventHandler(this.btnGeriDon_Click);
            // 
            // btnZraporu
            // 
            this.btnZraporu.BackgroundImage = global::rest.Properties.Resources.indir__4_;
            this.btnZraporu.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnZraporu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnZraporu.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnZraporu.Location = new System.Drawing.Point(255, 578);
            this.btnZraporu.Name = "btnZraporu";
            this.btnZraporu.Size = new System.Drawing.Size(216, 144);
            this.btnZraporu.TabIndex = 9;
            this.btnZraporu.UseVisualStyleBackColor = true;
            this.btnZraporu.Click += new System.EventHandler(this.btnZraporu_Click);
            // 
            // frmRaporlar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(14F, 29F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::rest.Properties.Resources.Everything_will_be_as_it_should_be;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1322, 793);
            this.Controls.Add(this.btnCikis);
            this.Controls.Add(this.btnGeriDon);
            this.Controls.Add(this.btnZraporu);
            this.Controls.Add(this.gbİstatistik);
            this.Controls.Add(this.grpMenuBaslik);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dtBitis);
            this.Controls.Add(this.dtBaslangic);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(6);
            this.Name = "frmRaporlar";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Raporlar";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.grpMenuBaslik.ResumeLayout(false);
            this.gbİstatistik.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chRapor)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DateTimePicker dtBaslangic;
        private System.Windows.Forms.DateTimePicker dtBitis;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox grpMenuBaslik;
        private System.Windows.Forms.Button btnMakarna;
        private System.Windows.Forms.Button btnAraSicak;
        private System.Windows.Forms.Button btnFastFood;
        private System.Windows.Forms.Button btnCorba;
        private System.Windows.Forms.Button btnSalata;
        private System.Windows.Forms.Button btnTatlilar;
        private System.Windows.Forms.Button BtnIcecekler;
        private System.Windows.Forms.Button btnAnaYemekler;
        private System.Windows.Forms.GroupBox gbİstatistik;
        private System.Windows.Forms.ListView lvİstatistik;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.DataVisualization.Charting.Chart chRapor;
        private System.Windows.Forms.Button btnZraporu;
        private System.Windows.Forms.Button btnCikis;
        private System.Windows.Forms.Button btnGeriDon;
    }
}