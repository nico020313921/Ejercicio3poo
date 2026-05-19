using System;

class Estudiante
{
    // Atributos privados
    private string nombre;
    private double[] notas = new double[3];

    // Constructor
    public Estudiante(string nombre, double nota1, double nota2, double nota3)
    {
        this.nombre = nombre;

        notas[0] = nota1;
        notas[1] = nota2;
        notas[2] = nota3;
    }

    // Get y Set de nombre
    public string GetNombre()
    {
        return nombre;
    }

    public void SetNombre(string nombre)
    {
        this.nombre = nombre;
    }

    // Get de notas
    public double[] GetNotas()
    {
        return notas;
    }

    // Set de una nota específica
    public void SetNota(int posicion, double nota)
    {
        if (posicion >= 0 && posicion < 3)
        {
            if (nota >= 0 && nota <= 10)
            {
                notas[posicion] = nota;
            }
            else
            {
                Console.WriteLine("La nota debe estar entre 0 y 10");
            }
        }
        else
        {
            Console.WriteLine("Posición inválida");
        }
    }

    // Método calcular promedio
    public double CalcularPromedio()
    {
        return (notas[0] + notas[1] + notas[2]) / 3;
    }

    // Método estado final
    public string EstadoFinal()
    {
        if (CalcularPromedio() >= 6)
        {
            return "Aprobado";
        }
        else
        {
            return "Reprobado";
        }
    }

    // Mostrar datos
    public void MostrarDatos()
    {
        Console.WriteLine($"Nombre: {nombre}");
        Console.WriteLine($"Nota 1: {notas[0]}");
        Console.WriteLine($"Nota 2: {notas[1]}");
        Console.WriteLine($"Nota 3: {notas[2]}");
        Console.WriteLine($"Promedio: {CalcularPromedio():F2}");
        Console.WriteLine($"Estado: {EstadoFinal()}");
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Instanciación de objetos
        Estudiante estudiante1 = new Estudiante("Micaela", 8, 7, 9);
        Estudiante estudiante2 = new Estudiante("Nicolas", 4, 5, 6);

        // Mostrar datos
        estudiante1.MostrarDatos();

        Console.WriteLine();

        estudiante2.MostrarDatos();
    }
}