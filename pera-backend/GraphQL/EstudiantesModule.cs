using HotChocolate.Authorization;
using HotChocolate.Types;
using Microsoft.EntityFrameworkCore;
using Pera.Backend.Datos;
using Pera.Backend.Modelos;
using Pera.Backend.Seguridad;

namespace Pera.Backend.GraphQL;

[ExtendObjectType(typeof(Query))]
public sealed class EstudiantesQueries
{
    [Authorize(Roles = [Roles.Administracion, Roles.Coordinacion, Roles.Jefatura])]
    public async Task<List<EstudianteResumen>> GetEstudiantes(
        PeraDbContext db,
        [Service] UsuarioActual usuario,
        CancellationToken ct)
    {
        var perfil = await usuario.ObtenerAsync(ct);

        var consulta = db.Estudiantes
            .AsNoTracking()
            .AsQueryable();

        if (perfil.Rol is Roles.Jefatura or Roles.Docente)
        {
            consulta = consulta.Where(e =>
                e.IdCarreraNavigation.IdDepartamento == perfil.IdDepartamento);
        }

        return await consulta
            .OrderBy(e => e.Carnet)
            .Select(e => new EstudianteResumen(
                e.Carnet,
                e.IdCarrera,
                e.IdUsuario,
                e.IdUsuarioNavigation.Nombres,
                e.IdUsuarioNavigation.Apellidos,
                e.IdUsuarioNavigation.Correo,
                e.CorreoContacto,
                e.CumActual,
                e.IntentosFallidos,
                e.IdCarreraNavigation.NombreCarrera,
                e.IdCarreraNavigation.IdDepartamento
            ))
            .ToListAsync(ct);
    }

    // El carné se resuelve desde el usuario autenticado: la query no acepta
    // carnet ni idUsuario como argumento, para no exponer expedientes ajenos.
    [Authorize(Roles = [Roles.Estudiante])]
    public async Task<MiExpedienteResumen?> GetMiExpediente(
        PeraDbContext db,
        [Service] UsuarioActual usuario,
        CancellationToken ct)
    {
        var perfil = await usuario.ObtenerAsync(ct);

        return await db.Estudiantes
            .AsNoTracking()
            .Where(e => e.IdUsuario == perfil.IdUsuario)
            .Select(e => new MiExpedienteResumen(
                e.Carnet,
                e.IdUsuario,
                e.IdCarrera,
                e.IdUsuarioNavigation.Nombres,
                e.IdUsuarioNavigation.Apellidos,
                e.IdUsuarioNavigation.Correo,
                e.CorreoContacto,
                e.CumActual,
                e.IntentosFallidos,
                e.IdCarreraNavigation.NombreCarrera,
                e.IdCarreraNavigation.IdDepartamento
            ))
            .SingleOrDefaultAsync(ct);
    }

    [Authorize(Roles = [Roles.Docente])]
    public async Task<List<EstudianteTutoradoResumen>> GetMisEstudiantesTutorados(
        PeraDbContext db,
        [Service] UsuarioActual usuarioActual,
        CancellationToken ct)
    {
        var perfil = await usuarioActual.ObtenerAsync(ct);
        var idDocente = await AyudantesGraphQL.DocenteIdAsync(db, perfil, ct);

        return await db.AsignacionDocentes
            .AsNoTracking()
            .Where(ad => ad.Activo && ad.IdDocente == idDocente)
            .OrderBy(ad => ad.IdAsignacionNavigation.CarnetEstudiante)
            .ThenBy(ad => ad.AreaRefuerzo)
            .Select(ad => new EstudianteTutoradoResumen(
                ad.IdAsignacion,
                ad.IdAsignacionNavigation.CarnetEstudiante,
                ad.IdAsignacionNavigation.CarnetEstudianteNavigation.IdUsuarioNavigation.Nombres,
                ad.IdAsignacionNavigation.CarnetEstudianteNavigation.IdUsuarioNavigation.Apellidos,
                ad.IdAsignacionNavigation.CarnetEstudianteNavigation.IdCarreraNavigation.NombreCarrera,
                ad.IdAsignacionNavigation.EstadoPera,
                ad.AreaRefuerzo))
            .ToListAsync(ct);
    }

