using HotChocolate.Authorization;
using HotChocolate.Types;
using Microsoft.EntityFrameworkCore;
using Pera.Backend.Datos;
using Pera.Backend.Modelos;
using Pera.Backend.Seguridad;

namespace Pera.Backend.GraphQL;

[ExtendObjectType(typeof(Query))]
public sealed class SesionesQueries
{
    [Authorize(Roles = [Roles.Administracion, Roles.Coordinacion, Roles.Jefatura, Roles.Docente, Roles.Estudiante])]
    public async Task<List<SesionTutoriaResumen>> GetSesionesTutoriaAsync(
        string? estado, DateTime? desde, DateTime? hasta, PeraDbContext db,
        [Service] UsuarioActual usuarioActual, CancellationToken ct)
    {
        var perfil = await usuarioActual.ObtenerAsync(ct);
        var consulta = db.SesionesTutoria.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(estado))
        {
            var filtro = estado.Trim();
            consulta = consulta.Where(s => s.EstadoSesion == filtro);
        }
        if (desde is not null) consulta = consulta.Where(s => s.FechaInicio >= desde.Value);
        if (hasta is not null) consulta = consulta.Where(s => s.FechaInicio <= hasta.Value);

        if (perfil.Rol is Roles.Estudiante)
        {
            var carnetPropio = await AyudantesGraphQL.CarnetAsync(db, perfil, ct);
            consulta = consulta.Where(s => s.ParticipantesSesions.Any(p =>
                p.IdAsignacionNavigation.CarnetEstudiante == carnetPropio));
        }
        else if (perfil.Rol is Roles.Docente)
        {
            var idDocente = await AyudantesGraphQL.DocenteIdAsync(db, perfil, ct);
            consulta = consulta.Where(s => s.IdDocenteCreador == idDocente ||
                db.SesionDocentes.Any(sd => sd.IdSesion == s.IdSesion && sd.IdDocente == idDocente));
        }

        return await consulta
            .OrderBy(s => s.FechaInicio)
            .Select(s => new SesionTutoriaResumen(
                s.IdSesion, s.FechaInicio, s.FechaFin, s.Modalidad, s.EstadoSesion,
                db.SesionDocentes.Count(sd => sd.IdSesion == s.IdSesion),
                s.ParticipantesSesions.Count))
            .ToListAsync(ct);
    }
}

