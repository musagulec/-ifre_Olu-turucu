using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using System.Security.Policy;

namespace ÖzelŞifreOluşturucu 
{
    public partial class Form1 : Form

    {
        int x = 0;
        int y;
        double z;

        bool koyuMod = false;
        public Form1()
        {
            InitializeComponent();
        }
        public void lo(string secilenPlatform, string secilenBanka, string secilenMail, int sifreUzunlugu)
        {
            if (!string.IsNullOrEmpty(secilenBanka))
            {
                pBar.Value = 100;
                label1.Text = "STRONG";
                label1.ForeColor = Color.Green;
                return;
            }

            // Sosyal medya veya mail seçilmişse
            int minKarakter = 6;

            if (!string.IsNullOrEmpty(secilenPlatform))
            {
                switch (secilenPlatform)
                {
                    case "Instagram": minKarakter = 12; break;
                    case "Twitter (X)": minKarakter = 10; break;
                    case "LinkedIn": minKarakter = 6; break;
                    case "Bluesky": minKarakter = 8; break;
                    case "Reddit": minKarakter = 8; break;
                    case "Amazon": minKarakter = 9; break;
                }
            }
            else if (!string.IsNullOrEmpty(secilenMail))
            {
                switch (secilenMail)
                {
                    case "Yahoo Mail": minKarakter = 10; break;
                    case "ProtonMail": minKarakter = 8; break;
                    case "Opera Mail": minKarakter = 9; break;
                    case "Hotmail (Outlook)": minKarakter = 12; break;
                }
            }

            // Şifre uzunluğu değerlendirme
            if (sifreUzunlugu < minKarakter)
            {
                pBar.Value = 30;
                label1.Text = "Weak";
                label1.ForeColor = Color.Red;
            }
            else if (sifreUzunlugu >= minKarakter && sifreUzunlugu < 13)
            {
                pBar.Value = 50;
                label1.Text = "Weak";
                label1.ForeColor = Color.Red;
            }
            else if (sifreUzunlugu >= 13 && sifreUzunlugu <= 16)
            {
                pBar.Value = 65;
                label1.Text = "Moderate";
                label1.ForeColor = Color.Orange;
            }
            else if (sifreUzunlugu > 16)
            {
                pBar.Value = 100;
                label1.Text = "STRONG";
                label1.ForeColor = Color.Green;
            }
        }

