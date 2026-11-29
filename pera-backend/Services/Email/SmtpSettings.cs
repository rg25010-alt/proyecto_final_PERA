using Microsoft.Extensions.Configuration;

namespace Pera.Backend.Services.Email;

/// <summary>
/// Ajustes del servidor SMTP. Los valores de appsettings.json se usan como
/// punto de partida y las variables de entorno SMTP_* tienen prioridad.
/// </summary>
public sealed class SmtpSettings
{
    public const string Seccion = "SmtpSettings";

    public bool Enabled { get; set; } = true;

    public string Host { get; set; } = "mailpit";

    public int Port { get; set; } = 1025;

    public string User { get; set; } = "";

    public string Pass { get; set; } = "";

    public string FromEmail { get; set; } = "no-reply@pera.fmo.ues.edu.sv";

    public string FromName { get; set; } = "Sistema PERA - FMO UES";

    public bool UseStartTls { get; set; }

    /// <summary>Mailpit no pide credenciales; Gmail sí.</summary>
    public bool RequiereAutenticacion =>
        !string.IsNullOrWhiteSpace(User) && !string.IsNullOrWhiteSpace(Pass);

    public static SmtpSettings Bind(IConfiguration configuracion)
    {
        ArgumentNullException.ThrowIfNull(configuracion);

        var seccion = configuracion.GetSection(Seccion);
        var ajustes = seccion.Get<SmtpSettings>() ?? new SmtpSettings();

        ajustes.Enabled = LeerBool(configuracion, "SMTP_ENABLED", ajustes.Enabled);
        ajustes.Host = LeerTexto(configuracion, "SMTP_HOST", ajustes.Host);
        ajustes.Port = LeerEntero(configuracion, "SMTP_PORT", ajustes.Port);
        ajustes.User = LeerTexto(configuracion, "SMTP_USER", ajustes.User, permitirVacio: true);
        ajustes.Pass = LeerTexto(configuracion, "SMTP_PASS", ajustes.Pass, permitirVacio: true);
        ajustes.FromEmail = LeerTexto(configuracion, "SMTP_FROM_EMAIL", ajustes.FromEmail);
        ajustes.FromName = LeerTexto(configuracion, "SMTP_FROM_NAME", ajustes.FromName);
        ajustes.UseStartTls = LeerBool(configuracion, "SMTP_USE_STARTTLS", ajustes.UseStartTls);

        return ajustes;
    }

    private static string? ObtenerVariable(IConfiguration configuracion, string nombre) =>
        configuracion[nombre] ?? Environment.GetEnvironmentVariable(nombre);

    private static string LeerTexto(
        IConfiguration configuracion,
        string nombre,
        string valorActual,
        bool permitirVacio = false)
    {
        var valor = ObtenerVariable(configuracion, nombre);
        if (valor is null)
        {
            return valorActual;
        }

        var texto = valor.Trim();
        return texto.Length == 0 && !permitirVacio ? valorActual : texto;
    }

    private static bool LeerBool(IConfiguration configuracion, string nombre, bool valorActual)
    {
        var valor = ObtenerVariable(configuracion, nombre);
        return bool.TryParse(valor, out var resultado) ? resultado : valorActual;
    }

    private static int LeerEntero(IConfiguration configuracion, string nombre, int valorActual)
    {
        var valor = ObtenerVariable(configuracion, nombre);
        return int.TryParse(valor, out var resultado) && resultado > 0 ? resultado : valorActual;
    }
}
