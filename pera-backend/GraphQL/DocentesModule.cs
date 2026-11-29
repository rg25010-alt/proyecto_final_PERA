using HotChocolate.Authorization;
using HotChocolate.Types;
using Microsoft.EntityFrameworkCore;
using Pera.Backend.Datos;
using Pera.Backend.Modelos;
using Pera.Backend.Seguridad;

namespace Pera.Backend.GraphQL;

[ExtendObjectType(typeof(Query))]
public sealed class DocentesQueries
{
    [Authorize(Roles = [Roles.Administracion, Roles.Coordinacion, Roles.Jefatura, Roles.Docente])]
    public async Task<List<DocenteResumen>> GetDocentes(
        PeraDbContext db,
        [Service] UsuarioActual usuario,
        CancellationToken ct)
    {
        var perfil = await usuario.ObtenerAsync(ct);

        var consulta = db.Docentes
            .AsNoTracking()
            .Include(d => d.IdUsuarioNavigation)
            .Include(d => d.IdDepartamentoNavigation)
            .AsQueryable();

        if (perfil.Rol is Roles.Jefatura or Roles.Docente)
            consulta = consulta.Where(d => d.IdDepartamento == perfil.IdDepartamento);

        return await consulta
            .OrderBy(d => d.IdDocente)
            .Select(d => new DocenteResumen(
                d.IdDocente,
                d.IdUsuario,
                d.IdDepartamento,
                d.CodigoDocente,
                d.IdUsuarioNavigation.Nombres,
                d.IdUsuarioNavigation.Apellidos,
                d.IdUsuarioNavigation.Correo,
                d.IdDepartamentoNavigation.Nombre,
                d.Activo
            ))
            .ToListAsync(ct);
    }
}

[ExtendObjectType(typeof(Mutation))]
public sealed class DocentesMutations
{
    [Authorize(Roles = [Roles.Jefatura])]
    public async Task<bool> CambiarEstadoDocenteAsync(long idDocente, bool activo,
        PeraDbContext db, [Service] UsuarioActual usuario, CancellationToken ct)
    {
        var perfil = await usuario.ObtenerAsync(ct);
        await using var tx = await db.IniciarAsync(perfil.IdUsuario, ct);
        var filas = await db.Docentes
            .Where(d => d.IdDocente == idDocente && db.Usuarios.Any(u =>
                u.IdUsuario == perfil.IdUsuario && u.Activo && u.IdRolNavigation.Codigo == Roles.Jefatura &&
                u.IdDepartamento == d.IdDepartamento))
            .ExecuteUpdateAsync(s => s.SetProperty(d => d.Activo, activo), ct);
        await tx.CommitAsync(ct);
        return filas == 1;
    }