        private void BTN_Sifreolustur_Click(object sender, EventArgs e)
        {

            string secilenPlatform = CBX_sosyalmedya.SelectedItem as string;
            string secilenBanka = CBX_bankalar.SelectedItem as string;
            string secilenMail = CBX_mailler.SelectedItem as string;

            // Kurallar
            int minKarakter = 6;
            bool buyukZorunlu = false;
            bool sembolZorunlu = false;
            bool sadeceSayi = false;

            if (secilenPlatform != null)
            {
                switch (secilenPlatform)
                {
                    case "Instagram": minKarakter = 12; buyukZorunlu = true; break;
                    case "Twitter (X)": minKarakter = 10; break;
                    case "LinkedIn": minKarakter = 6; break;
                    case "Bluesky": minKarakter = 8; break;
                    case "Reddit": minKarakter = 8; buyukZorunlu = true; sembolZorunlu = true; break;
                    case "Amazon": minKarakter = 9; break;
                }
            }
            else if (secilenBanka != null)
            {
                minKarakter = 6;
                sadeceSayi = true;
            }
            else if (secilenMail != null)
            {
                switch (secilenMail)
                {
                    case "Yahoo Mail": minKarakter = 10; buyukZorunlu = true; sembolZorunlu = true; break;
                    case "ProtonMail": minKarakter = 8; buyukZorunlu = true; break;
                    case "Opera Mail": minKarakter = 9; break;
                    case "Hotmail (Outlook)": minKarakter = 12; buyukZorunlu = true; break;
                }
            }
            else if (CB_Kucukharf.Checked || CB_Buyukharf.Checked || CB_Sayilar.Checked || CB_Semboller.Checked)
            {
                // Kullanıcı combobox seçmemiş ama checkboxlardan karakter havuzu seçmişse
                // Bu durumda karakter havuzu zaten aşağıda oluşturuluyor.
            }
            else
            {
                MessageBox.Show("Lütfen bir platform, banka veya mail seçin!", "HATA", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Uzunluk kontrolü
            if (TB_Sifreuzunlugu.Value < minKarakter)
            {
                MessageBox.Show($"Seçilen öğe için minimum karakter sayısı: {minKarakter}", "UYARI", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            TXT_sifre.Text = string.Empty;
            Random rnd = new Random();

           
            string buyukharfhavuz = "QWERTYUIOPASDFGHJKLZXCVBNM";
            string kucukharfhavuz = "qwertyuiopasdfghjklzxcvbnm";
            string sayilarhavuz = "0123456789";
            string sembollerhavuz = "/<>!~#$^*()_-";
            string sifre = "";


            string sifreHavuzu = "";
            if (sadeceSayi)
            {
                sifreHavuzu = sayilarhavuz;
            }



            if (sadeceSayi)
            {
                sifreHavuzu = sayilarhavuz;
            }
            else if (secilenPlatform == null && secilenBanka == null && secilenMail == null)
            {
                // Checkbox'lara göre belirle
                if (CB_Kucukharf.Checked) sifreHavuzu += kucukharfhavuz;
                if (CB_Sayilar.Checked) sifreHavuzu += sayilarhavuz;
                if (CB_Buyukharf.Checked) sifreHavuzu += buyukharfhavuz;
                if (CB_Semboller.Checked) sifreHavuzu += sembollerhavuz;

                if (sifreHavuzu == "")
                {
                    MessageBox.Show("Lütfen en az bir karakter türü seçin!", "UYARI", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }


            else
            {
                sifreHavuzu = kucukharfhavuz + sayilarhavuz;
                if (buyukZorunlu) sifreHavuzu += buyukharfhavuz;
                if (sembolZorunlu) sifreHavuzu += sembollerhavuz;
            }
           
            TXT_sifre.Text = "";
            for (int i = 0; i < TB_Sifreuzunlugu.Value; i++)
            {
                TXT_sifre.Text += sifreHavuzu[rnd.Next(sifreHavuzu.Length)];
            }

            string olusanSifre = TXT_sifre.Text;

            // Zorunlu karakter kontrolleri
            if (buyukZorunlu && !Regex.IsMatch(olusanSifre, "[A-Z]"))
            {
                MessageBox.Show("Şifre en az 1 büyük harf içermelidir!", "UYARI", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (sembolZorunlu && !Regex.IsMatch(olusanSifre, @"[\/<>!~#$^*()_-]"))
            {
                MessageBox.Show("Şifre en az 1 sembol içermelidir!", "UYARI", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Geçmişe ekle
            SifreGecmiseEkle(TXT_sifre.Text);
            // Şifre gücü hesapla
            if (secilenPlatform != null || secilenBanka != null || secilenMail != null)
            {
                lo(secilenPlatform, secilenBanka, secilenMail, (int)TB_Sifreuzunlugu.Value);
            }
        }


        private void TB_Sifreuzunlugu_Scroll(object sender, EventArgs e)
        {
            TXT_Sifreuzunlugu.Text = TB_Sifreuzunlugu.Value.ToString();
            y = Convert.ToInt32(TB_Sifreuzunlugu.Value);

            string secilenPlatform = CBX_sosyalmedya.SelectedItem as string;
            string secilenBanka = CBX_bankalar.SelectedItem as string;
            string secilenMail = CBX_mailler.SelectedItem as string;

            lo(secilenPlatform, secilenBanka, secilenMail, y);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            {
                TXT_sifre.PasswordChar = '*';
            }

            // ComboBox'lara elemanları ekle
            CBX_sosyalmedya.Items.AddRange(new string[] {
        "Instagram", "Twitter (X)", "LinkedIn", "Bluesky", "Reddit", "Amazon"
    });

            CBX_bankalar.Items.AddRange(new string[] {
        "Akbank", "Garanti BBVA", "Ziraat Bankası", "QNB Finansbank"
    });

            CBX_mailler.Items.AddRange(new string[] {
        "Yahoo Mail", "ProtonMail", "Opera Mail", "Hotmail (Outlook)"
    });



           
           CB_Buyukharf.Visible = true;
           CB_Kucukharf.Visible = true;
           CB_Sayilar.Visible = true;
           CB_Semboller.Visible = true;


        }

        private void btn_sifregoster_Click(object sender, EventArgs e)
        {
            if (TXT_sifre.PasswordChar == '*')
            {
                TXT_sifre.PasswordChar = '\0';
                btn_sifregoster.Text = "Hide password";
            }
            else
            {
                TXT_sifre.PasswordChar = '*';
                btn_sifregoster.Text = "Show Password";
            }
        }

       
        private void SifreGecmiseEkle(string sifre)
        {
            if (lb_gecmis.Items.Count >= 10)
            {
                lb_gecmis.Items.RemoveAt(lb_gecmis.Items.Count - 1); 
            }

            lb_gecmis.Items.Insert(0, sifre); 
        }

        private void TemaDegistir()
        {
            if (!koyuMod)
            {
                this.BackColor = Color.FromArgb(40, 55, 75); // Arka plan

                Color yazirenk = Color.FromArgb(255, 245, 170);         // Soluk sarı
                Color kutuArkaPlan = Color.FromArgb(60, 75, 95);        // TextBox, ComboBox, ListBox
                Color butonArkaPlan = Color.FromArgb(80, 100, 120);     // Butonlar için
                Color butonYaziRenk = Color.FromArgb(255, 245, 170);    // Buton yazı rengi

                foreach (Control c in this.Controls)
                {
                    c.ForeColor = yazirenk;

                    if (c is TextBox || c is ComboBox || c is ListBox || c is TrackBar)
                        c.BackColor = kutuArkaPlan;

                    if (c is Button btn)
                    {
                        btn.BackColor = butonArkaPlan;
                        btn.ForeColor = butonYaziRenk;
                        btn.FlatStyle = FlatStyle.Flat;
                        btn.FlatAppearance.BorderColor = Color.FromArgb(100, 120, 140);
                        btn.FlatAppearance.BorderSize = 1;
                    }
                }

                btn_tema.Text = "Light Mode";
                koyuMod = true;
            }
            else
            {
                this.BackColor = SystemColors.Control;

                foreach (Control c in this.Controls)
                {
                    c.ForeColor = Color.Black;

                    if (c is TextBox || c is ComboBox || c is ListBox || c is TrackBar)
                        c.BackColor = Color.White;

                    if (c is Button btn)
                    {
                        btn.BackColor = SystemColors.Control;
                        btn.ForeColor = Color.Black;
                        btn.FlatStyle = FlatStyle.Standard;
                    }
                }

                btn_tema.Text = "Dark Mode";
                koyuMod = false;
            }
        }

        private void btn_tema_Click(object sender, EventArgs e)
        {
            TemaDegistir();
        }

        private void btn_temizle_Click(object sender, EventArgs e)
        {
            lb_gecmis.Items.Clear();
        }

        private void TXT_Sifreuzunlugu_Click(object sender, EventArgs e)
        {

        }

        private void Pict_Logo_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void CB_Buyukharf_CheckedChanged(object sender, EventArgs e)
        {
           
        }

        private void CB_Kucukharf_CheckedChanged(object sender, EventArgs e)
        {
           
        }

        private void CB_Sayilar_CheckedChanged(object sender, EventArgs e)
        {
           
        }

        private void CB_Semboller_CheckedChanged(object sender, EventArgs e)
        {
           
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void CBX_sosyalmedya_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (CBX_sosyalmedya.SelectedIndex != -1)
            {
                CBX_bankalar.SelectedIndex = -1;
                CBX_mailler.SelectedIndex = -1;
            }
        }

        private void CBX_bankalar_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (CBX_bankalar.SelectedIndex != -1)
            {
                CBX_sosyalmedya.SelectedIndex = -1;
                CBX_mailler.SelectedIndex = -1;
            }
        }

        private void CBX_mailler_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (CBX_mailler.SelectedIndex != -1)
            {
                CBX_sosyalmedya.SelectedIndex = -1;
                CBX_bankalar.SelectedIndex = -1;
            }
        }

        private void btn_kopyala_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(TXT_sifre.Text))
            {
                Clipboard.SetText(TXT_sifre.Text);
                MessageBox.Show("Şifre kopyalandı!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Kopyalanacak bir şifre yok!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
  }
