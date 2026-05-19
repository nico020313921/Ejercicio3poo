using System;

class Libro
{
    // Atributos privados
    private string titulo;
    private string autor;
    private string isbn;
    private int numeroPaginas;

    // Constructor
    public Libro(string titulo, string autor, string isbn, int numeroPaginas)
    {
        this.titulo = titulo;
        this.autor = autor;
        this.isbn = isbn;

        if (numeroPaginas > 0)
        {
            this.numeroPaginas = numeroPaginas;
        }
        else
        {
            this.numeroPaginas = 0;
        }
    }

    // Get y Set de titulo
    public string GetTitulo()
    {
        return titulo;
    }

    public void SetTitulo(string titulo)
    {
        this.titulo = titulo;
    }

    // Get y Set de autor
    public string GetAutor()
    {
        return autor;
    }

    public void SetAutor(string autor)
    {
        this.autor = autor;
    }

    // Get y Set de isbn
    public string GetIsbn()
    {
        return isbn;
    }

    public void SetIsbn(string isbn)
    {
        this.isbn = isbn;
    }

    // Get y Set de numeroPaginas
    public int GetNumeroPaginas()
    {
        return numeroPaginas;
    }

    public void SetNumeroPaginas(int numeroPaginas)
    {
        if (numeroPaginas > 0)
        {
            this.numeroPaginas = numeroPaginas;
        }
    }

    // Método para determinar si el libro es largo
    public void EsLargo()
    {
        if (numeroPaginas > 300)
        {
            Console.WriteLine("El libro es largo");
        }
        else
        {
            Console.WriteLine("El libro no es largo");
        }
    }

    // Mostrar datos
    public void MostrarDatos()
    {
        Console.WriteLine($"Título: {titulo}");
        Console.WriteLine($"Autor: {autor}");
        Console.WriteLine($"ISBN: {isbn}");
        Console.WriteLine($"Número de páginas: {numeroPaginas}");
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Instanciación de objetos
        Libro libro1 = new Libro("Harry Potter", "J.K. Rowling", "12345", 500);
        Libro libro2 = new Libro("El Principito", "Antoine de Saint-Exupéry", "67890", 120);

        // Mostrar datos
        libro1.MostrarDatos();
        libro1.EsLargo();

        Console.WriteLine();

        libro2.MostrarDatos();
        libro2.EsLargo();
    }
}