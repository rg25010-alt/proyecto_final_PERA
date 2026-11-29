using Microsoft.EntityFrameworkCore;
using Pera.Backend.Datos;
using Pera.Backend.Modelos;
using Pera.Backend.Seguridad;

namespace Pera.Backend.GraphQL;

/// <summary>
/// Helpers compartidos por los módulos de Query/Mutation. Estaban como
/// métodos privados en los tipos raíz y se extrajeron sin cambiar su lógica.
/// </summary>
internal static class AyudantesGraphQL
{
    internal static readonly string[] TiposNotificacion =
    [
        "Programacion", "Cambio", "Cancelacion", "ParticipanteAgregado",
        "TutorAgregado", "AlertaTemprana", "ResultadoPERA", "SolicitudReprogramacion"
    ];

    internal static async Task<long?> DocenteIdAsync(PeraDbContext db, PerfilActual perfil,
        CancellationToken ct) =>
        await db.Docentes.AsNoTracking()
            .Where(d => d.IdUsuario == perfil.IdUsuario)
            .Select(d => (long?)d.IdDocente)
            .SingleOrDefaultAsync(ct);

    internal static async Task<string?> CarnetAsync(PeraDbContext db, PerfilActual perfil,
        CancellationToken ct) =>
        await db.Estudiantes.AsNoTracking()
            .Where(e => e.IdUsuario == perfil.IdUsuario)
            .Select(e => (string?)e.Carnet)
            .SingleOrDefaultAsync(ct);

    internal static async Task<Docente?> DocenteAsync(PeraDbContext db, PerfilActual perfil,
        CancellationToken ct) =>
        await db.Docentes.AsNoTracking()
            .SingleOrDefaultAsync(d => d.IdUsuario == perfil.IdUsuario, ct);

    internal static async Task<List<Docente>> DocentesAsync(PeraDbContext db,
        IEnumerable<long> ids, CancellationToken ct)
    {
        var idList = ids.Distinct().ToArray();
        return await db.Docentes.AsNoTracking()
            .Where(d => idList.Contains(d.IdDocente))
            .ToListAsync(ct);
    }

    internal static void ValidarDocentes(List<Docente> docentes, long[] ids,
        PerfilActual perfil)
    {
        if (docentes.Count != ids.Length)
            throw new GraphQLException("Uno o más docentes no existen.");

        if (docentes.Any(d => !d.Activo))
            throw new GraphQLException("Uno o más docentes están inactivos.");

        if (perfil.Rol is Roles.Jefatura &&
            docentes.Any(d => d.IdDepartamento != perfil.IdDepartamento))
        {
            throw new GraphQLException("Jefatura solo puede asignar docentes de su departamento.");
        }
    }

    internal static async Task<long> DocenteAutorizadoEnSesionAsync(PeraDbContext db,
        PerfilActual perfil, long idSesion, CancellationToken ct)
    {
        var docente = await DocenteAsync(db, perfil, ct)
            ?? throw new GraphQLException("El usuario no tiene perfil de docente.");

        if (!docente.Activo)
            throw new GraphQLException("El docente está inactivo.");

        if (perfil.Rol is Roles.Jefatura && docente.IdDepartamento != perfil.IdDepartamento)
            throw new GraphQLException("Jefatura solo puede actuar en su departamento.");

        var autorizado = await db.SesionesTutoria.AnyAsync(s =>
            s.IdSesion == idSesion &&
            (s.IdDocenteCreador == docente.IdDocente ||
             db.SesionDocentes.Any(sd =>
                 sd.IdSesion == s.IdSesion && sd.IdDocente == docente.IdDocente)),
            ct);

        if (!autorizado)
            throw new GraphQLException("El docente no participa en la sesión indicada.");

        return docente.IdDocente;
    }
}
