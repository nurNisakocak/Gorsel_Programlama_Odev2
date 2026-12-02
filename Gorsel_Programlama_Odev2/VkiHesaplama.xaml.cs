namespace Gorsel_Programlama_Odev2;

public partial class VkiHesaplama : ContentPage
{
    public VkiHesaplama()
    {
        InitializeComponent();
        VkiGuncelle();
    }

    private void DegerDegisti(object sender, ValueChangedEventArgs e)
    {
        VkiGuncelle();
    }

    private void VkiGuncelle()
    {
        if (kaydiriciKilo == null || kaydiriciBoy == null || etiketKilo == null || etiketBoy == null)
            return;

        double kilo = Math.Round(kaydiriciKilo.Value, 1);
        double boyCm = Math.Round(kaydiriciBoy.Value, 1);

        etiketKilo.Text = $"{kilo:F1} kg";
        etiketBoy.Text = $"{boyCm:F1} cm";

        double boyMetre = boyCm / 100.0;
        double vki = kilo / (boyMetre * boyMetre);

        etiketVkiSonuc.Text = $"{vki:F2}";

        if (vki < 16)
            etiketVkiDurum.Text = "İleri Düzeyde Zayıf";
        else if (vki <= 16.99)
            etiketVkiDurum.Text = "Orta Düzeyde Zayıf";
        else if (vki <= 18.49)
            etiketVkiDurum.Text = "Hafif Düzeyde Zayıf";
        else if (vki <= 24.99)
            etiketVkiDurum.Text = "Normal Kilolu";
        else if (vki <= 29.99)
            etiketVkiDurum.Text = "Hafif Şişman / Fazla Kilolu";
        else if (vki <= 34.99)
            etiketVkiDurum.Text = "1. Derecede Obez";
        else if (vki <= 39.99)
            etiketVkiDurum.Text = "2. Derecede Obez";
        else
            etiketVkiDurum.Text = "3. Derecede Obez / Morbid Obez";
    }
}