import { inject, Injectable } from '@angular/core';
import { map, Observable } from 'rxjs';
import {
  RegistroHabilitacion,
  SolicitudHabilitacion,
} from '../models/habilitacion-egreso';
import { ServicioGraphQL } from './graphql';

@Injectable({ providedIn: 'root' })
export class ServicioHabilitacionEgreso {
  private readonly graph = inject(ServicioGraphQL);

  listar(): Observable<SolicitudHabilitacion[]> {
    return this.graph.post<{ solicitudesHabilitacionEgreso: SolicitudHabilitacion[] }>(`
      query SolicitudesHabilitacion {
        solicitudesHabilitacionEgreso {
          idAsignacion
          carnet
          nombres
          apellidos
          carrera
          cumActual
          notaFinal
          periodoAcademico
          habilitado
          observacion
          registradoEn
        }
      }
    `).pipe(
      map(datos => datos.solicitudesHabilitacionEgreso)
    );
  }

  registrar(input: {
    idAsignacion: number;
    habilitado: boolean;
    observacion: string;
  }): Observable<RegistroHabilitacion> {
    return this.graph.post<{ registrarHabilitacionEgreso: RegistroHabilitacion }>(`
      mutation RegistrarHabilitacion($input: RegistrarHabilitacionEgresoInput!) {
        registrarHabilitacionEgreso(input: $input) {
          idAsignacion
          habilitado
          observacion
          registradoEn
        }
      }
    `, { input }).pipe(
      map(datos => datos.registrarHabilitacionEgreso)
    );
  }
}
