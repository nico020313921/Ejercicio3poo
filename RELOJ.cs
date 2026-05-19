using System;

class Reloj
{
    // Atributos privados
    private int hora;
    private int minutos;
    private int segundos;

    // Constructor
    public Reloj(int hora, int minutos, int segundos)
    {
        // Validaciones
        if (hora >= 0 && hora <= 23)
        {
            this.hora = hora;
        }
        else
        {
            this.hora = 0;
        }

        if (minutos >= 0 && minutos <= 59)
        {
            this.minutos = minutos;
        }
        else
        {
            this.minutos = 0;
        }

        if (segundos >= 0 && segundos <= 59)
        {
            this.segundos = segundos;
        }
        else
        {
            this.segundos = 0;
        }
    }

    // Get y Set de hora
    public int GetHora()
    {
        return hora;
    }

    public void SetHora(int hora)
    {
        if (hora >= 0 && hora <= 23)
        {
            this.hora = hora;
        }
    }

    // Get y Set de minutos
    public int GetMinutos()
    {
        return minutos;
    }

    public void SetMinutos(int minutos)
    {
        if (minutos >= 0 && minutos <= 59)
        {
            this.minutos = minutos;
        }
    }

    // Get y Set de segundos
    public int GetSegundos()
    {
        return segundos;
    }

    public void SetSegundos(int segundos)
    {
        if (segundos >= 0 && segundos <= 59)
        {
            this.segundos = segundos;
        }
    }

    // Método para mostrar la hora
    public void MostrarHora()
    {
        Console.WriteLine($"{hora:D2}:{minutos:D2}:{segundos:D2}");
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Instanciación de objetos
        Reloj reloj1 = new Reloj(14, 35, 20);
        Reloj reloj2 = new Reloj(25, 80, 90); // valores inválidos

        // Mostrar horas
        reloj1.MostrarHora();
        reloj2.MostrarHora();

        // Modificando valores con setters
        reloj1.SetHora(22);
        reloj1.SetMinutos(10);
        reloj1.SetSegundos(5);

        reloj1.MostrarHora();
    }
}