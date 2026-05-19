using System;

class Usuario
{
    // Atributos privados
    private string nombreDeUsuario;
    private string password;
    private string email;

    // Constructor
    public Usuario(string nombreDeUsuario, string password, string email)
    {
        this.nombreDeUsuario = nombreDeUsuario;
        this.password = password;
        this.email = email;
    }

    // Get y Set de nombreDeUsuario
    public string GetNombreDeUsuario()
    {
        return nombreDeUsuario;
    }

    public void SetNombreDeUsuario(string nombreDeUsuario)
    {
        this.nombreDeUsuario = nombreDeUsuario;
    }

    // Getter de password
    public string GetPassword()
    {
        return password;
    }

    // Setter de password
    public void SetPassword(string password)
    {
        this.password = password;
    }

    // Get y Set de email
    public string GetEmail()
    {
        return email;
    }

    public void SetEmail(string email)
    {
        this.email = email;
    }

    // Método cambiar password
    public void CambiarPassword(string antigua, string nueva)
    {
        if (antigua == password)
        {
            password = nueva;
            Console.WriteLine("Contraseña actualizada correctamente");
        }
        else
        {
            Console.WriteLine("La contraseña antigua es incorrecta");
        }
    }

    // Mostrar datos
    public void MostrarDatos()
    {
        Console.WriteLine($"Usuario: {nombreDeUsuario}");
        Console.WriteLine($"Email: {email}");
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Instanciación de objetos
        Usuario usuario1 = new Usuario("micaela", "1234", "mica@gmail.com");
        Usuario usuario2 = new Usuario("nico", "abcd", "nico@gmail.com");

        // Mostrar datos
        usuario1.MostrarDatos();

        Console.WriteLine();

        // Cambiar contraseña
        usuario1.CambiarPassword("1234", "5678");

        // Intento incorrecto
        usuario1.CambiarPassword("1111", "9999");
    }
}