namespace Pera.Backend.GraphQL;

public sealed record ReglaUvResumen(
    int IdRegla,
    decimal CumMin,
    decimal CumMax,
    short UvMax,
    bool Vigente
);

public sealed record AsignaturaResumen(
    int IdAsignatura,
    string Codigo,
    string Nombre,
    short UnidadesValorativas
);

public sealed record InscripcionResumen(
    long IdInscripcion,
    string CarnetEstudiante,
    string Estudiante,
    int IdAsignatura,
    string CodigoAsignatura,
    string Asignatura,
    short UnidadesValorativas,
    string PeriodoAcademico,
    DateOnly FechaInscripcion,
    string Estado
);

public sealed record DepartamentoResumen(int IdDepartamento, string Nombre, bool Activo);

public sealed record CarreraResumen(
    int IdCarrera,
    int IdDepartamento,
    string NombreCarrera
);

public sealed record UsuarioResumen(
    long IdUsuario,
    short IdRol,
    int? IdDepartamento,
    string Nombres,
    string Apellidos,
    string Correo,
    bool Activo
);

public sealed record DocenteResumen(
    long IdDocente,
    long IdUsuario,
    int IdDepartamento,
    string CodigoDocente,
    string Nombres,
    string Apellidos,
    string Correo,
    string Departamento,
    bool Activo
);

public sealed record EstudianteResumen(
    string Carnet,
    int IdCarrera,
    long IdUsuario,
    string Nombres,
    string Apellidos,
    string Correo,
    string? CorreoContacto,
    decimal CumActual,
    short IntentosFallidos,
    string Carrera,
    int IdDepartamento
);
