using System;

class CalculadoraPasos
{
    // Atributos privados
    private string nombreUsuario;
    private int metaDiaria;
    private int totalPasos;

    // Constructor
    public CalculadoraPasos(string nombreUsuario, int metaDiaria)
    {
        this.nombreUsuario = nombreUsuario;

        if (metaDiaria > 0)
        {
            this.metaDiaria = metaDiaria;
        }
        else
        {
            this.metaDiaria = 10000;
        }

        totalPasos = 0;
    }

    // Get y Set de nombreUsuario
    public string GetNombreUsuario()
    {
        return nombreUsuario;
    }

    public void SetNombreUsuario(string nombreUsuario)
    {
        this.nombreUsuario = nombreUsuario;
    }

    // Get y Set de metaDiaria
    public int GetMetaDiaria()
    {
        return metaDiaria;
    }

    public void SetMetaDiaria(int metaDiaria)
    {
        if (metaDiaria > 0)
        {
            this.metaDiaria = metaDiaria;
        }
    }

    // Getter de totalPasos
    public int GetTotalPasos()
    {
        return totalPasos;
    }

    // Método registrar pasos
    public void RegistrarPasos(int pasos)
    {
        if (pasos > 0)
        {
            totalPasos += pasos;
            Console.WriteLine($"Se registraron {pasos} pasos");
        }
        else
        {
            Console.WriteLine("Cantidad de pasos inválida");
        }
    }

    // Método objetivo cumplido
    public bool ObjetivoCumplido()
    {
        return totalPasos >= metaDiaria;
    }

    // Mostrar información
    public void MostrarDatos()
    {
        Console.WriteLine($"Usuario: {nombreUsuario}");
        Console.WriteLine($"Meta diaria: {metaDiaria}");
        Console.WriteLine($"Pasos acumulados: {totalPasos}");
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Instanciación de objetos
        CalculadoraPasos usuario1 = new CalculadoraPasos("Micaela", 8000);
        CalculadoraPasos usuario2 = new CalculadoraPasos("Nicolas", 10000);

        // Registrar pasos
        usuario1.RegistrarPasos(3000);
        usuario1.RegistrarPasos(5500);

        Console.WriteLine();

        usuario1.MostrarDatos();

        Console.WriteLine();

        // Verificar objetivo
        if (usuario1.ObjetivoCumplido())
        {
            Console.WriteLine("Objetivo diario cumplido");
        }
        else
        {
            Console.WriteLine("Objetivo diario no cumplido");
        }
    }
}
