using System;

class Rectangulo
{
    // Atributos privados
    private double ancho;
    private double alto;

    // Constructor
    public Rectangulo(double ancho, double alto)
    {
        if (ancho >= 0 && alto >= 0)
        {
            this.ancho = ancho;
            this.alto = alto;
        }
        else
        {
            Console.WriteLine("Error: no se permiten valores negativos");

            this.ancho = 0;
            this.alto = 0;
        }
    }

    // Get y Set de ancho
    public double GetAncho()
    {
        return ancho;
    }

    public void SetAncho(double ancho)
    {
        if (ancho >= 0)
        {
            this.ancho = ancho;
        }
        else
        {
            Console.WriteLine("El ancho no puede ser negativo");
        }
    }

    // Get y Set de alto
    public double GetAlto()
    {
        return alto;
    }

    public void SetAlto(double alto)
    {
        if (alto >= 0)
        {
            this.alto = alto;
        }
        else
        {
            Console.WriteLine("El alto no puede ser negativo");
        }
    }

    // Método área
    public double Area()
    {
        return ancho * alto;
    }

    // Método perímetro
    public double Perimetro()
    {
        return 2 * (ancho + alto);
    }

    // Mostrar datos
    public void MostrarDatos()
    {
        Console.WriteLine($"Ancho: {ancho}");
        Console.WriteLine($"Alto: {alto}");
        Console.WriteLine($"Área: {Area()}");
        Console.WriteLine($"Perímetro: {Perimetro()}");
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Instanciación de objetos
        Rectangulo rectangulo1 = new Rectangulo(10, 5);
        Rectangulo rectangulo2 = new Rectangulo(-4, 8);

        // Mostrar datos
        rectangulo1.MostrarDatos();

        Console.WriteLine();

        rectangulo2.MostrarDatos();
    }
}