    [Authorize(Roles = [Roles.Jefatura])]
    public async Task<DocenteResumen> CrearDocenteAsync(
        CrearDocenteInput input,
        PeraDbContext db,
        [Service] UsuarioActual usuarioActual,
        CancellationToken ct)
    {
        var perfil = await usuarioActual.ObtenerAsync(ct);

        if (perfil.IdDepartamento is not int idDepartamento)
            throw new GraphQLException("La jefatura no tiene un departamento asignado.");

        var nombres = ValidarTexto(input.Nombres, "Los nombres");
        var apellidos = ValidarTexto(input.Apellidos, "Los apellidos");
        var correo = ValidarTexto(input.Correo, "El correo").ToLowerInvariant();

        if (!correo.Contains('@'))
            throw new GraphQLException("El correo del docente no es válido.");

        if (input.Clave.Trim().Length < 8)
            throw new GraphQLException("La clave debe tener al menos 8 caracteres.");

        var codigoDocente = ValidarTexto(input.CodigoDocente, "El código de docente");

        var idRol = await db.Roles
            .Where(r => r.Codigo == Roles.Docente)
            .Select(r => (short?)r.IdRol)
            .SingleOrDefaultAsync(ct)
            ?? throw new GraphQLException("No existe el rol DOCENTE.");

        if (await db.Usuarios.AnyAsync(u => u.Correo.ToLower() == correo, ct))
            throw new GraphQLException("Ya existe un usuario con ese correo.");

        if (await db.Docentes.AnyAsync(d => d.CodigoDocente == codigoDocente, ct))
            throw new GraphQLException("Ya existe un docente con ese código.");

        await using var tx = await db.IniciarAsync(perfil.IdUsuario, ct);

        var usuario = new Usuario
        {
            IdRol = idRol,
            IdDepartamento = idDepartamento,
            Nombres = nombres,
            Apellidos = apellidos,
            Correo = correo,
            ClaveHash = Claves.CrearHash(input.Clave.Trim()),
            Activo = true,
            CreadoEn = DateTime.UtcNow
        };

        db.Usuarios.Add(usuario);

        try
        {
            await db.SaveChangesAsync(ct);

            var docente = new Docente
            {
                IdUsuario = usuario.IdUsuario,
                IdDepartamento = idDepartamento,
                CodigoDocente = codigoDocente,
                Activo = true,
                CreadoEn = DateTime.UtcNow
            };

            db.Docentes.Add(docente);
            await db.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);

            return await ObtenerResumenAsync(db, docente.IdDocente, ct);
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is Npgsql.PostgresException pg && pg.SqlState == "23505")
        {
            await tx.RollbackAsync(ct);
            throw new GraphQLException("El correo o el código de docente ya está registrado.");
        }
    }

    [Authorize(Roles = [Roles.Jefatura])]
    public async Task<DocenteResumen> EditarDocenteAsync(
        EditarDocenteInput input,
        PeraDbContext db,
        [Service] UsuarioActual usuarioActual,
        CancellationToken ct)
    {
        var perfil = await usuarioActual.ObtenerAsync(ct);

        var docente = await db.Docentes
            .Include(d => d.IdUsuarioNavigation)
            .SingleOrDefaultAsync(d => d.IdDocente == input.IdDocente, ct)
            ?? throw new GraphQLException("El docente indicado no existe.");

        if (perfil.IdDepartamento is not int idDepartamento ||
            docente.IdDepartamento != idDepartamento)
        {
            throw new GraphQLException(
                "Jefatura solo puede editar docentes de su departamento.");
        }

        var nombres = ValidarTexto(input.Nombres, "Los nombres");
        var apellidos = ValidarTexto(input.Apellidos, "Los apellidos");
        var correo = ValidarTexto(input.Correo, "El correo").ToLowerInvariant();

        if (!correo.Contains('@'))
            throw new GraphQLException("El correo del docente no es válido.");

        var codigoDocente = ValidarTexto(input.CodigoDocente, "El código de docente");

        if (await db.Usuarios.AnyAsync(u => u.Correo.ToLower() == correo &&
                                            u.IdUsuario != docente.IdUsuario, ct))
        {
            throw new GraphQLException("Ya existe un usuario con ese correo.");
        }

        if (await db.Docentes.AnyAsync(d => d.CodigoDocente == codigoDocente &&
                                            d.IdDocente != docente.IdDocente, ct))
        {
            throw new GraphQLException("Ya existe un docente con ese código.");
        }

        await using var tx = await db.IniciarAsync(perfil.IdUsuario, ct);

        docente.IdUsuarioNavigation.Nombres = nombres;
        docente.IdUsuarioNavigation.Apellidos = apellidos;
        docente.IdUsuarioNavigation.Correo = correo;
        docente.IdUsuarioNavigation.Activo = input.Activo;
        docente.CodigoDocente = codigoDocente;
        docente.Activo = input.Activo;

        try
        {
            await db.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is Npgsql.PostgresException pg && pg.SqlState == "23505")
        {
            await tx.RollbackAsync(ct);
            throw new GraphQLException("El correo o el código de docente ya está registrado.");
        }

        return await ObtenerResumenAsync(db, docente.IdDocente, ct);
    }

    private static string ValidarTexto(string valor, string etiqueta)
    {
        var texto = valor.Trim();

        if (texto.Length == 0)
            throw new GraphQLException($"{etiqueta} no puede estar vacío.");

        return texto;
    }

    private static async Task<DocenteResumen> ObtenerResumenAsync(
        PeraDbContext db, long idDocente, CancellationToken ct) =>
        await db.Docentes
            .AsNoTracking()
            .Where(d => d.IdDocente == idDocente)
            .Select(d => new DocenteResumen(
                d.IdDocente,
                d.IdUsuario,
                d.IdDepartamento,
                d.CodigoDocente,
                d.IdUsuarioNavigation.Nombres,
                d.IdUsuarioNavigation.Apellidos,
                d.IdUsuarioNavigation.Correo,
                d.IdDepartamentoNavigation.Nombre,
                d.Activo
            ))
            .SingleAsync(ct);
}
