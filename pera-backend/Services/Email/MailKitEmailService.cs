using System.Net;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using Pera.Backend.Modelos;

namespace Pera.Backend.Services.Email;

public sealed class MailKitEmailService(SmtpSettings ajustes) : IEmailService
{
    public async Task EnviarAsync(Notificacione notificacion, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(notificacion);

        if (string.IsNullOrWhiteSpace(notificacion.CorreoDestino))
        {
            throw new InvalidOperationException("La notificación no tiene correo de destino.");
        }

        var asunto = ObtenerAsunto(notificacion.Tipo);
        var mensaje = new MimeMessage();
        mensaje.From.Add(new MailboxAddress(ajustes.FromName, ajustes.FromEmail));
        mensaje.To.Add(MailboxAddress.Parse(notificacion.CorreoDestino.Trim()));
        mensaje.Subject = asunto;

        var texto = notificacion.Mensaje.Trim();
        var cuerpo = new BodyBuilder
        {
            TextBody =
                $"Estimado/a usuario/a:\n\n{texto}\n\n" +
                "Este correo fue generado automáticamente por el Sistema PERA - FMO UES.\n",
            HtmlBody =
                "<html><body style=\"font-family:Arial,sans-serif;color:#222\">" +
                $"<h2 style=\"color:#1b3a6b\">{WebUtility.HtmlEncode(asunto)}</h2>" +
                $"<p>{WebUtility.HtmlEncode(texto)}</p>" +
                "<p style=\"color:#666;font-size:12px\">" +
                "Correo generado automáticamente por el Sistema PERA - FMO UES.</p>" +
                "</body></html>"
        };
        mensaje.Body = cuerpo.ToMessageBody();

        using var cliente = new SmtpClient();
        var opciones = ajustes.UseStartTls
            ? SecureSocketOptions.StartTls
            : SecureSocketOptions.None;

        await cliente.ConnectAsync(ajustes.Host, ajustes.Port, opciones, cancellationToken);

        // Mailpit no requiere credenciales; Gmail con App Password sí.
        if (ajustes.RequiereAutenticacion)
        {
            await cliente.AuthenticateAsync(ajustes.User, ajustes.Pass, cancellationToken);
        }

        await cliente.SendAsync(mensaje, cancellationToken);
        await cliente.DisconnectAsync(true, cancellationToken);
    }

    private static string ObtenerAsunto(string tipo) => tipo switch
    {
        "AlertaTemprana" => "[PERA] Alerta Temprana",
        "Programacion" => "[PERA] Sesión de Tutoría Programada",
        "Cambio" => "[PERA] Cambio en Sesión de Tutoría",
        "Cancelacion" => "[PERA] Sesión de Tutoría Cancelada",
        "ParticipanteAgregado" => "[PERA] Participante Agregado a Tutoría",
        "TutorAgregado" => "[PERA] Tutor Agregado a Tutoría",
        "ResultadoPERA" => "[PERA] Resultado del PERA",
        "SolicitudReprogramacion" => "[PERA] Solicitud de Reprogramación",
        _ => "[PERA] Notificación"
    };
}
