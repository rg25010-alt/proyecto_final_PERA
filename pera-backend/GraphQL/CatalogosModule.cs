using HotChocolate.Authorization;
using HotChocolate.Types;
using Microsoft.EntityFrameworkCore;
using Pera.Backend.Datos;
using Pera.Backend.Seguridad;

namespace Pera.Backend.GraphQL;

[ExtendObjectType(typeof(Query))]
public sealed class CatalogosQueries
{
    [Authorize(Roles = [Roles.Administracion, Roles.Coordinacion, Roles.Jefatura, Roles.Docente])]
    public async Task<List<DepartamentoResumen>> GetDepartamentos(PeraDbContext db,
        [Service] UsuarioActual usuario, CancellationToken ct)
    {
        var perfil = await usuario.ObtenerAsync(ct);
        var consulta = db.Departamentos.AsNoTracking();
        if (perfil.Rol is Roles.Jefatura or Roles.Docente)
            consulta = consulta.Where(d => d.IdDepartamento == perfil.IdDepartamento);

        return await consulta.OrderBy(d => d.IdDepartamento)
            .Select(d => new DepartamentoResumen(d.IdDepartamento, d.Nombre, d.Activo)).ToListAsync(ct);
    }

    [Authorize(Roles = [Roles.Administracion, Roles.Coordinacion, Roles.Jefatura, Roles.Docente])]
    public async Task<List<CarreraResumen>> GetCarreras(
        PeraDbContext db,
        [Service] UsuarioActual usuario,
        CancellationToken ct)
    {
        var perfil = await usuario.ObtenerAsync(ct);

        var consulta = db.Carreras.AsNoTracking();

        if (perfil.Rol is Roles.Jefatura or Roles.Docente)
            consulta = consulta.Where(c => c.IdDepartamento == perfil.IdDepartamento);

        return await consulta
            .OrderBy(c => c.IdCarrera)
            .Select(c => new CarreraResumen(
                c.IdCarrera,
                c.IdDepartamento,
                c.NombreCarrera
            ))
            .ToListAsync(ct);
    }

    [Authorize(Roles = [Roles.Administracion, Roles.Coordinacion, Roles.Jefatura])]
    public async Task<List<UsuarioResumen>> GetUsuarios(
        PeraDbContext db,
        [Service] UsuarioActual usuario,
        CancellationToken ct)
    {
        var perfil = await usuario.ObtenerAsync(ct);

        var consulta = db.Usuarios.AsNoTracking();

        if (perfil.Rol == Roles.Jefatura)
            consulta = consulta.Where(u => u.IdDepartamento == perfil.IdDepartamento);

        return await consulta
            .OrderBy(u => u.IdUsuario)
            .Select(u => new UsuarioResumen(
                u.IdUsuario,
                u.IdRol,
                u.IdDepartamento,
                u.Nombres,
                u.Apellidos,
                u.Correo,
                u.Activo
            ))
            .ToListAsync(ct);
    }

    [Authorize(Roles = [
        Roles.Administracion,
        Roles.Coordinacion,
        Roles.Jefatura,
        Roles.Docente,
        Roles.Estudiante
    ])]
    public async Task<List<ReglaUvResumen>> GetReglasUv(
        PeraDbContext db,
        CancellationToken ct)
    {
        return await db.ReglasUvs
            .AsNoTracking()
            .OrderBy(r => r.CumMin)
            .Select(r => new ReglaUvResumen(
                r.IdRegla,
                r.CumMin,
                r.CumMax,
                r.UvMax,
                r.Vigente
            ))
            .ToListAsync(ct);
    }

    [Authorize(Roles = [
        Roles.Administracion,
        Roles.Coordinacion,
        Roles.Jefatura,
        Roles.Docente,
        Roles.Estudiante
    ])]
    public async Task<List<AsignaturaResumen>> GetAsignaturas(
        PeraDbContext db,
        CancellationToken ct)
    {
        return await db.Asignaturas
            .AsNoTracking()
            .OrderBy(a => a.Codigo)
            .Select(a => new AsignaturaResumen(
                a.IdAsignatura,
                a.Codigo,
                a.Nombre,
                a.UnidadesValorativas
            ))
            .ToListAsync(ct);
    }
}
