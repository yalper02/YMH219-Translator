using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace YMH219_Translator
{
    public partial class Form1 : Form
    {
        private readonly CeviriServisi _ceviriServisi = new CeviriServisi();
        private CancellationTokenSource? _cts;

        public Form1()
        {
            InitializeComponent();
            DilleriYukle();
        }

        private void DilleriYukle()
        {
            string[] diller = { "tr", "en", "de", "fr", "es", "it", "ja" };

            cmbKaynakDil.Items.Clear();
            cmbHedefDil.Items.Clear();

            cmbKaynakDil.Items.AddRange(diller);
            cmbHedefDil.Items.AddRange(diller);

            cmbKaynakDil.SelectedItem = "tr";
            cmbHedefDil.SelectedItem = "en";
        }

        private async void btnCevir_Click(object? sender, EventArgs e)
        {
            string? kaynakDil = cmbKaynakDil.SelectedItem?.ToString();
            string? hedefDil = cmbHedefDil.SelectedItem?.ToString();
            string metin = txtKaynakMetin.Text;

            _cts?.Cancel();
            _cts?.Dispose();
            _cts = new CancellationTokenSource();

            btnCevir.Enabled = false;
            lblDurum.Text = "Durum: Çevriliyor...";

            try
            {
                string sonuc = await _ceviriServisi.CevirAsync(
                    metin,
                    kaynakDil ?? string.Empty,
                    hedefDil ?? string.Empty,
                    _cts.Token);

                txtCeviriSonuc.Text = sonuc;
                lblDurum.Text = "Durum: Çeviri tamamlandý.";
            }
            catch (ArgumentException ex)
            {
                lblDurum.Text = "Durum: Geçersiz giriþ.";
                MessageBox.Show(ex.Message, "Uyarý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (TimeoutException ex)
            {
                lblDurum.Text = "Durum: Zaman aþýmý.";
                MessageBox.Show(ex.Message, "Baðlantý Hatasý", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (HttpRequestException ex)
            {
                lblDurum.Text = "Durum: Að hatasý.";
                MessageBox.Show(ex.Message, "Að Baðlantý Hatasý", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                lblDurum.Text = "Durum: Hata oluþtu.";
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnCevir.Enabled = true;
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _cts?.Cancel();
            _cts?.Dispose();
            base.OnFormClosing(e);
        }

        private void textBox1_TextChanged(object? sender, EventArgs e)
        {
        }

        private void lblDurum_Click(object? sender, EventArgs e)
        {
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
        }
    }
}