[ExtendObjectType(typeof(Mutation))]
public sealed class SesionesMutations
{
    [Authorize(Roles = [Roles.Administracion, Roles.Coordinacion, Roles.Jefatura])]
    public async Task<AsignacionTutoriaCreada> AsignarTutoresAsync(
        AsignarTutoresInput input, PeraDbContext db,
        [Service] UsuarioActual usuarioActual, CancellationToken ct)
    {
        var perfil = await usuarioActual.ObtenerAsync(ct);

        var carnet = input.Carnet.Trim().ToUpperInvariant();
        var periodo = input.PeriodoAcademico.Trim();
        if (string.IsNullOrWhiteSpace(carnet) || string.IsNullOrWhiteSpace(periodo))
            throw new GraphQLException("El carnet y el período académico son obligatorios.");

        var tutores = input.Tutores ?? [];
        if (tutores.Length == 0)
            throw new GraphQLException("Debe asignar al menos un tutor.");

        if (tutores.Any(t => string.IsNullOrWhiteSpace(t.AreaRefuerzo)))
            throw new GraphQLException("El área de refuerzo es obligatoria para cada tutor.");

        var idsDocentes = tutores.Select(t => t.IdDocente).Distinct().ToArray();
        var docentes = await AyudantesGraphQL.DocentesAsync(db, idsDocentes, ct);
        AyudantesGraphQL.ValidarDocentes(docentes, idsDocentes, perfil);

        var estudiante = await db.Estudiantes.AsNoTracking()
            .Include(e => e.IdCarreraNavigation)
            .SingleOrDefaultAsync(e => e.Carnet == carnet, ct)
            ?? throw new GraphQLException("El estudiante no existe.");

        if (perfil.Rol is Roles.Jefatura &&
            estudiante.IdCarreraNavigation.IdDepartamento != perfil.IdDepartamento)
        {
            throw new GraphQLException(
                "Jefatura solo puede asignar tutores a estudiantes de su departamento.");
        }

        var enCurso = await db.AsignacionesTutoria.AnyAsync(a =>
            a.CarnetEstudiante == carnet &&
            a.PeriodoAcademico == periodo &&
            a.EstadoPera == "En Curso", ct);

        if (enCurso)
            throw new GraphQLException("El estudiante ya tiene un proceso PERA en curso en ese período.");

        var ultimoIntento = await db.AsignacionesTutoria
            .Where(a => a.CarnetEstudiante == carnet && a.PeriodoAcademico == periodo)
            .MaxAsync(a => (int?)a.NumeroIntento, ct) ?? 0;

        await using var tx = await db.IniciarAsync(perfil.IdUsuario, ct);

        var ahora = DateTime.UtcNow;
        var hoy = DateOnly.FromDateTime(ahora);
        var asignacion = new AsignacionesTutorium
        {
            CarnetEstudiante = carnet,
            IdUsuarioAsignador = perfil.IdUsuario,
            PeriodoAcademico = periodo,
            FechaReferencia = hoy,
            NumeroIntento = (short)(ultimoIntento + 1),
            EstadoPera = "En Curso",
            CreadoEn = ahora,
            ActualizadoEn = ahora
        };

        db.AsignacionesTutoria.Add(asignacion);

        try
        {
            await db.SaveChangesAsync(ct);

            foreach (var tutor in tutores)
            {
                db.AsignacionDocentes.Add(new AsignacionDocente
                {
                    IdAsignacion = asignacion.IdAsignacion,
                    IdDocente = tutor.IdDocente,
                    AreaRefuerzo = tutor.AreaRefuerzo.Trim(),
                    Activo = true,
                    FechaAsignacion = hoy
                });
            }

            await db.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is Npgsql.PostgresException pg && pg.SqlState == "P0001")
        {
            await tx.RollbackAsync(ct);
            throw new GraphQLException(pg.MessageText);
        }

        return new AsignacionTutoriaCreada(
            asignacion.IdAsignacion, carnet, periodo, asignacion.NumeroIntento,
            asignacion.EstadoPera, tutores.Length);
    }

    [Authorize(Roles = [Roles.Administracion, Roles.Coordinacion, Roles.Jefatura])]
    public async Task<AsignacionCerrada> CerrarAsignacionAsync(
        CerrarAsignacionInput input, PeraDbContext db,
        [Service] UsuarioActual usuarioActual, CancellationToken ct)
    {
        var perfil = await usuarioActual.ObtenerAsync(ct);

        if (input.NotaFinal < 0 || input.NotaFinal > 10)
            throw new GraphQLException("La nota final debe estar entre 0 y 10.");

        var asignacion = await db.AsignacionesTutoria
            .Include(a => a.CarnetEstudianteNavigation)
                .ThenInclude(e => e.IdCarreraNavigation)
            .SingleOrDefaultAsync(a => a.IdAsignacion == input.IdAsignacion, ct)
            ?? throw new GraphQLException("La asignación no existe.");

        if (asignacion.EstadoPera != "En Curso")
            throw new GraphQLException("La asignación ya fue cerrada.");

        if (perfil.Rol is Roles.Jefatura &&
            asignacion.CarnetEstudianteNavigation.IdCarreraNavigation.IdDepartamento
                != perfil.IdDepartamento)
        {
            throw new GraphQLException("Jefatura solo puede cerrar procesos de su departamento.");
        }

        var estado = input.NotaFinal >= 7m ? "Aprobado" : "Reprobado";

        await using var tx = await db.IniciarAsync(perfil.IdUsuario, ct);
        asignacion.NotaFinal = input.NotaFinal;
        asignacion.EstadoPera = estado;
        asignacion.ActualizadoEn = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);

