import { Injectable, inject } from '@angular/core';
import { Observable, map, switchMap } from 'rxjs';

import { ServicioGraphQL } from './graphql';

export interface TutorMiPera {
  nombre: string;
  asignatura: string;
  departamento: string;
  activo: boolean;
  fechaAsignacion: string;
}

export interface SesionMiPera {
  idSesion: number;
  fecha: string;
  actividad: string;
  detalle: string;
  estado: string;
}

export interface ResumenMiPera {
  estudiante: {
    nombre: string;
    carnet: string;
    carrera: string;
    correo: string;
    cum: number;
    uvAprobadas: number;
    uvInscritas: number;
    estado: string;
    topeUv: number | null;
  };
  tutores: TutorMiPera[];
  historial: SesionMiPera[];
}

interface DatosMiPera {
  miPerfil: {
    idUsuario: string;
    rol: string;
  };
  miExpediente: {
    carnet: string;
    nombres: string;
    apellidos: string;
    correo: string;
    cumActual: number;
    nombreCarrera: string;
  } | null;
  inscripciones: {
    carnetEstudiante: string;
    asignatura: string;
    unidadesValorativas: number;
    periodoAcademico: string;
    estado: string;
  }[];
  asignacionesTutoria: {
    estadoPera: string;
  }[];
  reglasUv: {
    cumMin: number;
    cumMax: number;
    uvMax: number;
    vigente: boolean;
  }[];
  sesionesTutoria: {
    idSesion: string;
    fechaInicio: string;
    modalidad: string;
    estadoSesion: string;
    cantidadParticipantes: number;
  }[];
}

interface DatosTutores {
  tutoresAsignados: {
    nombres: string;
    apellidos: string;
    departamento: string;
    areaRefuerzo: string;
    activo: boolean;
    fechaAsignacion: string;
  }[];
}

@Injectable({ providedIn: 'root' })
export class ServicioMiPera {

  private readonly graph = inject(ServicioGraphQL);

  consultar(): Observable<ResumenMiPera> {

    const base = `
      query MiPera {
        miPerfil { idUsuario rol }
        miExpediente {
          carnet nombres apellidos correo cumActual nombreCarrera
        }
        inscripciones {
          carnetEstudiante asignatura unidadesValorativas
          periodoAcademico estado
        }
        asignacionesTutoria { estadoPera }
        reglasUv { cumMin cumMax uvMax vigente }
        sesionesTutoria {
          idSesion fechaInicio modalidad estadoSesion cantidadParticipantes
        }
      }
    `;

    return this.graph.post<DatosMiPera>(base).pipe(
      switchMap(datos => {

        const expediente = datos.miExpediente;

        if (!expediente) {
          throw new Error(
            `No se encontró un expediente vinculado a tu usuario ` +
            `(${datos.miPerfil.idUsuario}).`
          );
        }

        return this.graph.post<DatosTutores>(
          `query TutoresMiPera($carnet: String!) {
            tutoresAsignados(carnet: $carnet) {
              nombres apellidos departamento areaRefuerzo
              activo fechaAsignacion
            }
          }`,
          { carnet: expediente.carnet },
        ).pipe(
          map(tutores => this.mapear(datos, tutores.tutoresAsignados))
        );
      })
    );
  }

  private mapear(
    datos: DatosMiPera,
    tutoresAsignados: DatosTutores['tutoresAsignados']
  ): ResumenMiPera {

    const expediente = datos.miExpediente!;
    const cum = Number(expediente.cumActual);
    const regla = datos.reglasUv.find(r =>
      r.vigente && cum >= r.cumMin && cum <= r.cumMax
    );

    const periodoActual = [...datos.inscripciones]
      .map(i => i.periodoAcademico)
      .sort()
      .pop();

    const uvInscritas = datos.inscripciones
      .filter(i =>
        i.estado === 'Activa' &&
        (!periodoActual || i.periodoAcademico === periodoActual)
      )
      .reduce((total, i) => total + Number(i.unidadesValorativas || 0), 0);

    const uvAprobadas = datos.inscripciones
      .filter(i => ['Aprobada', 'Aprobado', 'Finalizada'].includes(i.estado))
      .reduce((total, i) => total + Number(i.unidadesValorativas || 0), 0);

    const estado = datos.asignacionesTutoria.find(a => a.estadoPera === 'En Curso')?.estadoPera
      ?? datos.asignacionesTutoria[0]?.estadoPera
      ?? 'Sin asignación activa';

    return {
      estudiante: {
        nombre: `${expediente.nombres} ${expediente.apellidos}`.trim(),
        carnet: expediente.carnet,
        carrera: expediente.nombreCarrera,
        correo: expediente.correo,
        cum,
        uvAprobadas,
        uvInscritas,
        estado,
        topeUv: regla ? Number(regla.uvMax) : null
      },
      tutores: tutoresAsignados.map(t => ({
        nombre: `${t.nombres} ${t.apellidos}`.trim(),
        asignatura: t.areaRefuerzo,
        departamento: t.departamento,
        activo: t.activo,
        fechaAsignacion: t.fechaAsignacion
      })),
      historial: datos.sesionesTutoria.map(s => ({
        idSesion: Number(s.idSesion),
        fecha: s.fechaInicio,
        actividad: `Tutoría (${s.modalidad})`,
        detalle: `${s.estadoSesion} · ${s.cantidadParticipantes} participantes`,
        estado: s.estadoSesion
      }))
    };
  }
}
