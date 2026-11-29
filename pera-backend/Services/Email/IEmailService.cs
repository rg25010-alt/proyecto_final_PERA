using Pera.Backend.Modelos;

namespace Pera.Backend.Services.Email;

public interface IEmailService
{
    /// <summary>
    /// Envía una notificación persistida por correo. Las excepciones se
    /// propagan al worker para que decida el estado final de la fila.
    /// </summary>
    Task EnviarAsync(Notificacione notificacion, CancellationToken cancellationToken);
}
