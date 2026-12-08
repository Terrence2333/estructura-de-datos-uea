namespace Semana02Ejercicio
{
    // La clase Cuadrado encapsula el tipo de dato primitivo double (lado)
    // mediante un campo privado y una propiedad pública con validación.
    public class Cuadrado
    {
        private double _lado;

        public double Lado
        {
            get => _lado;
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(Lado), "El lado debe ser mayor que cero.");
                }
                _lado = value;
            }
        }

        public Cuadrado(double lado)
        {
            Lado = lado;
        }

        // CalcularArea es una función que devuelve un valor double, se utiliza
        // para calcular el área de un cuadrado multiplicando su lado por sí mismo.
        public double CalcularArea()
        {
            return _lado * _lado;
        }

        // CalcularPerimetro es una función que devuelve un valor double, se utiliza
        // para calcular el perímetro de un cuadrado multiplicando su lado por 4.
        public double CalcularPerimetro()
        {
            return 4 * _lado;
        }
    }
}