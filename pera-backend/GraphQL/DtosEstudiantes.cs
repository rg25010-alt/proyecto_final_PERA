namespace Pera.Backend.GraphQL;

public sealed record RegistrarEstudianteInput(
    string Carnet,
    int IdCarrera,
    string Nombres,
    string Apellidos,
    string Correo,
    string Clave,
    string? CorreoContacto,
    decimal CumActual
);

public sealed record EstudianteRegistrado(
    string Carnet,
    long IdUsuario,
    int IdCarrera,
    string Nombres,
    string Apellidos,
    string Correo,
    decimal CumActual
);

/// <summary>
/// Expediente propio del estudiante autenticado. Expone únicamente los datos
/// del usuario del token, sin permitir consultar el catálogo general.
/// </summary>
public sealed record MiExpedienteResumen(
    string Carnet,
    long IdUsuario,
    int IdCarrera,
    string Nombres,
    string Apellidos,
    string Correo,
    string? CorreoContacto,
    decimal CumActual,
    short IntentosFallidos,
    string NombreCarrera,
    int IdDepartamento
);

public sealed record RegistrarInscripcionInput(
    string CarnetEstudiante,
    int IdAsignatura,
    string PeriodoAcademico
);

public sealed record InscripcionRegistrada(
    long IdInscripcion,
    string CarnetEstudiante,
    int IdAsignatura,
    string PeriodoAcademico,
    DateOnly FechaInscripcion,
    string Estado,
    int UvAcumuladas,
    int UvMaxPermitidas
);
