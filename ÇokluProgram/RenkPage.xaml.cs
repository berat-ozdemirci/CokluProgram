
namespace ÇokluProgram;

public partial class RenkPage : ContentPage
{
    Random rastgele = new Random();

    public RenkPage()
    {
        InitializeComponent();

        RenkGuncelle();
    }

    private void RenkSlider_ValueChanged(object sender, ValueChangedEventArgs e)
    {
        RenkGuncelle();
    }

    private void RenkGuncelle()
    {
        int kirmizi = (int)RSlider.Value;
        int yesil = (int)GSlider.Value;
        int mavi = (int)BSlider.Value;

        RLabel.Text = $"Kırmızı: {kirmizi}";
        GLabel.Text = $"Yeşil: {yesil}";
        BLabel.Text = $"Mavi: {mavi}";

        Color secilenRenk = Color.FromRgb(kirmizi, yesil, mavi);

        RenkOnizleme.Color = secilenRenk;

        HexLabel.Text = $"#{kirmizi:X2}{yesil:X2}{mavi:X2}";
    }

    private async void Kopyala_Clicked(object sender, EventArgs e)
    {
        string renk_kodu = HexLabel.Text;
        await Clipboard.SetTextAsync(renk_kodu);
        await DisplayAlert("Kopyalandı", $"{renk_kodu}", "OK");
    }

    private void RastgeleRenk_Clicked(object sender, EventArgs e)
    {
        RSlider.Value = rastgele.Next(0, 256);
        GSlider.Value = rastgele.Next(0, 256);
        BSlider.Value = rastgele.Next(0, 256);

        RenkGuncelle();
    }
}
