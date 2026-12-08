namespace Semana02Ejercicio
{
    // La clase Circulo encapsula el tipo de dato primitivo double (radio)
    // mediante un campo privado y una propiedad pública con validación.
    public class Circulo
    {
        private double _radio;

        public double Radio
        {
            get => _radio;
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(Radio), "El radio debe ser mayor que cero.");
                }
                _radio = value;
            }
        }

        public Circulo(double radio)
        {
            Radio = radio;
        }

        // CalcularArea es una función que devuelve un valor double, se utiliza
        // para calcular el área de un círculo usando el radio encapsulado.
        public double CalcularArea()
        {
            return Math.PI * _radio * _radio;
        }

        // CalcularPerimetro es una función que devuelve un valor double, se utiliza
        // para calcular el perímetro (circunferencia) de un círculo a partir de su radio.
        public double CalcularPerimetro()
        {
            return 2 * Math.PI * _radio;
        }
    }
}