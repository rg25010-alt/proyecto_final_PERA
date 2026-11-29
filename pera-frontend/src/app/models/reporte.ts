export interface DashboardPera {
  periodoAcademico: string;
  totalEstudiantes: number;
  totalProcesos: number;
  aprobados: number;
  reprobados: number;
  enCurso: number;
  promedioNotaFinal: number;
  tasaAprobacion: number;
  porcentajeAsistencia: number;
}

export interface AsistenciaGeneral {
  periodoAcademico: string;
  totalParticipantes: number;
  asistieron: number;
  porcentajeAsistencia: number;
}
