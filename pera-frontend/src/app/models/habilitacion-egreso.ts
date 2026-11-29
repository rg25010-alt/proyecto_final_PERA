export interface SolicitudHabilitacion {
  idAsignacion: number;
  carnet: string;
  nombres: string;
  apellidos: string;
  carrera: string;
  cumActual: number;
  notaFinal: number | null;
  periodoAcademico: string;
  habilitado: boolean | null;
  observacion: string | null;
  registradoEn: string | null;
}

export interface RegistroHabilitacion {
  idAsignacion: number;
  habilitado: boolean;
  observacion: string | null;
  registradoEn: string;
}