        return new AsignacionCerrada(asignacion.IdAsignacion, input.NotaFinal, estado);
    }

    [Authorize(Roles = [Roles.Administracion, Roles.Coordinacion, Roles.Jefatura, Roles.Docente])]
    public async Task<SesionProgramada> ProgramarSesionAsync(
        ProgramarSesionInput input, PeraDbContext db,
        [Service] UsuarioActual usuarioActual, CancellationToken ct)
    {
        var perfil = await usuarioActual.ObtenerAsync(ct);

        if (input.FechaFin <= input.FechaInicio)
            throw new GraphQLException("La fecha de fin debe ser posterior a la de inicio.");

        var modalidad = input.Modalidad.Trim();
        if (modalidad is not ("Presencial" or "Virtual"))
            throw new GraphQLException("La modalidad debe ser Presencial o Virtual.");

        if (modalidad == "Virtual" && string.IsNullOrWhiteSpace(input.UbicacionEnlace))
            throw new GraphQLException("Las sesiones virtuales requieren un enlace.");

        var idsDocentes = input.IdDocentes?.Distinct().ToArray() ?? [];
        if (idsDocentes.Length == 0)
            throw new GraphQLException("Debe indicar al menos un docente.");

        if (!idsDocentes.Contains(input.IdDocenteResponsable))
            throw new GraphQLException("El docente responsable debe integrar la sesión.");

        var docentes = await AyudantesGraphQL.DocentesAsync(db, idsDocentes, ct);
        AyudantesGraphQL.ValidarDocentes(docentes, idsDocentes, perfil);

        if (perfil.Rol is Roles.Docente)
        {
            var propio = await AyudantesGraphQL.DocenteAsync(db, perfil, ct);
            if (propio is null || input.IdDocenteResponsable != propio.IdDocente)
                throw new GraphQLException("Un docente solo puede programar sus propias sesiones.");
        }

        var idAsignaciones = (input.IdAsignacionesParticipantes ?? [])
            .Append(input.IdAsignacion)
            .Distinct()
            .ToArray();

        var asignaciones = await db.AsignacionesTutoria.AsNoTracking()
            .Where(a => idAsignaciones.Contains(a.IdAsignacion))
            .Select(a => new { a.IdAsignacion, a.EstadoPera })
            .ToListAsync(ct);

        if (asignaciones.Count != idAsignaciones.Length ||
            asignaciones.Any(a => a.EstadoPera != "En Curso"))
        {
            throw new GraphQLException(
                "Todas las asignaciones participantes deben existir y estar En Curso.");
        }

        await using var tx = await db.IniciarAsync(perfil.IdUsuario, ct);

        var ahora = DateTime.UtcNow;
        var sesion = new SesionesTutorium
        {
            IdDocenteCreador = input.IdDocenteResponsable,
            FechaInicio = input.FechaInicio,
            FechaFin = input.FechaFin,
            Modalidad = modalidad,
            UbicacionEnlace = string.IsNullOrWhiteSpace(input.UbicacionEnlace)
                ? null
                : input.UbicacionEnlace.Trim(),
            EstadoSesion = "Borrador",
            CreadoEn = ahora,
            ActualizadoEn = ahora
        };

        db.SesionesTutoria.Add(sesion);
        await db.SaveChangesAsync(ct);

        foreach (var idDocente in idsDocentes)
        {
            db.SesionDocentes.Add(new SesionDocente
            {
                IdSesion = sesion.IdSesion,
                IdDocente = idDocente,
                EsResponsable = idDocente == input.IdDocenteResponsable
            });
        }

        foreach (var idAsignacion in idAsignaciones)
        {
            db.ParticipantesSesions.Add(new ParticipantesSesion
            {
                IdSesion = sesion.IdSesion,
                IdAsignacion = idAsignacion
            });
        }

        await db.SaveChangesAsync(ct);

        sesion.EstadoSesion = "Programada";
        sesion.ActualizadoEn = DateTime.UtcNow;

        // Generar notificaciones automaticas
        var estudiantesNotificar = await (
            from a in db.AsignacionesTutoria.AsNoTracking()
            join e in db.Estudiantes.AsNoTracking()
                on a.CarnetEstudiante equals e.Carnet
            join u in db.Usuarios.AsNoTracking()
                on e.IdUsuario equals u.IdUsuario
            where idAsignaciones.Contains(a.IdAsignacion)
            select new
            {
                e.Carnet,
                u.IdUsuario,
                u.Correo
            }
        ).Distinct().ToListAsync(ct);

        var docentesNotificar = await (
            from d in db.Docentes.AsNoTracking()
            join u in db.Usuarios.AsNoTracking()
                on d.IdUsuario equals u.IdUsuario
            where idsDocentes.Contains(d.IdDocente)
            select new
            {
                d.IdDocente,
                u.IdUsuario,
                u.Correo
            }
        ).ToListAsync(ct);

        foreach (var estudiante in estudiantesNotificar)
        {
            db.Notificaciones.Add(new Notificacione
            {
                IdSesion = sesion.IdSesion,
                CarnetEstudiante = estudiante.Carnet,
                IdUsuarioDestino = estudiante.IdUsuario,
                CorreoDestino = estudiante.Correo,
                Tipo = "Programacion",
                Mensaje = $"Se programó la sesión de tutoría #{sesion.IdSesion}.",
                FechaProgramada = DateTime.UtcNow,
                EstadoEnvio = "Pendiente"
            });
        }

        foreach (var docente in docentesNotificar)
        {
            db.Notificaciones.Add(new Notificacione
            {
                IdSesion = sesion.IdSesion,
                CarnetEstudiante = null,
                IdUsuarioDestino = docente.IdUsuario,
                CorreoDestino = docente.Correo,
                Tipo = "Programacion",
                Mensaje = $"Se programó la sesión de tutoría #{sesion.IdSesion}.",
                FechaProgramada = DateTime.UtcNow,
                EstadoEnvio = "Pendiente"
            });
        }

        try
        {
            await db.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is Npgsql.PostgresException pg && pg.SqlState == "P0001")
        {
            await tx.RollbackAsync(ct);
            throw new GraphQLException(pg.MessageText);
        }

        return new SesionProgramada(
            sesion.IdSesion,
            sesion.FechaInicio,
            sesion.FechaFin,
            sesion.Modalidad,
            sesion.EstadoSesion,
            idsDocentes.Length,
            idAsignaciones.Length);
    }

    [Authorize(Roles = [Roles.Administracion, Roles.Coordinacion, Roles.Jefatura, Roles.Docente])]
    public async Task<SesionPublicada> PublicarSesionAsync(long idSesion,
        PeraDbContext db, [Service] UsuarioActual usuarioActual, CancellationToken ct)
    {
        var perfil = await usuarioActual.ObtenerAsync(ct);
        var sesion = await db.SesionesTutoria
            .SingleOrDefaultAsync(s => s.IdSesion == idSesion, ct)
            ?? throw new GraphQLException("La sesión no existe.");

        if (sesion.EstadoSesion != "Borrador")
            throw new GraphQLException("Solo se pueden publicar sesiones en estado Borrador.");

        if (perfil.Rol is Roles.Docente)
        {
            var propio = await AyudantesGraphQL.DocenteAsync(db, perfil, ct);
            if (propio is null || sesion.IdDocenteCreador != propio.IdDocente)
                throw new GraphQLException("Un docente solo puede publicar sus propias sesiones.");
        }

        if (perfil.Rol is Roles.Jefatura)
        {
            var docente = await AyudantesGraphQL.DocenteAsync(db, perfil, ct);
            if (docente is null || docente.IdDepartamento != perfil.IdDepartamento)
                throw new GraphQLException("Jefatura solo puede publicar sesiones de su departamento.");
        }

        await using var tx = await db.IniciarAsync(perfil.IdUsuario, ct);
        sesion.EstadoSesion = "Programada";
        sesion.ActualizadoEn = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);

        return new SesionPublicada(sesion.IdSesion, sesion.EstadoSesion);
    }
}
