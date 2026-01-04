using System;
using System.IO;
using System.Security.Cryptography; 
using System.Text;
using System.Windows.Forms;

namespace VirusAntivirusOdevi
{
    public partial class Form1 : Form
    {
        // Antivirüsün arayacağı "Virüs İmzası" (MD5 Hash kodu)
        // "ZARARLI_KOD_X99" yazısının MD5 karşılığı budur.
        string bilinenVirusHashi = "05364a66df044062eb14238b6dc67b2d";

        public Form1()
        {
            InitializeComponent();

            prgSurec.Visible = false;
        }

        //   VİRÜS SİMÜLASYONU
        private void btnVirusYap_Click(object sender, EventArgs e)
        {
            // Masaüstünde bir klasör oluştur
            string masaustu = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            string hedefKlasor = Path.Combine(masaustu, "VirusTestKlasoru");

            if (!Directory.Exists(hedefKlasor))
            {
                Directory.CreateDirectory(hedefKlasor);
            }

            // İçine 10 tane virüslü, 5 tane temiz dosya atalım
            for (int i = 0; i < 15; i++)
            {
                string dosyaYolu = Path.Combine(hedefKlasor, $"dosya_{i}.txt");

                if (i < 10) // İlk 10 dosya virüslü olsun
                {
                    // Dosyanın içine gizli virüs kodunu yazıyoruz
                    File.WriteAllText(dosyaYolu, "ZARARLI_KOD_X99");
                }
                else // Son 5 dosya temiz olsun
                {
                    File.WriteAllText(dosyaYolu, "Bu temiz bir not defteri dosyasıdır.");
                }
            }

            MessageBox.Show("Sisteme virüs bulaştı! Masaüstünde 'VirusTestKlasoru' oluşturuldu.", "Virüs Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        //  ANTİVİRÜS TARAMASI 
        private void btnTara_Click(object sender, EventArgs e)
        {
            lstLog.Items.Clear();
            lstLog.Items.Add("Tarama başlatılıyor...");

            string taranacakYol = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "VirusTestKlasoru");

            if (!Directory.Exists(taranacakYol))
            {
                MessageBox.Show("Taranacak klasör bulunamadı! Önce virüsü bulaştır.");
                return;
            }

            string[] dosyalar = Directory.GetFiles(taranacakYol);
            prgSurec.Visible = true; 
            prgSurec.Value = 0;
            prgSurec.Maximum = dosyalar.Length;

            int silinenSayisi = 0;

            foreach (string dosya in dosyalar)
            {
                // Dosyanın parmak izini (Hash) çıkar
                string dosyaHash = HashHesapla(dosya);

                // Eğer parmak izi, bizim virüs listemizde varsa
                if (dosyaHash == bilinenVirusHashi)
                {
                    // Dosyayı sil
                    File.Delete(dosya);
                    lstLog.Items.Add($"[TEHDİT] Silindi: {Path.GetFileName(dosya)}");
                    silinenSayisi++;
                }
                else
                {
                    lstLog.Items.Add($"[TEMİZ] Güvenli: {Path.GetFileName(dosya)}");
                }

                prgSurec.Value++; // Çubuğu ilerlet
                System.Threading.Thread.Sleep(100);
            }
            prgSurec.Visible = false;

            MessageBox.Show($"Tarama Tamamlandı!\nToplam {silinenSayisi} adet virüs temizlendi.", "Güvenlik Raporu", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        
        private string HashHesapla(string dosyaYolu)
        {
            using (var md5 = MD5.Create())
            {
                using (var stream = File.OpenRead(dosyaYolu))
                {
                    var hashBytes = md5.ComputeHash(stream);
                    return BitConverter.ToString(hashBytes).Replace("-", "").ToLowerInvariant();
                }
            }
        }
    }
}