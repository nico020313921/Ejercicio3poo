using System;

class Cuenta
{
    // Atributos privados
    private string titular;
    private double saldo;

    // Constructor
    public Cuenta(string titular, double saldo)
    {
        this.titular = titular;

        if (saldo >= 0)
        {
            this.saldo = saldo;
        }
        else
        {
            this.saldo = 0;
        }
    }

    // Getter y Setter de titular
    public string GetTitular()
    {
        return titular;
    }

    public void SetTitular(string titular)
    {
        this.titular = titular;
    }

    // Getter SOLO para saldo
    public double GetSaldo()
    {
        return saldo;
    }

    // Método depositar
    public void Depositar(double cantidad)
    {
        if (cantidad > 0)
        {
            saldo += cantidad;
            Console.WriteLine($"Se depositaron ${cantidad}");
        }
        else
        {
            Console.WriteLine("La cantidad debe ser mayor a 0");
        }
    }

    // Método retirar
    public void Retirar(double cantidad)
    {
        if (cantidad > 0)
        {
            if (cantidad <= saldo)
            {
                saldo -= cantidad;
                Console.WriteLine($"Se retiraron ${cantidad}");
            }
            else
            {
                Console.WriteLine("Saldo insuficiente");
            }
        }
        else
        {
            Console.WriteLine("La cantidad debe ser mayor a 0");
        }
    }

    // Mostrar datos
    public void MostrarDatos()
    {
        Console.WriteLine($"Titular: {titular}");
        Console.WriteLine($"Saldo: ${saldo}");
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Instanciación de objetos
        Cuenta cuenta1 = new Cuenta("Micaela", 10000);
        Cuenta cuenta2 = new Cuenta("Nicolas", 5000);

        // Mostrar datos iniciales
        cuenta1.MostrarDatos();
        Console.WriteLine();

        cuenta2.MostrarDatos();
        Console.WriteLine();

        // Operaciones
        cuenta1.Depositar(2000);
        cuenta1.Retirar(1500);

        Console.WriteLine();

        cuenta1.MostrarDatos();
    }
}