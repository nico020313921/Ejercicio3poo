using System;

class Cafetera
{
    // Atributos privados
    private double capacidadMaxima;
    private double cantidadActual;

    // Constructor
    public Cafetera(double capacidadMaxima, double cantidadActual)
    {
        if (capacidadMaxima > 0)
        {
            this.capacidadMaxima = capacidadMaxima;
        }
        else
        {
            this.capacidadMaxima = 1000;
        }

        if (cantidadActual >= 0 && cantidadActual <= this.capacidadMaxima)
        {
            this.cantidadActual = cantidadActual;
        }
        else
        {
            this.cantidadActual = 0;
        }
    }

    // Get y Set de capacidadMaxima
    public double GetCapacidadMaxima()
    {
        return capacidadMaxima;
    }

    public void SetCapacidadMaxima(double capacidadMaxima)
    {
        if (capacidadMaxima > 0)
        {
            this.capacidadMaxima = capacidadMaxima;
        }
    }

    // Get y Set de cantidadActual
    public double GetCantidadActual()
    {
        return cantidadActual;
    }

    public void SetCantidadActual(double cantidadActual)
    {
        if (cantidadActual >= 0 && cantidadActual <= capacidadMaxima)
        {
            this.cantidadActual = cantidadActual;
        }
    }

    // Método llenar cafetera
    public void LlenarCafetera()
    {
        cantidadActual = capacidadMaxima;
        Console.WriteLine("La cafetera fue llenada");
    }

    // Método servir taza
    public void ServirTaza(double cantidad)
    {
        if (cantidad <= cantidadActual)
        {
            cantidadActual -= cantidad;
            Console.WriteLine($"Se sirvieron {cantidad} ml de café");
        }
        else
        {
            Console.WriteLine("No hay suficiente café");
        }
    }

    // Método vaciar cafetera
    public void VaciarCafetera()
    {
        cantidadActual = 0;
        Console.WriteLine("La cafetera fue vaciada");
    }

    // Mostrar datos
    public void MostrarDatos()
    {
        Console.WriteLine($"Capacidad máxima: {capacidadMaxima} ml");
        Console.WriteLine($"Cantidad actual: {cantidadActual} ml");
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Instanciación de objetos
        Cafetera cafetera1 = new Cafetera(2000, 1000);
        Cafetera cafetera2 = new Cafetera(1500, 500);

        // Mostrar datos
        cafetera1.MostrarDatos();

        Console.WriteLine();

        // Llenar cafetera
        cafetera1.LlenarCafetera();
        cafetera1.MostrarDatos();

        Console.WriteLine();

        // Servir taza
        cafetera1.ServirTaza(300);
        cafetera1.MostrarDatos();

        Console.WriteLine();

        // Vaciar cafetera
        cafetera1.VaciarCafetera();
        cafetera1.MostrarDatos();
    }
}