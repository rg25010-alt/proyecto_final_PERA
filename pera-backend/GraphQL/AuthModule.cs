using HotChocolate.Authorization;
using HotChocolate.Types;
using Pera.Backend.Seguridad;

namespace Pera.Backend.GraphQL;

[ExtendObjectType(typeof(Query))]
public sealed class AuthQueries
{
    [Authorize(Roles = [Roles.Administracion, Roles.Coordinacion, Roles.Jefatura, Roles.Docente, Roles.Estudiante])]
    public Task<PerfilActual> MiPerfilAsync([Service] UsuarioActual usuario, CancellationToken ct)
        => usuario.ObtenerAsync(ct);
}

[ExtendObjectType(typeof(Mutation))]
public sealed class AuthMutations
{
    public Task<bool> LogoutAsync(string token, [Service] ServicioAcceso acceso,
        CancellationToken cancellationToken) => acceso.CerrarSesionAsync(token, cancellationToken);

    public async Task<SesionEmitida> RefreshTokenAsync(string token,
        [Service] ServicioAcceso acceso, CancellationToken cancellationToken)
    {
        var sesion = await acceso.RenovarAsync(token, cancellationToken);
        return sesion ?? throw new GraphQLException(ErrorBuilder.New()
            .SetMessage("El token de renovación ya no es válido.")
            .SetCode("REFRESH_TOKEN_INVALIDO").Build());
    }

    public async Task<SesionEmitida> LoginAsync(string correo, string clave,
        [Service] ServicioAcceso acceso, CancellationToken cancellationToken)
    {
        var sesion = await acceso.IngresarAsync(correo, clave, cancellationToken);
        return sesion ?? throw new GraphQLException("Correo o contraseña incorrectos.");
    }
}
