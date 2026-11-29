export interface Docente {
  idDocente: number;
  idUsuario: number;
  nombres: string;
  apellidos: string;
  correo: string;
  codigoDocente: string;
  departamento: string;
  activo: boolean;
}

export interface NuevoDocente {
  nombres: string;
  apellidos: string;
  correo: string;
  clave: string;
  codigoDocente: string;
}

export interface EdicionDocente {
  idDocente: number;
  nombres: string;
  apellidos: string;
  correo: string;
  codigoDocente: string;
  activo: boolean;
}