    [Authorize(Roles = [
        Roles.Administracion, Roles.Coordinacion, Roles.Jefatura, Roles.Docente, Roles.Estudiante
    ])]
    public async Task<List<InscripcionResumen>> GetInscripciones(
        PeraDbContext db,
        [Service] UsuarioActual usuario,
        CancellationToken ct)
    {
        var perfil = await usuario.ObtenerAsync(ct);

        var consulta = db.Inscripciones
            .AsNoTracking()
            .AsQueryable();

        if (perfil.Rol == Roles.Estudiante)
        {
            consulta = consulta.Where(i =>
                i.CarnetEstudianteNavigation.IdUsuario == perfil.IdUsuario);
        }

        if (perfil.Rol is Roles.Jefatura or Roles.Docente)
        {
            consulta = consulta.Where(i =>
                i.CarnetEstudianteNavigation.IdCarreraNavigation.IdDepartamento
                == perfil.IdDepartamento);
        }

        return await consulta
            .OrderByDescending(i => i.FechaInscripcion)
            .Select(i => new InscripcionResumen(
                i.IdInscripcion,
                i.CarnetEstudiante,
                i.CarnetEstudianteNavigation.IdUsuarioNavigation.Nombres
                    + " "
                    + i.CarnetEstudianteNavigation.IdUsuarioNavigation.Apellidos,
                i.IdAsignatura,
                i.IdAsignaturaNavigation.Codigo,
                i.IdAsignaturaNavigation.Nombre,
                i.IdAsignaturaNavigation.UnidadesValorativas,
                i.PeriodoAcademico,
                i.FechaInscripcion,
                i.Estado
            ))
            .ToListAsync(ct);
    }

    [Authorize(Roles = [
        Roles.Administracion, Roles.Coordinacion, Roles.Jefatura, Roles.Docente, Roles.Estudiante
    ])]
    public async Task<List<AsignacionTutoriaResumen>> GetAsignacionesTutoriaAsync(
        string? carnet, string? periodo, PeraDbContext db,
        [Service] UsuarioActual usuarioActual, CancellationToken ct)
    {
        var perfil = await usuarioActual.ObtenerAsync(ct);
        var consulta = db.AsignacionesTutoria.AsNoTracking().AsQueryable();

        if (perfil.Rol is Roles.Estudiante)
        {
            var carnetPropio = await AyudantesGraphQL.CarnetAsync(db, perfil, ct);
            consulta = consulta.Where(a => a.CarnetEstudiante == carnetPropio);
        }
        else if (!string.IsNullOrWhiteSpace(carnet))
        {
            var filtro = carnet.Trim().ToUpperInvariant();
            consulta = consulta.Where(a => a.CarnetEstudiante == filtro);
        }

        if (!string.IsNullOrWhiteSpace(periodo))
        {
            var filtroPeriodo = periodo.Trim();
            consulta = consulta.Where(a => a.PeriodoAcademico == filtroPeriodo);
        }

        if (perfil.Rol is Roles.Jefatura)
            consulta = consulta.Where(a =>
                a.CarnetEstudianteNavigation.IdCarreraNavigation.IdDepartamento == perfil.IdDepartamento);

        return await consulta
            .OrderByDescending(a => a.FechaReferencia)
            .Select(a => new AsignacionTutoriaResumen(
                a.IdAsignacion, a.CarnetEstudiante, a.PeriodoAcademico, a.NumeroIntento,
                a.NotaFinal, a.EstadoPera, a.AsignacionDocentes.Count))
            .ToListAsync(ct);
    }

    [Authorize(Roles = [
        Roles.Administracion, Roles.Coordinacion, Roles.Jefatura, Roles.Docente, Roles.Estudiante
    ])]
    public async Task<List<TutorAsignadoResumen>> GetTutoresAsignadosAsync(string carnet,
        PeraDbContext db, [Service] UsuarioActual usuarioActual, CancellationToken ct)
    {
        var perfil = await usuarioActual.ObtenerAsync(ct);
        var filtro = carnet.Trim().ToUpperInvariant();

        if (perfil.Rol is Roles.Estudiante && await AyudantesGraphQL.CarnetAsync(db, perfil, ct) != filtro)
            return [];

        var consulta = db.AsignacionDocentes.AsNoTracking()
            .Where(ad => ad.Activo && ad.IdAsignacionNavigation.CarnetEstudiante == filtro);

        if (perfil.Rol is Roles.Jefatura)
        {
            consulta = consulta.Where(ad =>
                ad.IdAsignacionNavigation.CarnetEstudianteNavigation
                    .IdCarreraNavigation.IdDepartamento == perfil.IdDepartamento);
        }

        return await consulta
            .OrderBy(ad => ad.FechaAsignacion)
            .Select(ad => new TutorAsignadoResumen(
                ad.IdAsignacion,
                ad.IdDocente,
                ad.IdDocenteNavigation.IdUsuarioNavigation.Nombres,
                ad.IdDocenteNavigation.IdUsuarioNavigation.Apellidos,
                ad.IdDocenteNavigation.IdDepartamentoNavigation.Nombre,
                ad.AreaRefuerzo,
                ad.Activo,
                ad.FechaAsignacion))
            .ToListAsync(ct);
    }
}

