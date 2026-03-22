// Define configuraciones predefinidas (ej: desarrollo, producción)
public class ConfiguracionDirector
{
    public ConfiguracionBD ConstruirDesarrollo(IConfiguracionBDBuilder builder)
    {
        builder.SetServidor("localhost");
        builder.SetBaseDatos("BD_Desarrollo");
        builder.SetUsuario("root");
        builder.SetPassword("1234");
        builder.SetPuerto(3306);
        builder.SetTimeout(30);

        return builder.Build();
    }

    public ConfiguracionBD ConstruirProduccion(IConfiguracionBDBuilder builder)
    {
        builder.SetServidor("192.168.1.100");
        builder.SetBaseDatos("BD_Produccion");
        builder.SetUsuario("admin");
        builder.SetPassword("segura");
        builder.SetPuerto(5432);
        builder.SetTimeout(60);

        return builder.Build();
    }
}