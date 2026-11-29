import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Docente } from '../../models/docente';
import { ServicioDocentes } from '../../services/docentes';

@Component({
  selector: 'app-docentes',
  imports: [CommonModule, FormsModule],
  templateUrl: './docentes.html',
  styleUrl: './docentes.scss'
})
export class Docentes implements OnInit {
  private readonly api = inject(ServicioDocentes);

  docentes: Docente[] = [];
  busqueda = '';
  filtroEstado = 'Todos';
  editandoId = 0;
  editandoActivo = true;
  mensaje = '';
  error = '';
  cargando = true;
  guardando = false;

  formulario = {
    nombres: '',
    apellidos: '',
    correo: '',
    clave: '',
    codigoDocente: ''
  };

  ngOnInit(): void {
    this.cargar();
  }

  cargar(): void {
    this.cargando = true;
    this.api.listar().subscribe({
      next: datos => {
        this.docentes = datos;
        this.cargando = false;
      },
      error: (e: unknown) => {
        this.error = e instanceof Error ? e.message : 'No se pudieron cargar los docentes.';
        this.cargando = false;
      }
    });
  }

  docentesFiltrados(): Docente[] {
    const texto = this.busqueda.trim().toLowerCase();

    return this.docentes.filter(docente => {
      const coincideTexto =
        `${docente.nombres} ${docente.apellidos}`.toLowerCase().includes(texto) ||
        docente.correo.toLowerCase().includes(texto);
      const coincideEstado = this.filtroEstado === 'Todos' ||
        (this.filtroEstado === 'Activos' && docente.activo) ||
        (this.filtroEstado === 'Inactivos' && !docente.activo);

      return coincideTexto && coincideEstado;
    });
  }

  totalActivos(): number {
    return this.docentes.filter(docente => docente.activo).length;
  }

  limpiarFormulario(): void {
    this.formulario = {
      nombres: '', apellidos: '', correo: '', clave: '', codigoDocente: ''
    };
    this.editandoId = 0;
    this.editandoActivo = true;
    this.error = '';
  }

  guardarDocente(): void {
    this.error = '';
    this.mensaje = '';

    const { nombres, apellidos, correo, clave, codigoDocente } = this.formulario;

    if (!nombres.trim() || !apellidos.trim() || !correo.trim() || !codigoDocente.trim()) {
      this.error = 'Completa nombres, apellidos, correo y código de docente.';
      return;
    }

    if (!correo.includes('@')) {
      this.error = 'Escribe un correo válido.';
      return;
    }

    if (this.editandoId === 0 && clave.trim().length < 8) {
      this.error = 'La clave debe tener al menos 8 caracteres.';
      return;
    }

    this.guardando = true;

    const peticion = this.editandoId === 0
      ? this.api.crear({
          nombres: nombres.trim(),
          apellidos: apellidos.trim(),
          correo: correo.trim(),
          clave: clave.trim(),
          codigoDocente: codigoDocente.trim()
        })
      : this.api.editar({
          idDocente: this.editandoId,
          nombres: nombres.trim(),
          apellidos: apellidos.trim(),
          correo: correo.trim(),
          codigoDocente: codigoDocente.trim(),
          activo: this.editandoActivo
        });

    peticion.subscribe({
      next: () => {
        this.guardando = false;
        this.mensaje = this.editandoId === 0
          ? 'Docente registrado correctamente.'
          : 'Datos del docente actualizados.';
        this.limpiarFormulario();
        this.cargar();
      },
      error: (e: unknown) => {
        this.guardando = false;
        this.error = e instanceof Error ? e.message : 'No se pudo guardar el docente.';
      }
    });
  }

  editarDocente(docente: Docente): void {
    this.editandoId = docente.idDocente;
    this.editandoActivo = docente.activo;
    this.formulario = {
      nombres: docente.nombres,
      apellidos: docente.apellidos,
      correo: docente.correo,
      clave: '',
      codigoDocente: docente.codigoDocente
    };
    this.error = '';
    this.mensaje = '';
  }

  cambiarEstado(docente: Docente): void {
    this.error = '';
    this.mensaje = '';

    this.api.cambiarEstado(docente.idDocente, !docente.activo).subscribe({
      next: actualizado => {
        if (actualizado) {
          docente.activo = !docente.activo;
          this.mensaje = docente.activo ? 'Docente activado.' : 'Docente desactivado.';
        } else {
          this.error = 'No se pudo cambiar el estado del docente.';
        }
      },
      error: (e: unknown) => {
        this.error = e instanceof Error ? e.message : 'No se pudo cambiar el estado del docente.';
      }
    });
  }
}
