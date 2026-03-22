class Program
{
    static void Main(string[] args)
    {
        // Uso manual del Builder
        var builder = new ConfiguracionBDBuilder();

        builder.SetServidor("localhost");
        builder.SetBaseDatos("MiBD");
        builder.SetUsuario("root");
        builder.SetPassword("1234");
        builder.SetPuerto(3306);
        builder.SetTimeout(30);

        var config = builder.Build();
        config.MostrarConfiguracion();

        Console.WriteLine("\n--- Configuración usando Director ---");

        // Uso con Director
        var director = new ConfiguracionDirector();
        var configDev = director.ConstruirDesarrollo(new ConfiguracionBDBuilder());

        configDev.MostrarConfiguracion();
    }
}