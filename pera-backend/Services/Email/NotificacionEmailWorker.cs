using Microsoft.EntityFrameworkCore;
using Pera.Backend.Datos;
using Pera.Backend.Modelos;

namespace Pera.Backend.Services.Email;

/// <summary>
/// Envía por SMTP las notificaciones pendientes en lotes, sin usar el
/// DbContext ni el scope de las peticiones GraphQL.
/// </summary>
public sealed class NotificacionEmailWorker(
    IServiceScopeFactory fabricaAmbitos,
    SmtpSettings ajustes,
    ILogger<NotificacionEmailWorker> logger) : BackgroundService
{
    private static readonly TimeSpan Intervalo = TimeSpan.FromSeconds(20);
    private const int TamanoLote = 20;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!ajustes.Enabled)
        {
            logger.LogInformation(
                "Worker de correo PERA deshabilitado (SMTP_ENABLED=false).");
            return;
        }

        logger.LogInformation(
            "Worker de correo PERA iniciado: {Host}:{Puerto}, cada {Intervalo}s.",
            ajustes.Host, ajustes.Port, Intervalo.TotalSeconds);

        using var temporizador = new PeriodicTimer(Intervalo);

        try
        {
            do
            {
                try
                {
                    await ProcesarLoteAsync(stoppingToken);
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    // Un fallo de BD no debe derribar el hosted service.
                    logger.LogError(ex, "Error al procesar el lote de notificaciones por correo.");
                }
            }
            while (await temporizador.WaitForNextTickAsync(stoppingToken));
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            logger.LogInformation("Worker de correo PERA detenido.");
        }
    }

    private async Task ProcesarLoteAsync(CancellationToken cancellationToken)
    {
        await using var ambito = fabricaAmbitos.CreateAsyncScope();
        var db = ambito.ServiceProvider.GetRequiredService<PeraDbContext>();
        var correo = ambito.ServiceProvider.GetRequiredService<IEmailService>();

        var ahora = DateTime.UtcNow;
        var pendientes = await db.Notificaciones
            .Where(n => n.EstadoEnvio == "Pendiente"
                && n.CorreoDestino != null
                && n.CorreoDestino.Trim() != ""
                && (EF.Property<DateTime?>(n, "FechaProgramada") == null
                    || EF.Property<DateTime?>(n, "FechaProgramada") <= ahora))
            .OrderBy(n => n.FechaProgramada)
            .Take(TamanoLote)
            .ToListAsync(cancellationToken);

        if (pendientes.Count == 0)
        {
            return;
        }

        foreach (var notificacion in pendientes)
        {
            try
            {
                await correo.EnviarAsync(notificacion, cancellationToken);
                notificacion.EstadoEnvio = "Enviado";
                notificacion.FechaEnvio = DateTime.UtcNow;
                logger.LogInformation(
                    "Correo enviado para la notificación {IdNotificacion} a {Correo}.",
                    notificacion.IdNotificacion, notificacion.CorreoDestino);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                // Un correo fallido no detiene al worker ni afecta a GraphQL.
                notificacion.EstadoEnvio = "Error";
                notificacion.FechaEnvio = null;
                logger.LogError(ex,
                    "No se pudo enviar la notificación {IdNotificacion} a {Correo}.",
                    notificacion.IdNotificacion, notificacion.CorreoDestino);
            }
        }

        await db.SaveChangesAsync(cancellationToken);
    }
}
