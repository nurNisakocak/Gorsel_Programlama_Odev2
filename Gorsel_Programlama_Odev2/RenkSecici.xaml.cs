namespace Gorsel_Programlama_Odev2;

public partial class RenkSecici : ContentPage
{
    public RenkSecici()
    {
        InitializeComponent();

        RenkleriAyarla();
    }


    private void RenkDegisti(object sender, ValueChangedEventArgs e)
    {
        RenkleriAyarla();
    }

    private void RenkleriAyarla()
    {

        int kirmizi = (int)Math.Round(kaydiriciKirmizi.Value);
        int yesil = (int)Math.Round(kaydiriciYesil.Value);
        int mavi = (int)Math.Round(kaydiriciMavi.Value);

        etiketKirmizi.Text = kirmizi.ToString();
        etiketYesil.Text = yesil.ToString();
        etiketMavi.Text = mavi.ToString();

        anaSayfaRenk.BackgroundColor = Color.FromRgb(
            (byte)kirmizi, (byte)yesil, (byte)mavi);


        string renkKodu = "#" + kirmizi.ToString("X2")
                               + yesil.ToString("X2")
                               + mavi.ToString("X2");

        etiketHexKod.Text = renkKodu;
    }


    private async void Kopyala_Clicked(object sender, EventArgs e)
    {
        string renkKodu = etiketHexKod.Text;

        await Clipboard.SetTextAsync(renkKodu);

        await DisplayAlert("Kopyalandı", renkKodu, "Tamam");
    }

    private void Rastgele_Clicked(object sender, EventArgs e)
    {
        Random rastgele = new Random();

        kaydiriciKirmizi.Value = rastgele.Next(0, 256);
        kaydiriciYesil.Value = rastgele.Next(0, 256);
        kaydiriciMavi.Value = rastgele.Next(0, 256);
    }
}