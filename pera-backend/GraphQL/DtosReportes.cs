namespace Pera.Backend.GraphQL;

public sealed record AsistenciaGeneralResumen(
    string PeriodoAcademico,
    int TotalParticipantes,
    int Asistieron,
    decimal PorcentajeAsistencia
);

public sealed record DashboardPeraResumen(
    string PeriodoAcademico,
    int TotalEstudiantes,
    int TotalProcesos,
    int Aprobados,
    int Reprobados,
    int EnCurso,
    decimal PromedioNotaFinal,
    decimal TasaAprobacion,
    decimal PorcentajeAsistencia
);
