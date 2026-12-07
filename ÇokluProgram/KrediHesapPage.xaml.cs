namespace ÇokluProgram;

public partial class KrediHesapPage : ContentPage
{
	public KrediHesapPage()
	{
		InitializeComponent();
	}

	private void KrediHesapla_Clicked(object sender, EventArgs e)
	{
		if(KrediPicker.SelectedIndex == -1)
		{
			SonucLabel.Text = "Lütfen kredi türü seçiniz.";
			return;
		}

		if(!double.TryParse(TutarEntry.Text, out double tutar) || !double.TryParse(FaizEntry.Text, out double oran) || tutar <= 0 || oran < 0)
		{
			SonucLabel.Text = "Geçerli bir tutar veya faiz değeri girin.";
			return;
		}

		double kkdf = 0;
		double bsmv = 0;

		string SecilenKredi = KrediPicker.SelectedItem.ToString();

		if(SecilenKredi == "İhtiyaç Kredisi")
		{
			kkdf = 15;
			bsmv = 10;
		}
		else if (SecilenKredi == "Konut Kredi")
		{
			kkdf = 0;
			bsmv = 0;
		}
		else if(SecilenKredi == "Taşıt Kredi")
		{
			kkdf = 15;
			bsmv = 5;
		}
		else if (SecilenKredi == "Ticari Kredi")
		{
			kkdf = 0;
			bsmv = 5;
		}

		double vade = Math.Round(SliderVade.Value);

		double brutFaiz = (oran + (oran * bsmv / 100) + (oran * kkdf / 100)) / 100;


		double taksit;

		if(brutFaiz == 0)
		{
			taksit = tutar / vade;
		}
		else
		{
			taksit = (Math.Pow(1 + brutFaiz, vade) * brutFaiz) / (Math.Pow(1 + brutFaiz, vade) - 1) * tutar;
		}

		double toplam = taksit * vade;

		SonucLabel.Text =
			$"Kredi Türü: {SecilenKredi}\n" +
            $"Aylık Taksit: {taksit:N2} TL\n" +
            $"Toplam Ödeme: {toplam:N2} TL";






    }
}