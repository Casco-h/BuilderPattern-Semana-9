// Representa la configuración final de la base de datos
public class ConfiguracionBD
{
    public string Servidor { get; set; } = "";
    public string BaseDatos { get; set; } = "";
    public string Usuario { get; set; } = "";
    public string Password { get; set; } = "";
    public int Puerto { get; set; }
    public int Timeout { get; set; }

    // Método para mostrar la configuración (opcional)
    public void MostrarConfiguracion()
    {
        Console.WriteLine("Configuración de Base de Datos:");
        Console.WriteLine($"Servidor: {Servidor}");
        Console.WriteLine($"Base de Datos: {BaseDatos}");
        Console.WriteLine($"Usuario: {Usuario}");
        Console.WriteLine($"Puerto: {Puerto}");
        Console.WriteLine($"Timeout: {Timeout}");
    }
}