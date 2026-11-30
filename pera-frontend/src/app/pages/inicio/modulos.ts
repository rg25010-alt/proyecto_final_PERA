import { Rol } from '../login/acceso';

export interface Modulo {
  titulo: string;
  ruta: string;
}

export interface InicioRol {
  titulo: string;
  resumen: string;
  modulos: Modulo[];
}

const estudiantes: Modulo = { titulo: 'Listado de estudiantes', ruta: 'estudiantes' };
const calendario: Modulo = { titulo: 'Calendario', ruta: 'calendario' };
const notificaciones: Modulo = { titulo: 'Notificaciones', ruta: 'notificaciones' };
const egreso: Modulo = { titulo: 'Habilitación de egreso', ruta: 'habilitacion-egreso' };

/** Mapa único de módulos por rol: lo consumen /inicio y el menú lateral. */
export const inicioPorRol: Record<Rol, InicioRol> = {
  AdministracionAcademica: {
    titulo: 'Administración Académica',
    resumen: 'Registrá expedientes, consultá los datos académicos y revisá los trámites de egreso.',
    modulos: [
      { titulo: 'Registrar expediente', ruta: 'expediente-formulario' },
      estudiantes,
      egreso,
      notificaciones,
    ],
  },
  CoordinacionPERA: {
    titulo: 'Coordinación PERA',
    resumen: 'Consultá los expedientes, asigná tutores y revisá las alertas de seguimiento.',
    modulos: [
      estudiantes,
      { titulo: 'Asignar tutores', ruta: 'asignacion-tutores' },
      notificaciones,
    ],
  },
  Jefatura: {
    titulo: 'Jefatura',
    resumen: 'Revisá los estudiantes, docentes y resultados de tu departamento.',
    modulos: [
      estudiantes,
      { titulo: 'Administrar docentes', ruta: 'docentes' },
      { titulo: 'Reportes', ruta: 'reportes' },
      egreso,
      notificaciones,
    ],
  },
  DocenteTutor: {
    titulo: 'Docente Tutor',
    resumen: 'Consultá los estudiantes autorizados y organizá las sesiones de tutoría.',
    modulos: [
      estudiantes,
      calendario,
      { titulo: 'Programar sesión', ruta: 'sesion-formulario' },
      { titulo: 'Seguimiento de tutorías', ruta: 'seguimiento' },
      notificaciones,
    ],
  },
  Estudiante: {
    titulo: 'Estudiante',
    resumen: 'Consultá tu estado académico, tus tutores y las sesiones programadas.',
    modulos: [
      { titulo: 'Mi PERA', ruta: 'mi-pera' },
      calendario,
      notificaciones,
    ],
  },
};
