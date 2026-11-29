import { inject, Injectable } from '@angular/core';
import { map, Observable } from 'rxjs';
import { Docente, EdicionDocente, NuevoDocente } from '../models/docente';
import { ServicioGraphQL } from './graphql';

const CAMPOS = `
  idDocente
  idUsuario
  nombres
  apellidos
  correo
  codigoDocente
  departamento
  activo
`;

interface DatosLista {
  docentes: Docente[];
}

interface DatosGuardado {
  crearDocente?: Docente;
  editarDocente?: Docente;
}

@Injectable({ providedIn: 'root' })
export class ServicioDocentes {
  private readonly graph = inject(ServicioGraphQL);

  listar(): Observable<Docente[]> {
    return this.graph.post<DatosLista>(`
      query Docentes {
        docentes { ${CAMPOS} }
      }
    `).pipe(map(datos => datos.docentes));
  }

  crear(docente: NuevoDocente): Observable<Docente> {
    return this.graph.post<DatosGuardado>(`
      mutation CrearDocente($input: CrearDocenteInput!) {
        crearDocente(input: $input) { ${CAMPOS} }
      }
    `, { input: docente }).pipe(map(datos => datos.crearDocente!));
  }

  editar(docente: EdicionDocente): Observable<Docente> {
    return this.graph.post<DatosGuardado>(`
      mutation EditarDocente($input: EditarDocenteInput!) {
        editarDocente(input: $input) { ${CAMPOS} }
      }
    `, { input: docente }).pipe(map(datos => datos.editarDocente!));
  }

  cambiarEstado(idDocente: number, activo: boolean): Observable<boolean> {
    return this.graph.post<{ cambiarEstadoDocente: boolean }>(`
      mutation CambiarEstadoDocente($idDocente: Long!, $activo: Boolean!) {
        cambiarEstadoDocente(idDocente: $idDocente, activo: $activo)
      }
    `, { idDocente, activo }).pipe(map(datos => datos.cambiarEstadoDocente));
  }
}
