namespace ÖzelŞifreOluşturucu
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.Pict_Logo = new System.Windows.Forms.PictureBox();
            this.Lbl_logo = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.CB_Buyukharf = new System.Windows.Forms.CheckBox();
            this.CB_Kucukharf = new System.Windows.Forms.CheckBox();
            this.CB_Sayilar = new System.Windows.Forms.CheckBox();
            this.CB_Semboller = new System.Windows.Forms.CheckBox();
            this.LBL_Sifreuzunlugu = new System.Windows.Forms.Label();
            this.TB_Sifreuzunlugu = new System.Windows.Forms.TrackBar();
            this.TXT_Sifreuzunlugu = new System.Windows.Forms.Label();
            this.BTN_Sifreolustur = new System.Windows.Forms.Button();
            this.LBL_SifreOlusturucu = new System.Windows.Forms.Label();
            this.TXT_sifre = new System.Windows.Forms.TextBox();
            this.btn_sifregoster = new System.Windows.Forms.Button();
            this.lb_gecmis = new System.Windows.Forms.ListBox();
            this.btn_tema = new System.Windows.Forms.Button();
            this.btn_temizle = new System.Windows.Forms.Button();
            this.pBar = new System.Windows.Forms.ProgressBar();
            this.label1 = new System.Windows.Forms.Label();
            this.CBX_sosyalmedya = new System.Windows.Forms.ComboBox();
            this.CBX_bankalar = new System.Windows.Forms.ComboBox();
            this.CBX_mailler = new System.Windows.Forms.ComboBox();
            this.btn_kopyala = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.Pict_Logo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.TB_Sifreuzunlugu)).BeginInit();
            this.SuspendLayout();
            // 
            // Pict_Logo
            // 
            this.Pict_Logo.Image = ((System.Drawing.Image)(resources.GetObject("Pict_Logo.Image")));
            this.Pict_Logo.Location = new System.Drawing.Point(19, 12);
            this.Pict_Logo.Name = "Pict_Logo";
            this.Pict_Logo.Size = new System.Drawing.Size(348, 66);
            this.Pict_Logo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.Pict_Logo.TabIndex = 0;
            this.Pict_Logo.TabStop = false;
            this.Pict_Logo.Click += new System.EventHandler(this.Pict_Logo_Click);
            // 
            // Lbl_logo
            // 
            this.Lbl_logo.AutoSize = true;
            this.Lbl_logo.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_logo.Location = new System.Drawing.Point(12, 471);
            this.Lbl_logo.Name = "Lbl_logo";
            this.Lbl_logo.Size = new System.Drawing.Size(130, 21);
            this.Lbl_logo.TabIndex = 1;
            this.Lbl_logo.Text = "Crowd Academy";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(665, 333);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(0, 0);
            this.button1.TabIndex = 3;
            this.button1.Text = "button1";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // CB_Buyukharf
            // 
            this.CB_Buyukharf.AutoSize = true;
            this.CB_Buyukharf.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.CB_Buyukharf.Location = new System.Drawing.Point(19, 228);
            this.CB_Buyukharf.Name = "CB_Buyukharf";
            this.CB_Buyukharf.Size = new System.Drawing.Size(103, 24);
            this.CB_Buyukharf.TabIndex = 5;
            this.CB_Buyukharf.Tag = "";
            this.CB_Buyukharf.Text = "UpperCase";
            this.CB_Buyukharf.UseVisualStyleBackColor = true;
            this.CB_Buyukharf.CheckedChanged += new System.EventHandler(this.CB_Buyukharf_CheckedChanged);
            // 
            // CB_Kucukharf
            // 
            this.CB_Kucukharf.AutoSize = true;
            this.CB_Kucukharf.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.CB_Kucukharf.Location = new System.Drawing.Point(19, 276);
            this.CB_Kucukharf.Name = "CB_Kucukharf";
            this.CB_Kucukharf.Size = new System.Drawing.Size(103, 24);
            this.CB_Kucukharf.TabIndex = 6;
            this.CB_Kucukharf.Tag = "";
            this.CB_Kucukharf.Text = "LowerCase";
            this.CB_Kucukharf.UseVisualStyleBackColor = true;
            this.CB_Kucukharf.CheckedChanged += new System.EventHandler(this.CB_Kucukharf_CheckedChanged);
            // 
            // CB_Sayilar
            // 
            this.CB_Sayilar.AutoSize = true;
            this.CB_Sayilar.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.CB_Sayilar.Location = new System.Drawing.Point(182, 234);
            this.CB_Sayilar.Name = "CB_Sayilar";
            this.CB_Sayilar.Size = new System.Drawing.Size(93, 24);
            this.CB_Sayilar.TabIndex = 7;
            this.CB_Sayilar.Tag = "";
            this.CB_Sayilar.Text = "Numbers";
            this.CB_Sayilar.UseVisualStyleBackColor = true;
            this.CB_Sayilar.CheckedChanged += new System.EventHandler(this.CB_Sayilar_CheckedChanged);
            // 
            // CB_Semboller
            // 
            this.CB_Semboller.AutoSize = true;
            this.CB_Semboller.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.CB_Semboller.Location = new System.Drawing.Point(182, 276);
            this.CB_Semboller.Name = "CB_Semboller";
            this.CB_Semboller.Size = new System.Drawing.Size(87, 24);
            this.CB_Semboller.TabIndex = 8;
            this.CB_Semboller.Tag = "";
            this.CB_Semboller.Text = "Symbols";
            this.CB_Semboller.UseVisualStyleBackColor = true;
            this.CB_Semboller.CheckedChanged += new System.EventHandler(this.CB_Semboller_CheckedChanged);
            // 
            // LBL_Sifreuzunlugu
            // 
            this.LBL_Sifreuzunlugu.AutoSize = true;
            this.LBL_Sifreuzunlugu.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.LBL_Sifreuzunlugu.Location = new System.Drawing.Point(249, 180);
            this.LBL_Sifreuzunlugu.Name = "LBL_Sifreuzunlugu";
            this.LBL_Sifreuzunlugu.Size = new System.Drawing.Size(134, 21);
            this.LBL_Sifreuzunlugu.TabIndex = 9;
            this.LBL_Sifreuzunlugu.Text = "Password length:";
            // 
            // TB_Sifreuzunlugu
            // 
            this.TB_Sifreuzunlugu.Location = new System.Drawing.Point(19, 180);
            this.TB_Sifreuzunlugu.Margin = new System.Windows.Forms.Padding(0);
            this.TB_Sifreuzunlugu.Maximum = 20;
            this.TB_Sifreuzunlugu.Name = "TB_Sifreuzunlugu";
            this.TB_Sifreuzunlugu.Size = new System.Drawing.Size(209, 45);
            this.TB_Sifreuzunlugu.TabIndex = 10;
            this.TB_Sifreuzunlugu.TickStyle = System.Windows.Forms.TickStyle.None;
            this.TB_Sifreuzunlugu.Value = 6;
            this.TB_Sifreuzunlugu.Scroll += new System.EventHandler(this.TB_Sifreuzunlugu_Scroll);
            // 
            // TXT_Sifreuzunlugu
            // 
            this.TXT_Sifreuzunlugu.AutoSize = true;
            this.TXT_Sifreuzunlugu.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.TXT_Sifreuzunlugu.Location = new System.Drawing.Point(389, 180);
            this.TXT_Sifreuzunlugu.Name = "TXT_Sifreuzunlugu";
            this.TXT_Sifreuzunlugu.Size = new System.Drawing.Size(0, 21);
            this.TXT_Sifreuzunlugu.TabIndex = 11;
            this.TXT_Sifreuzunlugu.Click += new System.EventHandler(this.TXT_Sifreuzunlugu_Click);
            // 
            // BTN_Sifreolustur
            // 
            this.BTN_Sifreolustur.BackColor = System.Drawing.Color.Transparent;
            this.BTN_Sifreolustur.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.BTN_Sifreolustur.Location = new System.Drawing.Point(19, 417);
            this.BTN_Sifreolustur.Name = "BTN_Sifreolustur";
            this.BTN_Sifreolustur.Size = new System.Drawing.Size(354, 41);
            this.BTN_Sifreolustur.TabIndex = 12;
            this.BTN_Sifreolustur.Text = "Generate Password";
            this.BTN_Sifreolustur.UseVisualStyleBackColor = false;
            this.BTN_Sifreolustur.Click += new System.EventHandler(this.BTN_Sifreolustur_Click);
            // 
            // LBL_SifreOlusturucu
            // 
            this.LBL_SifreOlusturucu.AutoSize = true;
            this.LBL_SifreOlusturucu.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.LBL_SifreOlusturucu.Location = new System.Drawing.Point(12, 81);
            this.LBL_SifreOlusturucu.Name = "LBL_SifreOlusturucu";
            this.LBL_SifreOlusturucu.Size = new System.Drawing.Size(276, 37);
            this.LBL_SifreOlusturucu.TabIndex = 13;
            this.LBL_SifreOlusturucu.Text = "Password Generator";
            // 
            // TXT_sifre
            // 
            this.TXT_sifre.Location = new System.Drawing.Point(19, 318);
            this.TXT_sifre.Name = "TXT_sifre";
            this.TXT_sifre.Size = new System.Drawing.Size(209, 30);
            this.TXT_sifre.TabIndex = 14;
            // 
            // btn_sifregoster
            // 
            this.btn_sifregoster.BackColor = System.Drawing.Color.White;
            this.btn_sifregoster.Location = new System.Drawing.Point(237, 318);
            this.btn_sifregoster.Name = "btn_sifregoster";
            this.btn_sifregoster.Size = new System.Drawing.Size(130, 30);
            this.btn_sifregoster.TabIndex = 16;
            this.btn_sifregoster.Text = "Show Password";
            this.btn_sifregoster.UseVisualStyleBackColor = false;
            this.btn_sifregoster.Click += new System.EventHandler(this.btn_sifregoster_Click);
            // 
            // lb_gecmis
            // 
            this.lb_gecmis.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lb_gecmis.FormattingEnabled = true;
            this.lb_gecmis.ItemHeight = 16;
            this.lb_gecmis.Location = new System.Drawing.Point(414, 180);
            this.lb_gecmis.Name = "lb_gecmis";
            this.lb_gecmis.Size = new System.Drawing.Size(130, 180);
            this.lb_gecmis.TabIndex = 17;
            // 
            // btn_tema
            // 
            this.btn_tema.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_tema.ForeColor = System.Drawing.Color.Red;
            this.btn_tema.Location = new System.Drawing.Point(373, 12);
            this.btn_tema.Name = "btn_tema";
            this.btn_tema.Size = new System.Drawing.Size(171, 30);
            this.btn_tema.TabIndex = 18;
            this.btn_tema.Text = "Dark Mode";
            this.btn_tema.UseVisualStyleBackColor = true;
            this.btn_tema.Click += new System.EventHandler(this.btn_tema_Click);
            // 
            // btn_temizle
            // 
            this.btn_temizle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_temizle.Location = new System.Drawing.Point(414, 417);
            this.btn_temizle.Name = "btn_temizle";
            this.btn_temizle.Size = new System.Drawing.Size(130, 41);
            this.btn_temizle.TabIndex = 19;
            this.btn_temizle.Text = "Clear";
            this.btn_temizle.UseVisualStyleBackColor = true;
            this.btn_temizle.Click += new System.EventHandler(this.btn_temizle_Click);
            // 
            // pBar
            // 
            this.pBar.Location = new System.Drawing.Point(19, 370);
            this.pBar.Name = "pBar";
            this.pBar.Size = new System.Drawing.Size(209, 23);
            this.pBar.TabIndex = 20;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(248, 370);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(121, 25);
            this.label1.TabIndex = 21;
            this.label1.Text = "STRENGHT";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // CBX_sosyalmedya
            // 
            this.CBX_sosyalmedya.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CBX_sosyalmedya.FormattingEnabled = true;
            this.CBX_sosyalmedya.Location = new System.Drawing.Point(19, 131);
            this.CBX_sosyalmedya.Name = "CBX_sosyalmedya";
            this.CBX_sosyalmedya.Size = new System.Drawing.Size(171, 33);
            this.CBX_sosyalmedya.TabIndex = 22;
            this.CBX_sosyalmedya.SelectedIndexChanged += new System.EventHandler(this.CBX_sosyalmedya_SelectedIndexChanged);
            // 
            // CBX_bankalar
            // 
            this.CBX_bankalar.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CBX_bankalar.FormattingEnabled = true;
            this.CBX_bankalar.Location = new System.Drawing.Point(196, 131);
            this.CBX_bankalar.Name = "CBX_bankalar";
            this.CBX_bankalar.Size = new System.Drawing.Size(171, 33);
            this.CBX_bankalar.TabIndex = 23;
            this.CBX_bankalar.SelectedIndexChanged += new System.EventHandler(this.CBX_bankalar_SelectedIndexChanged);
            // 
            // CBX_mailler
            // 
            this.CBX_mailler.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CBX_mailler.FormattingEnabled = true;
            this.CBX_mailler.Location = new System.Drawing.Point(373, 131);
            this.CBX_mailler.Name = "CBX_mailler";
            this.CBX_mailler.Size = new System.Drawing.Size(171, 33);
            this.CBX_mailler.TabIndex = 24;
            this.CBX_mailler.SelectedIndexChanged += new System.EventHandler(this.CBX_mailler_SelectedIndexChanged);
            // 
            // btn_kopyala
            // 
            this.btn_kopyala.Location = new System.Drawing.Point(414, 361);
            this.btn_kopyala.Name = "btn_kopyala";
            this.btn_kopyala.Size = new System.Drawing.Size(130, 32);
            this.btn_kopyala.TabIndex = 25;
            this.btn_kopyala.Text = "copy";
            this.btn_kopyala.UseVisualStyleBackColor = true;
            this.btn_kopyala.Click += new System.EventHandler(this.btn_kopyala_Click);
            // 
            // Form1
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(558, 494);
            this.Controls.Add(this.btn_kopyala);
            this.Controls.Add(this.CBX_mailler);
            this.Controls.Add(this.CBX_bankalar);
            this.Controls.Add(this.CBX_sosyalmedya);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pBar);
            this.Controls.Add(this.btn_temizle);
            this.Controls.Add(this.btn_tema);
            this.Controls.Add(this.lb_gecmis);
            this.Controls.Add(this.btn_sifregoster);
            this.Controls.Add(this.TXT_sifre);
            this.Controls.Add(this.LBL_SifreOlusturucu);
            this.Controls.Add(this.BTN_Sifreolustur);
            this.Controls.Add(this.TXT_Sifreuzunlugu);
            this.Controls.Add(this.TB_Sifreuzunlugu);
            this.Controls.Add(this.LBL_Sifreuzunlugu);
            this.Controls.Add(this.CB_Semboller);
            this.Controls.Add(this.CB_Sayilar);
            this.Controls.Add(this.CB_Kucukharf);
            this.Controls.Add(this.CB_Buyukharf);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.Lbl_logo);
            this.Controls.Add(this.Pict_Logo);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.ForeColor = System.Drawing.Color.Red;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.Pict_Logo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.TB_Sifreuzunlugu)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox Pict_Logo;
        private System.Windows.Forms.Label Lbl_logo;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.CheckBox CB_Buyukharf;
        private System.Windows.Forms.CheckBox CB_Kucukharf;
        private System.Windows.Forms.CheckBox CB_Sayilar;
        private System.Windows.Forms.CheckBox CB_Semboller;
        private System.Windows.Forms.Label LBL_Sifreuzunlugu;
        private System.Windows.Forms.TrackBar TB_Sifreuzunlugu;
        private System.Windows.Forms.Label TXT_Sifreuzunlugu;
        private System.Windows.Forms.Button BTN_Sifreolustur;
        private System.Windows.Forms.Label LBL_SifreOlusturucu;
        private System.Windows.Forms.TextBox TXT_sifre;
        private System.Windows.Forms.Button btn_sifregoster;
        private System.Windows.Forms.ListBox lb_gecmis;
        private System.Windows.Forms.Button btn_tema;
        private System.Windows.Forms.Button btn_temizle;
        private System.Windows.Forms.ProgressBar pBar;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox CBX_sosyalmedya;
        private System.Windows.Forms.ComboBox CBX_bankalar;
        private System.Windows.Forms.ComboBox CBX_mailler;
        private System.Windows.Forms.Button btn_kopyala;
    }
}

