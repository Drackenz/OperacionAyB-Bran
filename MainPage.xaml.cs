namespace OperacionAyB_Bran;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private void Calcular_Clicked(object sender, EventArgs e)
    {
        double a;
        double b;

        bool sePuedeA = double.TryParse(numeroA.Text, out a);
        bool sePuedeB = double.TryParse(numeroB.Text, out b);

        if (sePuedeA && sePuedeB)
        {
            double suma = a + b;
            double cuadrado = suma * suma;
            double respuesta = cuadrado / 2;

            resultado.Text = "Resultado: " + respuesta;
        }
        else
        {
            resultado.Text = "Ingrese los dos números correctamente.";
        }
    }
}