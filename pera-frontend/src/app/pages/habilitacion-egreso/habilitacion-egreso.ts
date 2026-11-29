import { Component, computed, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Acceso } from '../login/acceso';
import { SolicitudHabilitacion } from '../../models/habilitacion-egreso';
import { ServicioHabilitacionEgreso } from '../../services/habilitacion-egreso';

@Component({
  selector: 'app-habilitacion-egreso',
  imports: [CommonModule],
  templateUrl: './habilitacion-egreso.html',
  styleUrl: './habilitacion-egreso.scss',
})
export class HabilitacionEgreso implements OnInit {
  private readonly acceso = inject(Acceso);
  private readonly api = inject(ServicioHabilitacionEgreso);

  readonly rol = computed(() => this.acceso.perfil()?.rol ?? '');
  readonly puedeRegistrar = computed(() => this.rol() === 'Jefatura');
  readonly permitido = computed(() =>
    this.rol() === 'Jefatura' || this.rol() === 'AdministracionAcademica');

  readonly buscar = signal('');
  readonly filtro = signal('Todos');
  readonly seleccion = signal<number | null>(null);
  readonly mensaje = signal('');
  readonly error = signal('');
  readonly observacion = signal('');
  readonly habilitado = signal(true);
  readonly solicitudes = signal<SolicitudHabilitacion[]>([]);
  readonly cargando = signal(true);

  ngOnInit(): void {
    if (this.permitido()) this.cargar();
  }

  cargar(): void {
    this.cargando.set(true);
    this.api.listar().subscribe({
      next: datos => {
        this.solicitudes.set(datos);
        this.cargando.set(false);
      },
      error: (e: unknown) => {
        this.error.set(e instanceof Error ? e.message : 'No se pudieron cargar las solicitudes.');
        this.cargando.set(false);
      }
    });
  }

  estado(solicitud: SolicitudHabilitacion): string {
    if (solicitud.habilitado === true) return 'Habilitado';
    if (solicitud.habilitado === false) return 'Sin habilitar';
    return 'Pendiente';
  }

  readonly resultados = computed(() => {
    const texto = this.buscar().trim().toLowerCase();

    return this.solicitudes().filter(s => {
      const nombre = `${s.nombres} ${s.apellidos}`.toLowerCase();
      const coincideTexto = s.carnet.toLowerCase().includes(texto) || nombre.includes(texto);
      const filtro = this.filtro();

      return coincideTexto &&
        (filtro === 'Todos' || filtro === this.estado(s));
    });
  });

  readonly totalHabilitados = computed(() =>
    this.solicitudes().filter(s => s.habilitado === true).length);

  readonly totalPendientes = computed(() =>
    this.solicitudes().filter(s => s.habilitado === null).length);

  readonly detalle = computed(() =>
    this.solicitudes().find(s => s.idAsignacion === this.seleccion()) ?? null);

  seleccionar(solicitud: SolicitudHabilitacion): void {
    this.seleccion.set(solicitud.idAsignacion);
    this.habilitado.set(solicitud.habilitado ?? true);
    this.observacion.set(solicitud.observacion ?? '');
    this.mensaje.set('');
    this.error.set('');
  }

  registrar(): void {
    if (!this.puedeRegistrar()) return;
    const actual = this.detalle();
    if (!actual) return;

    this.error.set('');
    this.mensaje.set('');

    this.api.registrar({
      idAsignacion: actual.idAsignacion,
      habilitado: this.habilitado(),
      observacion: this.observacion().trim()
    }).subscribe({
      next: grabada => {
        this.solicitudes.update(lista => lista.map(s =>
          s.idAsignacion === grabada.idAsignacion
            ? {
                ...s,
                habilitado: grabada.habilitado,
                observacion: grabada.observacion,
                registradoEn: grabada.registradoEn
              }
            : s
        ));
        this.mensaje.set(
          grabada.habilitado
            ? 'Habilitación de egreso registrada.'
            : 'Registro actualizado como no habilitado.'
        );
      },
      error: (e: unknown) => {
        this.error.set(e instanceof Error ? e.message : 'No se pudo registrar la habilitación.');
      }
    });
  }
}
