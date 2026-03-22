// Implementa la construcción paso a paso
public class ConfiguracionBDBuilder : IConfiguracionBDBuilder
{
    private ConfiguracionBD _config = new ConfiguracionBD();

    public void SetServidor(string servidor)
    {
        _config.Servidor = servidor;
    }

    public void SetBaseDatos(string baseDatos)
    {
        _config.BaseDatos = baseDatos;
    }

    public void SetUsuario(string usuario)
    {
        _config.Usuario = usuario;
    }

    public void SetPassword(string password)
    {
        _config.Password = password;
    }

    public void SetPuerto(int puerto)
    {
        _config.Puerto = puerto;
    }

    public void SetTimeout(int timeout)
    {
        _config.Timeout = timeout;
    }

    public ConfiguracionBD Build()
    {
        return _config;
    }
}