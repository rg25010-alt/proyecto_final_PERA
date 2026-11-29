using HotChocolate.Authorization;
using HotChocolate.Types;
using Microsoft.EntityFrameworkCore;
using Pera.Backend.Datos;
using Pera.Backend.Modelos;
using Pera.Backend.Seguridad;

namespace Pera.Backend.GraphQL;

[ExtendObjectType(typeof(Query))]
public sealed class ReportesQueries
{
    [Authorize(Roles = [Roles.Administracion, Roles.Coordinacion, Roles.Jefatura])]
    public async Task<AsistenciaGeneralResumen> GetAsistenciaGeneralAsync(
        string? periodoAcademico,
        PeraDbContext db,
        [Service] UsuarioActual usuarioActual,
        CancellationToken ct)
    {
        var perfil = await usuarioActual.ObtenerAsync(ct);
        var periodo = await PeriodoActivoAsync(db, periodoAcademico, perfil, ct);

        return await CalcularAsistenciaAsync(db, perfil, periodo, ct);
    }

    [Authorize(Roles = [Roles.Administracion, Roles.Coordinacion, Roles.Jefatura])]
    public async Task<DashboardPeraResumen> DashboardPeraAsync(
        string? periodoAcademico,
        PeraDbContext db,
        [Service] UsuarioActual usuarioActual,
        CancellationToken ct)
    {
        var perfil = await usuarioActual.ObtenerAsync(ct);
        var periodo = await PeriodoActivoAsync(db, periodoAcademico, perfil, ct);

        var procesos = FiltrarProcesos(db.AsignacionesTutoria.AsNoTracking(), perfil)
            .Where(a => a.PeriodoAcademico == periodo);

        var datos = await procesos
            .GroupBy(_ => 1)
            .Select(g => new
            {
                Total = g.Count(),
                Estudiantes = g.Select(a => a.CarnetEstudiante).Distinct().Count(),
                Aprobados = g.Count(a => a.EstadoPera == "Aprobado"),
                Reprobados = g.Count(a => a.EstadoPera == "Reprobado"),
                EnCurso = g.Count(a => a.EstadoPera == "En Curso"),
                Promedio = g.Average(a => (decimal?)a.NotaFinal)
            })
            .SingleOrDefaultAsync(ct);

        var aprobados = datos?.Aprobados ?? 0;
        var reprobados = datos?.Reprobados ?? 0;
        var finalizados = aprobados + reprobados;

        var asistencia = await CalcularAsistenciaAsync(db, perfil, periodo, ct);

        return new DashboardPeraResumen(
            periodo,
            datos?.Estudiantes ?? 0,
            datos?.Total ?? 0,
            aprobados,
            reprobados,
            datos?.EnCurso ?? 0,
            datos?.Promedio ?? 0m,
            finalizados == 0 ? 0m : Math.Round(aprobados * 100m / finalizados, 2),
            asistencia.PorcentajeAsistencia);
    }

    private static IQueryable<AsignacionesTutorium> FiltrarProcesos(
        IQueryable<AsignacionesTutorium> consulta, PerfilActual perfil) =>
        perfil.Rol is Roles.Jefatura && perfil.IdDepartamento is int idDepartamento
            ? consulta.Where(a =>
                a.CarnetEstudianteNavigation.IdCarreraNavigation.IdDepartamento == idDepartamento)
            : consulta;

    private static IQueryable<ParticipantesSesion> FiltrarParticipantes(
        IQueryable<ParticipantesSesion> consulta, PerfilActual perfil) =>
        perfil.Rol is Roles.Jefatura && perfil.IdDepartamento is int idDepartamento
            ? consulta.Where(p =>
                p.IdAsignacionNavigation.CarnetEstudianteNavigation.IdCarreraNavigation.IdDepartamento
                    == idDepartamento)
            : consulta;

    private static async Task<string> PeriodoActivoAsync(
        PeraDbContext db, string? periodoAcademico, PerfilActual perfil, CancellationToken ct)
    {
        if (!string.IsNullOrWhiteSpace(periodoAcademico))
            return periodoAcademico.Trim();

        return await FiltrarProcesos(db.AsignacionesTutoria.AsNoTracking(), perfil)
                   .MaxAsync(a => (string?)a.PeriodoAcademico, ct)
               ?? string.Empty;
    }

    private static async Task<AsistenciaGeneralResumen> CalcularAsistenciaAsync(
        PeraDbContext db, PerfilActual perfil, string periodo, CancellationToken ct)
    {
        var datos = await FiltrarParticipantes(db.ParticipantesSesions.AsNoTracking(), perfil)
            .Where(p => p.IdAsignacionNavigation.PeriodoAcademico == periodo)
            .GroupBy(_ => 1)
            .Select(g => new
            {
                Total = g.Count(),
                Presentes = g.Count(p => p.Asistencia != null && p.Asistencia.Asistio)
            })
            .SingleOrDefaultAsync(ct);

        var total = datos?.Total ?? 0;
        var presentes = datos?.Presentes ?? 0;

        return new AsistenciaGeneralResumen(
            periodo,
            total,
            presentes,
            total == 0 ? 0m : Math.Round(presentes * 100m / total, 2));
    }
}
