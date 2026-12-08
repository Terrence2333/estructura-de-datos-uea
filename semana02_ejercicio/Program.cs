using System.Globalization;

namespace Semana02Ejercicio
{
    // Program ejecuta pruebas con distintos valores de entrada para verificar
    // el encapsulamiento y el cálculo de área y perímetro en Circulo y Cuadrado.
    internal class Program
    {
        private static void Main(string[] args)
        {
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

            double[] radiosPrueba = { 3.0, 5.5, 10.0 };
            double[] ladosPrueba = { 4.0, 7.25, 12.0 };

            Console.WriteLine("=== PRUEBAS DE CIRCULO ===");
            foreach (double r in radiosPrueba)
            {
                Circulo c = new Circulo(r);
                Console.WriteLine($"Radio: {c.Radio:F2} | Area: {c.CalcularArea():F4} | Perimetro: {c.CalcularPerimetro():F4}");
            }

            Console.WriteLine("\n=== PRUEBAS DE CUADRADO ===");
            foreach (double l in ladosPrueba)
            {
                Cuadrado sq = new Cuadrado(l);
                Console.WriteLine($"Lado: {sq.Lado:F2} | Area: {sq.CalcularArea():F4} | Perimetro: {sq.CalcularPerimetro():F4}");
            }
        }
    }
}
