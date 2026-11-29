namespace Pera.Backend.GraphQL;

public sealed record RegistrarHabilitacionEgresoInput(
    long IdAsignacion,
    bool Habilitado,
    string? Observacion
);

public sealed record SolicitudHabilitacionResumen(
    long IdAsignacion,
    string Carnet,
    string Nombres,
    string Apellidos,
    string Carrera,
    decimal CumActual,
    decimal? NotaFinal,
    string PeriodoAcademico,
    bool? Habilitado,
    string? Observacion,
    DateTime? RegistradoEn
);

public sealed record HabilitacionEgresoGrabada(
    long IdAsignacion,
    bool Habilitado,
    string? Observacion,
    DateTime RegistradoEn
);
