namespace Pera.Backend.GraphQL;

public sealed record CrearDocenteInput(
    string Nombres,
    string Apellidos,
    string Correo,
    string Clave,
    string CodigoDocente
);

public sealed record EditarDocenteInput(
    long IdDocente,
    string Nombres,
    string Apellidos,
    string Correo,
    string CodigoDocente,
    bool Activo
);
