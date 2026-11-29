using HotChocolate.Authorization;
using HotChocolate.Types;
using Microsoft.EntityFrameworkCore;
using Pera.Backend.Datos;
using Pera.Backend.Modelos;
using Pera.Backend.Seguridad;

namespace Pera.Backend.GraphQL;

[ExtendObjectType(typeof(Query))]
public sealed class HabilitacionesEgresoQueries
{
    [Authorize(Roles = [Roles.Administracion, Roles.Coordinacion, Roles.Jefatura])]
    public async Task<List<SolicitudHabilitacionResumen>> GetSolicitudesHabilitacionEgresoAsync(
        PeraDbContext db,
        [Service] UsuarioActual usuarioActual,
        CancellationToken ct)
    {
        var perfil = await usuarioActual.ObtenerAsync(ct);

        var consulta = db.AsignacionesTutoria
            .AsNoTracking()
            .Where(a => a.EstadoPera == "Aprobado");

        if (perfil.Rol is Roles.Jefatura && perfil.IdDepartamento is int idDepartamento)
        {
            consulta = consulta.Where(a =>
                a.CarnetEstudianteNavigation.IdCarreraNavigation.IdDepartamento == idDepartamento);
        }

        return await consulta
            .OrderByDescending(a => a.FechaReferencia)
            .Select(a => new SolicitudHabilitacionResumen(
                a.IdAsignacion,
                a.CarnetEstudiante,
                a.CarnetEstudianteNavigation.IdUsuarioNavigation.Nombres,
                a.CarnetEstudianteNavigation.IdUsuarioNavigation.Apellidos,
                a.CarnetEstudianteNavigation.IdCarreraNavigation.NombreCarrera,
                a.CarnetEstudianteNavigation.CumActual,
                a.NotaFinal,
                a.PeriodoAcademico,
                a.HabilitacionesEgreso == null ? null : a.HabilitacionesEgreso.Habilitado,
                a.HabilitacionesEgreso == null ? null : a.HabilitacionesEgreso.Observacion,
                a.HabilitacionesEgreso == null ? null : a.HabilitacionesEgreso.RegistradoEn
            ))
            .ToListAsync(ct);
    }
}

[ExtendObjectType(typeof(Mutation))]
public sealed class HabilitacionesEgresoMutations
{
    [Authorize(Roles = [Roles.Jefatura])]
    public async Task<HabilitacionEgresoGrabada> RegistrarHabilitacionEgresoAsync(
        RegistrarHabilitacionEgresoInput input,
        PeraDbContext db,
        [Service] UsuarioActual usuarioActual,
        CancellationToken ct)
    {
        var perfil = await usuarioActual.ObtenerAsync(ct);

        if (perfil.IdDepartamento is not int idDepartamento)
            throw new GraphQLException("La jefatura no tiene un departamento asignado.");

        var asignacion = await db.AsignacionesTutoria
            .AsNoTracking()
            .Include(a => a.CarnetEstudianteNavigation)
                .ThenInclude(e => e.IdCarreraNavigation)
            .SingleOrDefaultAsync(a => a.IdAsignacion == input.IdAsignacion, ct)
            ?? throw new GraphQLException("El proceso PERA indicado no existe.");

        if (asignacion.EstadoPera != "Aprobado")
            throw new GraphQLException("Solo se puede habilitar un proceso PERA aprobado.");

        if (asignacion.CarnetEstudianteNavigation.IdCarreraNavigation.IdDepartamento != idDepartamento)
            throw new GraphQLException(
                "Jefatura solo puede registrar la habilitación de estudiantes de su departamento.");

        var observacion = string.IsNullOrWhiteSpace(input.Observacion)
            ? null
            : input.Observacion.Trim();

        await using var tx = await db.IniciarAsync(perfil.IdUsuario, ct);

        var habilitacion = await db.HabilitacionesEgresos
            .SingleOrDefaultAsync(h => h.IdAsignacion == input.IdAsignacion, ct);

        if (habilitacion is null)
        {
            habilitacion = new HabilitacionesEgreso
            {
                IdAsignacion = input.IdAsignacion,
                IdUsuarioJefatura = perfil.IdUsuario,
                Habilitado = input.Habilitado,
                Observacion = observacion,
                RegistradoEn = DateTime.UtcNow
            };
            db.HabilitacionesEgresos.Add(habilitacion);
        }
        else
        {
            habilitacion.IdUsuarioJefatura = perfil.IdUsuario;
            habilitacion.Habilitado = input.Habilitado;
            habilitacion.Observacion = observacion;
        }

        await db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);

        return new HabilitacionEgresoGrabada(
            habilitacion.IdAsignacion,
            habilitacion.Habilitado,
            habilitacion.Observacion,
            habilitacion.RegistradoEn);
    }
}
