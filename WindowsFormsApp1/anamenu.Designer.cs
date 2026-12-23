namespace WindowsFormsApp1
{
    partial class anamenu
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.kategoriToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.musteribilgi = new System.Windows.Forms.ToolStripMenuItem();
            this.dsbilgi = new System.Windows.Forms.ToolStripMenuItem();
            this.toptancibilgi = new System.Windows.Forms.ToolStripMenuItem();
            this.urunbilgi = new System.Windows.Forms.ToolStripMenuItem();
            this.kategoriToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.cinsBilgisiToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.personelBilgileriToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.görevBilgisiToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.satışlarıGörüntüleToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.müşteriToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.müşteriEkleToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.müşteriSilToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.siparişleriGörüntüleToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.gelirGiderTablolarıToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.kullanıcıEkleToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.çıkışToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ödemeYapToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ödemeleriGörüntüleToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.label1 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.label2 = new System.Windows.Forms.Label();
            this.dataGridView2 = new System.Windows.Forms.DataGridView();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.SystemColors.Info;
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.kategoriToolStripMenuItem,
            this.satışlarıGörüntüleToolStripMenuItem,
            this.müşteriToolStripMenuItem,
            this.gelirGiderTablolarıToolStripMenuItem,
            this.kullanıcıEkleToolStripMenuItem,
            this.ödemeYapToolStripMenuItem,
            this.ödemeleriGörüntüleToolStripMenuItem,
            this.çıkışToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1202, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // kategoriToolStripMenuItem
            // 
            this.kategoriToolStripMenuItem.BackColor = System.Drawing.SystemColors.Info;
            this.kategoriToolStripMenuItem.DoubleClickEnabled = true;
            this.kategoriToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.musteribilgi,
            this.dsbilgi,
            this.toptancibilgi,
            this.urunbilgi,
            this.personelBilgileriToolStripMenuItem});
            this.kategoriToolStripMenuItem.ImageTransparentColor = System.Drawing.Color.White;
            this.kategoriToolStripMenuItem.Name = "kategoriToolStripMenuItem";
            this.kategoriToolStripMenuItem.Size = new System.Drawing.Size(55, 20);
            this.kategoriToolStripMenuItem.Text = "Bilgiler";
            this.kategoriToolStripMenuItem.Click += new System.EventHandler(this.kategoriToolStripMenuItem_Click);
            // 
            // musteribilgi
            // 
            this.musteribilgi.DoubleClickEnabled = true;
            this.musteribilgi.Name = "musteribilgi";
            this.musteribilgi.Size = new System.Drawing.Size(204, 22);
            this.musteribilgi.Text = "Müşteri Bilgileri";
            this.musteribilgi.Click += new System.EventHandler(this.musteribilgi_Click);
            // 
            // dsbilgi
            // 
            this.dsbilgi.DoubleClickEnabled = true;
            this.dsbilgi.Name = "dsbilgi";
            this.dsbilgi.Size = new System.Drawing.Size(204, 22);
            this.dsbilgi.Text = "Depo Sorumlusu Bilgileri";
            this.dsbilgi.Click += new System.EventHandler(this.dsbilgi_Click);
            // 
            // toptancibilgi
            // 
            this.toptancibilgi.DoubleClickEnabled = true;
            this.toptancibilgi.Name = "toptancibilgi";
            this.toptancibilgi.Size = new System.Drawing.Size(204, 22);
            this.toptancibilgi.Text = "Toptancı Bilgileri ";
            this.toptancibilgi.Click += new System.EventHandler(this.toptancibilgi_Click);
            // 
            // urunbilgi
            // 
            this.urunbilgi.DoubleClickEnabled = true;
            this.urunbilgi.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.kategoriToolStripMenuItem1,
            this.cinsBilgisiToolStripMenuItem});
            this.urunbilgi.Name = "urunbilgi";
            this.urunbilgi.Size = new System.Drawing.Size(204, 22);
            this.urunbilgi.Text = "Ürün Bilgileri";
            this.urunbilgi.Click += new System.EventHandler(this.ürünBilgileriToolStripMenuItem_Click);
            // 
            // kategoriToolStripMenuItem1
            // 
            this.kategoriToolStripMenuItem1.DoubleClickEnabled = true;
            this.kategoriToolStripMenuItem1.Name = "kategoriToolStripMenuItem1";
            this.kategoriToolStripMenuItem1.Size = new System.Drawing.Size(152, 22);
            this.kategoriToolStripMenuItem1.Text = "Kategori bilgisi";
            this.kategoriToolStripMenuItem1.Click += new System.EventHandler(this.kategoriToolStripMenuItem1_Click);
            // 
            // cinsBilgisiToolStripMenuItem
            // 
            this.cinsBilgisiToolStripMenuItem.DoubleClickEnabled = true;
            this.cinsBilgisiToolStripMenuItem.Name = "cinsBilgisiToolStripMenuItem";
            this.cinsBilgisiToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
            this.cinsBilgisiToolStripMenuItem.Text = "Cins bilgisi";
            this.cinsBilgisiToolStripMenuItem.Click += new System.EventHandler(this.cinsBilgisiToolStripMenuItem_Click);
            // 
            // personelBilgileriToolStripMenuItem
            // 
            this.personelBilgileriToolStripMenuItem.DoubleClickEnabled = true;
            this.personelBilgileriToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.görevBilgisiToolStripMenuItem});
            this.personelBilgileriToolStripMenuItem.Name = "personelBilgileriToolStripMenuItem";
            this.personelBilgileriToolStripMenuItem.Size = new System.Drawing.Size(204, 22);
            this.personelBilgileriToolStripMenuItem.Text = "Personel Bilgileri";
            this.personelBilgileriToolStripMenuItem.Click += new System.EventHandler(this.personelBilgileriToolStripMenuItem_Click);
            // 
            // görevBilgisiToolStripMenuItem
            // 
            this.görevBilgisiToolStripMenuItem.DoubleClickEnabled = true;
            this.görevBilgisiToolStripMenuItem.Name = "görevBilgisiToolStripMenuItem";
            this.görevBilgisiToolStripMenuItem.Size = new System.Drawing.Size(139, 22);
            this.görevBilgisiToolStripMenuItem.Text = "Görev Bilgisi";
            this.görevBilgisiToolStripMenuItem.Click += new System.EventHandler(this.görevBilgisiToolStripMenuItem_Click);
            // 
            // satışlarıGörüntüleToolStripMenuItem
            // 
            this.satışlarıGörüntüleToolStripMenuItem.Name = "satışlarıGörüntüleToolStripMenuItem";
            this.satışlarıGörüntüleToolStripMenuItem.Size = new System.Drawing.Size(115, 20);
            this.satışlarıGörüntüleToolStripMenuItem.Text = "Satışları Görüntüle";
            this.satışlarıGörüntüleToolStripMenuItem.Click += new System.EventHandler(this.satışlarıGörüntüleToolStripMenuItem_Click);
            // 
            // müşteriToolStripMenuItem
            // 
            this.müşteriToolStripMenuItem.DoubleClickEnabled = true;
            this.müşteriToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.müşteriEkleToolStripMenuItem,
            this.müşteriSilToolStripMenuItem,
            this.siparişleriGörüntüleToolStripMenuItem});
            this.müşteriToolStripMenuItem.Name = "müşteriToolStripMenuItem";
            this.müşteriToolStripMenuItem.Size = new System.Drawing.Size(102, 20);
            this.müşteriToolStripMenuItem.Text = "Toptancı Sipariş";
            this.müşteriToolStripMenuItem.Click += new System.EventHandler(this.müşteriToolStripMenuItem_Click);
            // 
            // müşteriEkleToolStripMenuItem
            // 
            this.müşteriEkleToolStripMenuItem.DoubleClickEnabled = true;
            this.müşteriEkleToolStripMenuItem.Name = "müşteriEkleToolStripMenuItem";
            this.müşteriEkleToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.müşteriEkleToolStripMenuItem.Text = "Sipariş Ekle";
            this.müşteriEkleToolStripMenuItem.Click += new System.EventHandler(this.müşteriEkleToolStripMenuItem_Click);
            // 
            // müşteriSilToolStripMenuItem
            // 
            this.müşteriSilToolStripMenuItem.DoubleClickEnabled = true;
            this.müşteriSilToolStripMenuItem.Name = "müşteriSilToolStripMenuItem";
            this.müşteriSilToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.müşteriSilToolStripMenuItem.Text = "Sipariş Sil";
            // 
            // siparişleriGörüntüleToolStripMenuItem
            // 
            this.siparişleriGörüntüleToolStripMenuItem.Name = "siparişleriGörüntüleToolStripMenuItem";
            this.siparişleriGörüntüleToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.siparişleriGörüntüleToolStripMenuItem.Text = "Siparişleri Görüntüle";
            // 
            // gelirGiderTablolarıToolStripMenuItem
            // 
            this.gelirGiderTablolarıToolStripMenuItem.DoubleClickEnabled = true;
            this.gelirGiderTablolarıToolStripMenuItem.Name = "gelirGiderTablolarıToolStripMenuItem";
            this.gelirGiderTablolarıToolStripMenuItem.Size = new System.Drawing.Size(120, 20);
            this.gelirGiderTablolarıToolStripMenuItem.Text = "Gelir-Gider Tablosu";
            this.gelirGiderTablolarıToolStripMenuItem.Click += new System.EventHandler(this.gelirGiderTablolarıToolStripMenuItem_Click);
            // 
            // kullanıcıEkleToolStripMenuItem
            // 
            this.kullanıcıEkleToolStripMenuItem.Name = "kullanıcıEkleToolStripMenuItem";
            this.kullanıcıEkleToolStripMenuItem.Size = new System.Drawing.Size(88, 20);
            this.kullanıcıEkleToolStripMenuItem.Text = "Kullanıcı Ekle";
            this.kullanıcıEkleToolStripMenuItem.Click += new System.EventHandler(this.kullanıcıEkleToolStripMenuItem_Click);
            // 
            // çıkışToolStripMenuItem
            // 
            this.çıkışToolStripMenuItem.Name = "çıkışToolStripMenuItem";
            this.çıkışToolStripMenuItem.Size = new System.Drawing.Size(44, 20);
            this.çıkışToolStripMenuItem.Text = "Çıkış";
            this.çıkışToolStripMenuItem.Click += new System.EventHandler(this.çıkışToolStripMenuItem_Click);
            // 
            // ödemeYapToolStripMenuItem
            // 
            this.ödemeYapToolStripMenuItem.Name = "ödemeYapToolStripMenuItem";
            this.ödemeYapToolStripMenuItem.Size = new System.Drawing.Size(80, 20);
            this.ödemeYapToolStripMenuItem.Text = "Ödeme Yap";
            this.ödemeYapToolStripMenuItem.Click += new System.EventHandler(this.ödemeYapToolStripMenuItem_Click);
            // 
            // ödemeleriGörüntüleToolStripMenuItem
            // 
            this.ödemeleriGörüntüleToolStripMenuItem.Name = "ödemeleriGörüntüleToolStripMenuItem";
            this.ödemeleriGörüntüleToolStripMenuItem.Size = new System.Drawing.Size(130, 20);
            this.ödemeleriGörüntüleToolStripMenuItem.Text = "Ödemeleri Görüntüle";
            this.ödemeleriGörüntüleToolStripMenuItem.Click += new System.EventHandler(this.ödemeleriGörüntüleToolStripMenuItem_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(-5, 78);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(169, 25);
            this.label1.TabIndex = 1;
            this.label1.Text = "GELİR TABLOSU";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.BackgroundColor = System.Drawing.SystemColors.ControlLight;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(0, 122);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.Size = new System.Drawing.Size(533, 229);
            this.dataGridView1.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(547, 78);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(172, 25);
            this.label2.TabIndex = 3;
            this.label2.Text = "GİDER TABLOSU";
            // 
            // dataGridView2
            // 
            this.dataGridView2.AllowUserToAddRows = false;
            this.dataGridView2.AllowUserToDeleteRows = false;
            this.dataGridView2.BackgroundColor = System.Drawing.SystemColors.ControlLight;
            this.dataGridView2.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.EnableWithoutHeaderText;
            this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView2.Location = new System.Drawing.Point(552, 122);
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.ReadOnly = true;
            this.dataGridView2.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dataGridView2.Size = new System.Drawing.Size(650, 229);
            this.dataGridView2.TabIndex = 4;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            this.label3.Location = new System.Drawing.Point(564, 324);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(35, 13);
            this.label3.TabIndex = 5;
            this.label3.Text = "label3";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label4.Location = new System.Drawing.Point(12, 324);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(66, 13);
            this.label4.TabIndex = 6;
            this.label4.Text = "gider toplamı";
            // 
            // anamenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.ClientSize = new System.Drawing.Size(1202, 346);
            this.ControlBox = false;
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.dataGridView2);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.menuStrip1);
            this.Name = "anamenu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Admin Paneli";
            this.Load += new System.EventHandler(this.anamenu_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem kategoriToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem musteribilgi;
        private System.Windows.Forms.ToolStripMenuItem dsbilgi;
        private System.Windows.Forms.ToolStripMenuItem müşteriToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem müşteriEkleToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem müşteriSilToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem toptancibilgi;
        private System.Windows.Forms.ToolStripMenuItem urunbilgi;
        private System.Windows.Forms.ToolStripMenuItem kategoriToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem cinsBilgisiToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem personelBilgileriToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem gelirGiderTablolarıToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem görevBilgisiToolStripMenuItem;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dataGridView2;
        private System.Windows.Forms.ToolStripMenuItem çıkışToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem satışlarıGörüntüleToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem kullanıcıEkleToolStripMenuItem;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ToolStripMenuItem ödemeYapToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem siparişleriGörüntüleToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ödemeleriGörüntüleToolStripMenuItem;
    }
}