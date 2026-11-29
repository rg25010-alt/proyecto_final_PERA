using HotChocolate.Authorization;
using HotChocolate.Types;
using Microsoft.EntityFrameworkCore;
using Pera.Backend.Datos;
using Pera.Backend.Modelos;
using Pera.Backend.Seguridad;

namespace Pera.Backend.GraphQL;

[ExtendObjectType(typeof(Query))]
public sealed class NotificacionesQueries
{
    [Authorize(Roles = [Roles.Administracion, Roles.Coordinacion, Roles.Jefatura, Roles.Docente, Roles.Estudiante])]
    public async Task<List<NotificacionResumen>> GetNotificacionesAsync(
        string? tipo, string? estado, PeraDbContext db,
        [Service] UsuarioActual usuarioActual, CancellationToken ct)
    {
        var perfil = await usuarioActual.ObtenerAsync(ct);
        var consulta = db.Notificaciones.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(tipo))
        {
            var filtroTipo = tipo.Trim();
            consulta = consulta.Where(n => n.Tipo == filtroTipo);
        }
        if (!string.IsNullOrWhiteSpace(estado))
        {
            var filtroEstado = estado.Trim();
            consulta = consulta.Where(n => n.EstadoEnvio == filtroEstado);
        }

        if (perfil.Rol is Roles.Estudiante)
        {
            var carnetPropio = await AyudantesGraphQL.CarnetAsync(db, perfil, ct);

            consulta = consulta.Where(n =>
                n.CarnetEstudiante == carnetPropio &&
                n.IdUsuarioDestino == perfil.IdUsuario);
        }
        else if (perfil.Rol is Roles.Docente)
        {
            consulta = consulta.Where(n =>
                n.IdUsuarioDestino == perfil.IdUsuario);
        }
        return await consulta
            .OrderByDescending(n => n.FechaProgramada)
            .Select(n => new NotificacionResumen(
                n.IdNotificacion, n.Tipo, n.Mensaje, n.FechaProgramada,
                n.EstadoEnvio, n.CarnetEstudiante, n.IdSesion))
            .ToListAsync(ct);
    }
}

[ExtendObjectType(typeof(Mutation))]
public sealed class NotificacionesMutations
{
    [Authorize(Roles = [Roles.Administracion, Roles.Coordinacion, Roles.Jefatura, Roles.Docente])]
    public async Task<NotificacionCreada> CrearNotificacionAsync(
        CrearNotificacionInput input, PeraDbContext db,
        [Service] UsuarioActual usuarioActual, CancellationToken ct)
    {
        var perfil = await usuarioActual.ObtenerAsync(ct);

        var tipo = input.Tipo.Trim();
        var mensaje = input.Mensaje.Trim();
        if (!AyudantesGraphQL.TiposNotificacion.Contains(tipo))
            throw new GraphQLException("El tipo de notificación no es válido.");

        if (string.IsNullOrWhiteSpace(mensaje))
            throw new GraphQLException("El mensaje es obligatorio.");

        var carnet = string.IsNullOrWhiteSpace(input.CarnetEstudiante)
            ? null
            : input.CarnetEstudiante.Trim().ToUpperInvariant();

        if (input.IdSesion is null && carnet is null)
            throw new GraphQLException("La notificación requiere una sesión o un estudiante.");

        long? idUsuarioDestino = input.IdUsuarioDestino;

        if (carnet is not null)
        {
            var estudiante = await db.Estudiantes.AsNoTracking()
                .SingleOrDefaultAsync(e => e.Carnet == carnet, ct)
                ?? throw new GraphQLException("El estudiante indicado no existe.");

            if (idUsuarioDestino is null &&
                string.IsNullOrWhiteSpace(input.CorreoDestino))
            {
                idUsuarioDestino = estudiante.IdUsuario;
            }
        }

        if (input.IdSesion is not null &&
            !await db.SesionesTutoria.AnyAsync(s => s.IdSesion == input.IdSesion.Value, ct))
        {
            throw new GraphQLException("La sesión indicada no existe.");
        }

        if (idUsuarioDestino is not null &&
            !await db.Usuarios.AnyAsync(u => u.IdUsuario == idUsuarioDestino.Value, ct))
        {
            throw new GraphQLException("El usuario destino no existe.");
        }

        if (idUsuarioDestino is null && string.IsNullOrWhiteSpace(input.CorreoDestino))
            throw new GraphQLException("Debe indicar un usuario o un correo de destino.");

        await using var tx = await db.IniciarAsync(perfil.IdUsuario, ct);

        var notificacion = new Notificacione
        {
            IdSesion = input.IdSesion,
            CarnetEstudiante = carnet,
            IdUsuarioDestino = idUsuarioDestino,
            CorreoDestino = string.IsNullOrWhiteSpace(input.CorreoDestino)
                ? null
                : input.CorreoDestino.Trim(),
            Tipo = tipo,
            Mensaje = mensaje,
            FechaProgramada = input.FechaProgramada ?? DateTime.UtcNow,
            EstadoEnvio = "Pendiente"
        };

        db.Notificaciones.Add(notificacion);
        await db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);

        return new NotificacionCreada(
            notificacion.IdNotificacion, notificacion.Tipo,
            notificacion.EstadoEnvio, notificacion.FechaProgramada);
    }

    [Authorize(Roles = [Roles.Administracion, Roles.Coordinacion])]
    public async Task<NotificacionEnviada> MarcarNotificacionEnviadaAsync(
        long idNotificacion, PeraDbContext db,
        [Service] UsuarioActual usuarioActual, CancellationToken ct)
    {
        var perfil = await usuarioActual.ObtenerAsync(ct);
        var notificacion = await db.Notificaciones
            .SingleOrDefaultAsync(n => n.IdNotificacion == idNotificacion, ct)
            ?? throw new GraphQLException("La notificación no existe.");

        if (notificacion.EstadoEnvio == "Enviado")
        {
            return new NotificacionEnviada(
                notificacion.IdNotificacion, notificacion.EstadoEnvio,
                notificacion.FechaEnvio ?? DateTime.UtcNow);
        }

        await using var tx = await db.IniciarAsync(perfil.IdUsuario, ct);
        notificacion.EstadoEnvio = "Enviado";
        notificacion.FechaEnvio = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);

        return new NotificacionEnviada(
            notificacion.IdNotificacion, notificacion.EstadoEnvio,
            notificacion.FechaEnvio!.Value);
    }
}
