namespace NotepadApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            menuStrip = new System.Windows.Forms.MenuStrip();
            menuDosya = new System.Windows.Forms.ToolStripMenuItem();
            menuKaydet = new System.Windows.Forms.ToolStripMenuItem();
            menuYukle = new System.Windows.Forms.ToolStripMenuItem();
            menuDisaAktar = new System.Windows.Forms.ToolStripMenuItem();
            menuCikis = new System.Windows.Forms.ToolStripMenuItem();
            menuAyirici = new System.Windows.Forms.ToolStripSeparator();
            saveFileDialog = new System.Windows.Forms.SaveFileDialog();
            lblNotlar = new System.Windows.Forms.Label();
            lstNotlar = new System.Windows.Forms.ListBox();
            btnYeni = new System.Windows.Forms.Button();
            btnSil = new System.Windows.Forms.Button();
            lblBaslik = new System.Windows.Forms.Label();
            txtBaslik = new System.Windows.Forms.TextBox();
            lblIcerik = new System.Windows.Forms.Label();
            txtIcerik = new System.Windows.Forms.TextBox();
            lblTarih = new System.Windows.Forms.Label();
            btnNotKaydet = new System.Windows.Forms.Button();
            btnDisaAktar = new System.Windows.Forms.Button();
            btnDosyaKaydet = new System.Windows.Forms.Button();
            lblDurum = new System.Windows.Forms.Label();
            menuStrip.SuspendLayout();
            SuspendLayout();
            //
            // lblNotlar
            //
            lblNotlar.AutoSize = true;
            lblNotlar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblNotlar.Location = new System.Drawing.Point(12, 34);
            lblNotlar.Name = "lblNotlar";
            lblNotlar.Text = "Notlar (0)";
            //
            // lstNotlar
            //
            lstNotlar.IntegralHeight = false;
            lstNotlar.Location = new System.Drawing.Point(12, 54);
            lstNotlar.Name = "lstNotlar";
            lstNotlar.Size = new System.Drawing.Size(260, 400);
            lstNotlar.TabIndex = 1;
            lstNotlar.SelectedIndexChanged += new System.EventHandler(lstNotlar_SelectedIndexChanged);
            //
            // btnYeni
            //
            btnYeni.Location = new System.Drawing.Point(12, 462);
            btnYeni.Name = "btnYeni";
            btnYeni.Size = new System.Drawing.Size(125, 32);
            btnYeni.TabIndex = 2;
            btnYeni.Text = "Yeni Not";
            btnYeni.UseVisualStyleBackColor = true;
            btnYeni.Click += new System.EventHandler(btnYeni_Click);
            //
            // btnSil
            //
            btnSil.Location = new System.Drawing.Point(147, 462);
            btnSil.Name = "btnSil";
            btnSil.Size = new System.Drawing.Size(125, 32);
            btnSil.TabIndex = 3;
            btnSil.Text = "Notu Sil";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += new System.EventHandler(btnSil_Click);
            //
            // lblBaslik
            //
            lblBaslik.AutoSize = true;
            lblBaslik.Location = new System.Drawing.Point(290, 34);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Text = "Başlık:";
            //
            // txtBaslik
            //
            txtBaslik.Location = new System.Drawing.Point(290, 54);
            txtBaslik.Name = "txtBaslik";
            txtBaslik.Size = new System.Drawing.Size(558, 23);
            txtBaslik.TabIndex = 5;
            //
            // lblIcerik
            //
            lblIcerik.AutoSize = true;
            lblIcerik.Location = new System.Drawing.Point(290, 86);
            lblIcerik.Name = "lblIcerik";
            lblIcerik.Text = "İçerik:";
            //
            // txtIcerik
            //
            txtIcerik.Multiline = true;
            txtIcerik.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            txtIcerik.AcceptsReturn = true;
            txtIcerik.Location = new System.Drawing.Point(290, 106);
            txtIcerik.Name = "txtIcerik";
            txtIcerik.Size = new System.Drawing.Size(558, 318);
            txtIcerik.TabIndex = 7;
            //
            // lblTarih
            //
            lblTarih.AutoSize = true;
            lblTarih.ForeColor = System.Drawing.Color.DimGray;
            lblTarih.Location = new System.Drawing.Point(290, 434);
            lblTarih.Name = "lblTarih";
            lblTarih.Text = "Oluşturma: -     Düzenleme: -";
            //
            // btnNotKaydet
            //
            btnNotKaydet.Location = new System.Drawing.Point(290, 462);
            btnNotKaydet.Name = "btnNotKaydet";
            btnNotKaydet.Size = new System.Drawing.Size(160, 32);
            btnNotKaydet.TabIndex = 9;
            btnNotKaydet.Text = "Ekle / Güncelle";
            btnNotKaydet.UseVisualStyleBackColor = true;
            btnNotKaydet.Click += new System.EventHandler(btnNotKaydet_Click);
            //
            // lblDurum
            //
            lblDurum.AutoSize = true;
            lblDurum.ForeColor = System.Drawing.Color.DarkBlue;
            lblDurum.Location = new System.Drawing.Point(12, 504);
            lblDurum.Name = "lblDurum";
            lblDurum.Text = "Hazır";
            //
            // btnDisaAktar
            //
            btnDisaAktar.Location = new System.Drawing.Point(456, 462);
            btnDisaAktar.Name = "btnDisaAktar";
            btnDisaAktar.Size = new System.Drawing.Size(180, 32);
            btnDisaAktar.TabIndex = 11;
            btnDisaAktar.Text = ".txt Olarak Dışa Aktar";
            btnDisaAktar.UseVisualStyleBackColor = true;
            btnDisaAktar.Click += new System.EventHandler(menuDisaAktar_Click);
            //
            // btnDosyaKaydet
            //
            btnDosyaKaydet.Location = new System.Drawing.Point(642, 462);
            btnDosyaKaydet.Name = "btnDosyaKaydet";
            btnDosyaKaydet.Size = new System.Drawing.Size(206, 32);
            btnDosyaKaydet.TabIndex = 12;
            btnDosyaKaydet.Text = "Dosyaya Kaydet (Ctrl+S)";
            btnDosyaKaydet.UseVisualStyleBackColor = true;
            btnDosyaKaydet.Click += new System.EventHandler(menuKaydet_Click);
            //
            // menuStrip
            //
            menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { menuDosya });
            menuStrip.Location = new System.Drawing.Point(0, 0);
            menuStrip.Name = "menuStrip";
            menuStrip.Size = new System.Drawing.Size(860, 24);
            //
            // menuDosya
            //
            menuDosya.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { menuKaydet, menuYukle, menuDisaAktar, menuAyirici, menuCikis });
            menuDosya.Name = "menuDosya";
            menuDosya.Text = "Dosya";
            //
            // menuKaydet
            //
            menuKaydet.Name = "menuKaydet";
            menuKaydet.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S;
            menuKaydet.Text = "Kaydet";
            menuKaydet.Click += new System.EventHandler(menuKaydet_Click);
            //
            // menuYukle
            //
            menuYukle.Name = "menuYukle";
            menuYukle.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.O;
            menuYukle.Text = "Dosyadan Yükle";
            menuYukle.Click += new System.EventHandler(menuYukle_Click);
            //
            // menuDisaAktar
            //
            menuDisaAktar.Name = "menuDisaAktar";
            menuDisaAktar.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.E;
            menuDisaAktar.Text = "Seçili Notu .txt Olarak Dışa Aktar";
            menuDisaAktar.Click += new System.EventHandler(menuDisaAktar_Click);
            //
            // menuCikis
            //
            menuCikis.Name = "menuCikis";
            menuCikis.Text = "Çıkış";
            menuCikis.Click += new System.EventHandler(menuCikis_Click);
            //
            // saveFileDialog
            //
            saveFileDialog.DefaultExt = "txt";
            saveFileDialog.Filter = "Metin dosyası (*.txt)|*.txt";
            saveFileDialog.Title = "Notu Dışa Aktar";
            //
            // Form1
            //
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(860, 530);
            Controls.Add(menuStrip);
            Controls.Add(lblNotlar);
            Controls.Add(lstNotlar);
            Controls.Add(btnYeni);
            Controls.Add(btnSil);
            Controls.Add(lblBaslik);
            Controls.Add(txtBaslik);
            Controls.Add(lblIcerik);
            Controls.Add(txtIcerik);
            Controls.Add(lblTarih);
            Controls.Add(btnNotKaydet);
            Controls.Add(btnDisaAktar);
            Controls.Add(btnDosyaKaydet);
            Controls.Add(lblDurum);
            MainMenuStrip = menuStrip;
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "YMH219 - Not Defteri";
            FormClosing += new System.Windows.Forms.FormClosingEventHandler(Form1_FormClosing);
            menuStrip.ResumeLayout(false);
            menuStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblNotlar;
        private System.Windows.Forms.ListBox lstNotlar;
        private System.Windows.Forms.Button btnYeni;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.TextBox txtBaslik;
        private System.Windows.Forms.Label lblIcerik;
        private System.Windows.Forms.TextBox txtIcerik;
        private System.Windows.Forms.Label lblTarih;
        private System.Windows.Forms.Button btnNotKaydet;
        private System.Windows.Forms.Button btnDisaAktar;
        private System.Windows.Forms.Button btnDosyaKaydet;
        private System.Windows.Forms.Label lblDurum;
        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStripMenuItem menuDosya;
        private System.Windows.Forms.ToolStripMenuItem menuKaydet;
        private System.Windows.Forms.ToolStripMenuItem menuYukle;
        private System.Windows.Forms.ToolStripMenuItem menuDisaAktar;
        private System.Windows.Forms.ToolStripMenuItem menuCikis;
        private System.Windows.Forms.ToolStripSeparator menuAyirici;
        private System.Windows.Forms.SaveFileDialog saveFileDialog;
    }
}