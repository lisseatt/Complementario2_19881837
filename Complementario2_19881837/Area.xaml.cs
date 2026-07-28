namespace Complementario2_19881837;

public partial class Area : ContentPage
{
	public Area()
	{
		InitializeComponent();
	}

    private void Button_Clicked(object sender, EventArgs e)
    {
		double resultado, datoa, datob;
		datoa = Convert.ToDouble(Entrya.Text);
        datob = Convert.ToDouble(Entryb.Text);
		resultado = Math.Pow(datoa + datob, 2) / 2;
		Entryr.Text = resultado.ToString();
    }
}