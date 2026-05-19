internal class Program
{

    public class termometro
    {
        private double celsius;
        public termometro(double celsius)
        {

            SetCelsius(celsius);

        }
        public double Getcelsius()
        {
            return celsius;
        }
        public void SetCelsius(double celsius)
        {
            if (celsius >= -273.15)
            {
                this.celsius = celsius;
            }
            else
            {
                Console.WriteLine("error: No puede ser menor al cero absoluto.");

            }
        }
        public double ObtenerFahrenheit()
        {
            return (celsius * 9 / 5) + 32;
        }
        public double ObtenerKelvin()
        {
            return celsius + 273.15;
        }
        static void Main(string[] args)
        {
            termometro t1 = new termometro(25);
            termometro t2 = new termometro(100);

            Console.WriteLine("temperatura t1 en celsius:" + t1.Getcelsius());
            Console.WriteLine("Fahrenheit: " + t1.ObtenerFahrenheit());
            Console.WriteLine("Kelvin:" + t1.ObtenerKelvin ());
            Console.WriteLine();
            Console.WriteLine("temperatura t2 en celsius" + t2.Getcelsius());
            Console.WriteLine("Fahrenheit:" + t2.ObtenerFahrenheit());
            Console.WriteLine("Kelvin :" + t2.ObtenerKelvin());


        }
    }
}