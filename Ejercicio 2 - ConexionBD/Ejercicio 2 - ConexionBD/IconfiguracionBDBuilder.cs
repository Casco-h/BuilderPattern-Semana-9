// Define los pasos para construir la configuración
public interface IConfiguracionBDBuilder
{
    void SetServidor(string servidor);
    void SetBaseDatos(string baseDatos);
    void SetUsuario(string usuario);
    void SetPassword(string password);
    void SetPuerto(int puerto);
    void SetTimeout(int timeout);

    ConfiguracionBD Build();
}