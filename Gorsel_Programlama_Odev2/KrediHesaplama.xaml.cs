using System.Globalization;

namespace Gorsel_Programlama_Odev2;

    public partial class KrediHesaplama : ContentPage
    {
        public KrediHesaplama()
        {
            InitializeComponent();
        }

        private void KaydiriciVade_ValueChanged(object sender, ValueChangedEventArgs e)
        {
            int vade = (int)kaydiriciVade.Value;

            etiketVade.Text = vade + " Ay";
        }

        private async void Hesapla_Clicked(object sender, EventArgs e)
        {

            if (krediTuruSecim.SelectedIndex == -1)
            {
                await DisplayAlert("Uyarı", "Kredi türü seçiniz.", "Tamam");
                return;
            }

            if (string.IsNullOrEmpty(girisTutar.Text) ||
                string.IsNullOrEmpty(girisFaiz.Text))
            {
                await DisplayAlert("Uyarı", "Tutar ve faiz oranını giriniz.", "Tamam");
                return;
            }

            double tutar;
            double oran;

            bool tutarDogru = double.TryParse(
                girisTutar.Text.Replace(",", "."),
                NumberStyles.Any,
                CultureInfo.InvariantCulture,
                out tutar);

            bool faizDogru = double.TryParse(
                girisFaiz.Text.Replace(",", "."),
                NumberStyles.Any,
                CultureInfo.InvariantCulture,
                out oran);

            if (tutarDogru == false || faizDogru == false)
            {
                await DisplayAlert("Hata", "Lütfen sayı giriniz.", "Tamam");
                return;
            }


            if (tutar <= 0 || oran <= 0)
            {
                await DisplayAlert("Hata", "Tutar ve faiz 0'dan büyük olmalıdır.", "Tamam");
                return;
            }

            double kkdf = 0;
            double bsmv = 0;

            string krediTuru = krediTuruSecim.SelectedItem.ToString();

            if (krediTuru == "İhtiyaç Kredisi")
            {
                kkdf = 0.15;
                bsmv = 0.10;
            }
            else if (krediTuru == "Konut Kredisi")
            {
                kkdf = 0;
                bsmv = 0;
            }
            else if (krediTuru == "Taşıt Kredisi")
            {
                kkdf = 0.15;
                bsmv = 0.05;
            }
            else if (krediTuru == "Ticari Kredi")
            {
                kkdf = 0;
                bsmv = 0.05;
            }

            int vade = (int)kaydiriciVade.Value;

            double brutFaiz = (oran + (oran * bsmv) + (oran * kkdf)) / 100;

            double ust = Math.Pow(1 + brutFaiz, vade);

            double taksit = (ust * brutFaiz) / (ust - 1) * tutar;

            double toplam = taksit * vade;

            double toplamFaiz = toplam - tutar;

            etiketTaksit.Text = "Aylık Taksit: " + taksit.ToString("F2") + " TL";

            etiketToplamOdeme.Text = "Toplam Ödeme: " + toplam.ToString("F2") + " TL";

            etiketToplamFaiz.Text = "Toplam Faiz: " + toplamFaiz.ToString("F2") + " TL";
        }
    }
