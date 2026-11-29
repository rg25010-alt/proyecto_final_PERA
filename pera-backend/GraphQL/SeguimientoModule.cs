using HotChocolate.Authorization;
using HotChocolate.Types;
using Microsoft.EntityFrameworkCore;
using Pera.Backend.Datos;
using Pera.Backend.Modelos;
using Pera.Backend.Seguridad;

namespace Pera.Backend.GraphQL;

[ExtendObjectType(typeof(Query))]
public sealed class SeguimientoQueries
{
    [Authorize(Roles = [Roles.Administracion, Roles.Coordinacion, Roles.Jefatura, Roles.Docente, Roles.Estudiante])]
    public async Task<List<AsistenciaResumen>> GetAsistenciasAsync(long idSesion,
        PeraDbContext db, [Service] UsuarioActual usuarioActual, CancellationToken ct)
    {
        var perfil = await usuarioActual.ObtenerAsync(ct);
        var consulta = db.ParticipantesSesions.AsNoTracking()
            .Where(p => p.IdSesion == idSesion);

        if (perfil.Rol is Roles.Estudiante)
        {
            var carnetPropio = await AyudantesGraphQL.CarnetAsync(db, perfil, ct);
            consulta = consulta.Where(p => p.IdAsignacionNavigation.CarnetEstudiante == carnetPropio);
        }

        return await consulta
            .Select(p => new AsistenciaResumen(
                p.IdParticipacion,
                p.IdAsignacionNavigation.CarnetEstudiante,
                p.Asistencia == null ? null : p.Asistencia.Asistio,
                p.Asistencia == null ? null : p.Asistencia.Observaciones))
            .ToListAsync(ct);
    }

    [Authorize(Roles = [Roles.Administracion, Roles.Coordinacion, Roles.Jefatura, Roles.Docente])]
    public async Task<PorcentajeAsistencia> GetPorcentajeAsistenciaAsync(long idSesion,
        PeraDbContext db, CancellationToken ct)
    {
        var datos = await db.ParticipantesSesions.AsNoTracking()
            .Where(p => p.IdSesion == idSesion)
            .Select(p => new
            {
                Asistio = p.Asistencia == null ? (bool?)null : p.Asistencia.Asistio
            })
            .ToListAsync(ct);

        var total = datos.Count;
        var conAsistencia = datos.Count(d => d.Asistio.HasValue);
        var asistieron = datos.Count(d => d.Asistio == true);
        var porcentaje = total == 0 ? 0m : Math.Round(asistieron * 100m / total, 2);

        return new PorcentajeAsistencia(idSesion, total, conAsistencia, asistieron, porcentaje);
    }

    [Authorize(Roles = [Roles.Administracion, Roles.Coordinacion, Roles.Jefatura, Roles.Docente, Roles.Estudiante])]
    public async Task<List<BitacoraResumen>> GetBitacorasAsync(long idParticipacion,
        PeraDbContext db, [Service] UsuarioActual usuarioActual, CancellationToken ct)
    {
        var perfil = await usuarioActual.ObtenerAsync(ct);
        var consulta = db.BitacorasAvances.AsNoTracking()
            .Where(b => b.IdParticipacion == idParticipacion);

        if (perfil.Rol is Roles.Estudiante)
        {
            var carnetPropio = await AyudantesGraphQL.CarnetAsync(db, perfil, ct);
            consulta = consulta.Where(b =>
                b.IdParticipacionNavigation.IdAsignacionNavigation.CarnetEstudiante == carnetPropio);
        }

        return await consulta
            .OrderByDescending(b => b.FechaRegistro)
            .Select(b => new BitacoraResumen(
                b.IdBitacora, b.IdParticipacion, b.Descripcion,
                b.Calificacion, b.Acuerdos, b.FechaRegistro))
            .ToListAsync(ct);
    }
}

[ExtendObjectType(typeof(Mutation))]
public sealed class SeguimientoMutations
{
    [Authorize(Roles = [Roles.Docente, Roles.Jefatura])]
    public async Task<AsistenciaRegistrada> RegistrarAsistenciaAsync(
        RegistrarAsistenciaInput input, PeraDbContext db,
        [Service] UsuarioActual usuarioActual, CancellationToken ct)
    {
        var perfil = await usuarioActual.ObtenerAsync(ct);

        var participante = await db.ParticipantesSesions
            .Include(p => p.Asistencia)
            .SingleOrDefaultAsync(p => p.IdParticipacion == input.IdParticipacion, ct)
            ?? throw new GraphQLException("El participante no existe.");

        var idDocente = await AyudantesGraphQL.DocenteAutorizadoEnSesionAsync(
            db, perfil, participante.IdSesion, ct);

        await using var tx = await db.IniciarAsync(perfil.IdUsuario, ct);

        Asistencia asistencia;
        if (participante.Asistencia is null)
        {
            asistencia = new Asistencia
            {
                IdParticipacion = participante.IdParticipacion,
                IdDocenteRegistra = idDocente,
                Asistio = input.Asistio,
                FechaRegistro = DateTime.UtcNow,
                Observaciones = string.IsNullOrWhiteSpace(input.Observaciones)
                    ? null
                    : input.Observaciones.Trim()
            };
            db.Asistencias.Add(asistencia);
        }
        else
        {
            asistencia = participante.Asistencia;
            asistencia.Asistio = input.Asistio;
            asistencia.FechaModificacion = DateTime.UtcNow;
            asistencia.Observaciones = string.IsNullOrWhiteSpace(input.Observaciones)
                ? null
                : input.Observaciones.Trim();
        }

        await db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);

        return new AsistenciaRegistrada(
            asistencia.IdAsistencia, participante.IdParticipacion,
            asistencia.Asistio, asistencia.FechaRegistro);
    }

    [Authorize(Roles = [Roles.Docente, Roles.Jefatura])]
    public async Task<BitacoraRegistrada> RegistrarBitacoraAsync(
        RegistrarBitacoraInput input, PeraDbContext db,
        [Service] UsuarioActual usuarioActual, CancellationToken ct)
    {
        var perfil = await usuarioActual.ObtenerAsync(ct);

        var descripcion = input.Descripcion.Trim();
        if (string.IsNullOrWhiteSpace(descripcion))
            throw new GraphQLException("La descripción es obligatoria.");

        if (input.Calificacion is < 0 or > 10)
            throw new GraphQLException("La calificación debe estar entre 0 y 10.");

        var participante = await db.ParticipantesSesions.AsNoTracking()
            .SingleOrDefaultAsync(p => p.IdParticipacion == input.IdParticipacion, ct)
            ?? throw new GraphQLException("El participante no existe.");

        var idDocente = await AyudantesGraphQL.DocenteAutorizadoEnSesionAsync(
            db, perfil, participante.IdSesion, ct);

        await using var tx = await db.IniciarAsync(perfil.IdUsuario, ct);

        var bitacora = new BitacorasAvance
        {
            IdParticipacion = participante.IdParticipacion,
            IdDocenteAutor = idDocente,
            Descripcion = descripcion,
            Calificacion = input.Calificacion,
            Acuerdos = string.IsNullOrWhiteSpace(input.Acuerdos)
                ? null
                : input.Acuerdos.Trim(),
            FechaRegistro = DateTime.UtcNow
        };

        db.BitacorasAvances.Add(bitacora);
        await db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);

        return new BitacoraRegistrada(
            bitacora.IdBitacora, bitacora.IdParticipacion, bitacora.Descripcion,
            bitacora.Calificacion, bitacora.FechaRegistro);
    }
}
