import { inject, Injectable } from '@angular/core';
import { map, Observable } from 'rxjs';
import { AsistenciaGeneral, DashboardPera } from '../models/reporte';
import { ServicioGraphQL } from './graphql';

interface DatosDashboard {
  dashboardPera: DashboardPera;
}

interface DatosAsistencia {
  asistenciaGeneral: AsistenciaGeneral;
}

@Injectable({ providedIn: 'root' })
export class ServicioReportes {
  private readonly graph = inject(ServicioGraphQL);

  dashboard(periodoAcademico?: string): Observable<DashboardPera> {
    return this.graph.post<DatosDashboard>(`
      query Dashboard($periodo: String) {
        dashboardPera(periodoAcademico: $periodo) {
          periodoAcademico
          totalEstudiantes
          totalProcesos
          aprobados
          reprobados
          enCurso
          promedioNotaFinal
          tasaAprobacion
          porcentajeAsistencia
        }
      }
    `, { periodo: periodoAcademico?.trim() || null }).pipe(
      map(datos => datos.dashboardPera)
    );
  }

  asistenciaGeneral(periodoAcademico?: string): Observable<AsistenciaGeneral> {
    return this.graph.post<DatosAsistencia>(`
      query AsistenciaGeneral($periodo: String) {
        asistenciaGeneral(periodoAcademico: $periodo) {
          periodoAcademico
          totalParticipantes
          asistieron
          porcentajeAsistencia
        }
      }
    `, { periodo: periodoAcademico?.trim() || null }).pipe(
      map(datos => datos.asistenciaGeneral)
    );
  }
}
