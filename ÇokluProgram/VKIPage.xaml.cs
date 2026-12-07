namespace ÇokluProgram;

public partial class VKIPage : ContentPage
{
	public VKIPage()
	{
		InitializeComponent();

        BoyS.ValueChanged += SliderDinamik;
        KiloS.ValueChanged += SliderDinamik;

        VKIHesapla();
    }

    private void SliderDinamik(object sender, ValueChangedEventArgs e)
    {
        BoyL.Text = $"Boy: {BoyS.Value:F0} cm";
        KiloL.Text = $"Kilo: {KiloS.Value:F0} kg";
        
        VKIHesapla();
    }

    private void VKIHesapla()
    {
        double boy = BoyS.Value / 100;
        double kilo = KiloS.Value;

        double vki = kilo / (boy * boy);

        string durum;

        if (vki < 16)
            durum = "İleri Düzey Zayıf";
        else if (16 < vki && vki < 16.99)
            durum = "Orta Düzeyde Zayıf";
        else if (17 < vki && vki < 18.49)
            durum = "Hafif Düzeyde Zayıf";
        else if (18.50 < vki && vki < 24.9)
            durum = "Normal Kilolu";
        else if (25 < vki && vki < 29.99)
            durum = "Fazla Kilolu";
        else if (30 < vki && vki < 34.99)
            durum = "1. Derece Obez";
        else if (35 < vki && vki < 39.99)
            durum = "2. Derece Obez";
        else
            durum = "3. Derece Obez";

        SonucL.Text = $"VKİ: {vki:F2} - {durum}";
    }
}