[ExtendObjectType(typeof(Mutation))]
public sealed class EstudiantesMutations
{
    [Authorize(Roles = [Roles.Administracion, Roles.Coordinacion, Roles.Jefatura])]
    public async Task<InscripcionRegistrada> RegistrarInscripcionAsync(
        RegistrarInscripcionInput input,
        PeraDbContext db,
        [Service] UsuarioActual usuarioActual,
        CancellationToken ct)
    {
        var perfil = await usuarioActual.ObtenerAsync(ct);

        var carnet = input.CarnetEstudiante.Trim();
        var periodo = input.PeriodoAcademico.Trim();

        if (string.IsNullOrWhiteSpace(carnet))
            throw new GraphQLException("El carnet es obligatorio.");

        if (string.IsNullOrWhiteSpace(periodo))
            throw new GraphQLException("El período académico es obligatorio.");

        var estudiante = await db.Estudiantes
            .AsNoTracking()
            .Include(e => e.IdCarreraNavigation)
            .SingleOrDefaultAsync(e => e.Carnet == carnet, ct);

        if (estudiante is null)
            throw new GraphQLException("El estudiante no existe.");

        if (perfil.Rol == Roles.Jefatura &&
            estudiante.IdCarreraNavigation.IdDepartamento != perfil.IdDepartamento)
        {
            throw new GraphQLException(
                "Jefatura solo puede inscribir estudiantes de su departamento.");
        }

        var asignatura = await db.Asignaturas
            .AsNoTracking()
            .SingleOrDefaultAsync(a => a.IdAsignatura == input.IdAsignatura, ct);

        if (asignatura is null)
            throw new GraphQLException("La asignatura no existe.");

        var regla = await db.ReglasUvs
            .AsNoTracking()
            .Where(r =>
                r.Vigente &&
                estudiante.CumActual >= r.CumMin &&
                estudiante.CumActual <= r.CumMax)
            .OrderBy(r => r.CumMin)
            .FirstOrDefaultAsync(ct);

        if (regla is null)
            throw new GraphQLException(
                "No existe una regla de UV vigente para el CUM del estudiante.");

        var yaExiste = await db.Inscripciones.AnyAsync(i =>
            i.CarnetEstudiante == carnet &&
            i.IdAsignatura == input.IdAsignatura &&
            i.PeriodoAcademico == periodo,
            ct);

        if (yaExiste)
            throw new GraphQLException(
                "El estudiante ya tiene registrada esa asignatura en ese período.");

        var uvActuales = await db.Inscripciones
            .Where(i =>
                i.CarnetEstudiante == carnet &&
                i.PeriodoAcademico == periodo &&
                i.Estado == "Activa")
            .SumAsync(i => (int?)i.IdAsignaturaNavigation.UnidadesValorativas, ct)
            ?? 0;

        var uvNuevas = uvActuales + asignatura.UnidadesValorativas;

        if (uvNuevas > regla.UvMax)
        {
            throw new GraphQLException(
                $"La inscripción supera el límite permitido. " +
                $"UV actuales: {uvActuales}, " +
                $"UV de la asignatura: {asignatura.UnidadesValorativas}, " +
                $"máximo permitido: {regla.UvMax}.");
        }

        await using var tx = await db.IniciarAsync(perfil.IdUsuario, ct);

        var inscripcion = new Inscripcione
        {
            CarnetEstudiante = carnet,
            IdAsignatura = input.IdAsignatura,
            PeriodoAcademico = periodo,
            FechaInscripcion = DateOnly.FromDateTime(DateTime.UtcNow),
            Estado = "Activa"
        };

        db.Inscripciones.Add(inscripcion);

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

        return new InscripcionRegistrada(
            inscripcion.IdInscripcion,
            inscripcion.CarnetEstudiante,
            inscripcion.IdAsignatura,
            inscripcion.PeriodoAcademico,
            inscripcion.FechaInscripcion,
            inscripcion.Estado,
            uvNuevas,
            regla.UvMax
        );
    }

