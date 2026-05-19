using System;

class Producto
{
    // Atributos privados
    private string codigo;
    private string nombre;
    private double precio;

    // Constructor
    public Producto(string codigo, string nombre, double precio)
    {
        this.codigo = codigo;
        this.nombre = nombre;

        if (precio >= 0)
        {
            this.precio = precio;
        }
        else
        {
            this.precio = 0;
        }
    }

    // Get y Set de codigo
    public string GetCodigo()
    {
        return codigo;
    }

    public void SetCodigo(string codigo)
    {
        this.codigo = codigo;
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

    // Get y Set de precio
    public double GetPrecio()
    {
        return precio;
    }

    public void SetPrecio(double precio)
    {
        if (precio >= 0)
        {
            this.precio = precio;
        }
    }

    // Método aplicar descuento
    public void AplicarDescuento(double porcentaje)
    {
        if (porcentaje > 0 && porcentaje <= 100)
        {
            double descuento = precio * porcentaje / 100;
            precio -= descuento;

            Console.WriteLine($"Se aplicó un descuento del {porcentaje}%");
        }
        else
        {
            Console.WriteLine("Porcentaje inválido");
        }
    }

    // Mostrar datos
    public void MostrarDatos()
    {
        Console.WriteLine($"Código: {codigo}");
        Console.WriteLine($"Nombre: {nombre}");
        Console.WriteLine($"Precio: ${precio}");
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Instanciación de objetos
        Producto producto1 = new Producto("P001", "Teclado", 25000);
        Producto producto2 = new Producto("P002", "Mouse", 15000);

        // Mostrar productos
        producto1.MostrarDatos();
        Console.WriteLine();

        producto2.MostrarDatos();
        Console.WriteLine();

        // Aplicar descuento
        producto1.AplicarDescuento(20);

        Console.WriteLine();

        producto1.MostrarDatos();
    }
}