    [Authorize(Roles = [Roles.Administracion, Roles.Coordinacion, Roles.Jefatura])]
    public async Task<EstudianteRegistrado> RegistrarEstudianteAsync(
        RegistrarEstudianteInput input,
        PeraDbContext db,
        [Service] UsuarioActual usuarioActual,
        CancellationToken ct)
    {
        var perfil = await usuarioActual.ObtenerAsync(ct);

        var carnet = input.Carnet.Trim();
        var correo = input.Correo.Trim().ToLowerInvariant();

        if (string.IsNullOrWhiteSpace(carnet))
            throw new GraphQLException("El carnet es obligatorio.");
        if (string.IsNullOrWhiteSpace(input.Nombres) || string.IsNullOrWhiteSpace(input.Apellidos))
            throw new GraphQLException("Los nombres y apellidos son obligatorios.");
        if (string.IsNullOrWhiteSpace(correo))
            throw new GraphQLException("El correo es obligatorio.");

        if (input.Clave.Length < 8)
            throw new GraphQLException("La contraseña debe tener al menos 8 caracteres.");

        if (input.CumActual < 0 || input.CumActual > 10)
            throw new GraphQLException("El CUM debe estar entre 0 y 10.");

        var carrera = await db.Carreras
            .AsNoTracking()
            .SingleOrDefaultAsync(c => c.IdCarrera == input.IdCarrera, ct);

        if (carrera is null)
            throw new GraphQLException("La carrera indicada no existe.");

        if (perfil.Rol == Roles.Jefatura &&
            carrera.IdDepartamento != perfil.IdDepartamento)
        {
            throw new GraphQLException(
                "Jefatura solo puede registrar estudiantes de su departamento.");
        }

        if (await db.Estudiantes.AnyAsync(e => e.Carnet == carnet, ct))
            throw new GraphQLException("Ya existe un estudiante con ese carnet.");

        if (await db.Usuarios.AnyAsync(u => u.Correo.ToLower() == correo, ct))
            throw new GraphQLException("Ya existe un usuario con ese correo.");

        var rolEstudiante = await db.Roles
            .SingleOrDefaultAsync(r => r.Codigo == Roles.Estudiante, ct);

        if (rolEstudiante is null)
            throw new GraphQLException("No se encontró el rol ESTUDIANTE.");

        await using var tx = await db.IniciarAsync(perfil.IdUsuario, ct);

        var nuevoUsuario = new Usuario
        {
            IdRol = rolEstudiante.IdRol,
            IdDepartamento = null,
            Nombres = input.Nombres.Trim(),
            Apellidos = input.Apellidos.Trim(),
            Correo = correo,
            ClaveHash = Claves.CrearHash(input.Clave),
            Activo = true,
            CreadoEn = DateTime.UtcNow
        };

        db.Usuarios.Add(nuevoUsuario);
        await db.SaveChangesAsync(ct);

        var estudiante = new Estudiante
        {
            Carnet = carnet,
            IdCarrera = input.IdCarrera,
            IdUsuario = nuevoUsuario.IdUsuario,
            CorreoContacto = string.IsNullOrWhiteSpace(input.CorreoContacto)
                ? null
                : input.CorreoContacto.Trim(),
            CumActual = input.CumActual,
            IntentosFallidos = 0,
            RegistradoEn = DateTime.UtcNow,
            IdUsuarioRegistra = perfil.IdUsuario
        };

        db.Estudiantes.Add(estudiante);
        await db.SaveChangesAsync(ct);

        await tx.CommitAsync(ct);

        return new EstudianteRegistrado(
            estudiante.Carnet,
            nuevoUsuario.IdUsuario,
            estudiante.IdCarrera,
            nuevoUsuario.Nombres,
            nuevoUsuario.Apellidos,
            nuevoUsuario.Correo,
            estudiante.CumActual);
    }
}
