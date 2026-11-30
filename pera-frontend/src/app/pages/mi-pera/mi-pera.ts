import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';

import { ResumenMiPera, ServicioMiPera } from '../../services/mi-pera';

type EstadoCarga = 'cargando' | 'listo' | 'error';

@Component({
  selector: 'app-mi-pera',
  imports: [CommonModule],
  templateUrl: './mi-pera.html',
  styleUrl: './mi-pera.scss'
})
export class MiPera implements OnInit {

  private readonly servicio = inject(ServicioMiPera);

  readonly estado = signal<EstadoCarga>('cargando');
  readonly error = signal('');
  readonly datos = signal<ResumenMiPera | null>(null);
  readonly mostrarHistorial = signal(true);

  ngOnInit(): void {
    this.cargar();
  }

  cargar(): void {
    this.estado.set('cargando');
    this.error.set('');

    this.servicio.consultar().subscribe({
      next: datos => {
        this.datos.set(datos);
        this.estado.set('listo');
      },
      error: error => {
        this.error.set(
          error instanceof Error
            ? error.message
            : 'No se pudo cargar tu expediente. Revisá la conexión e intentá de nuevo.'
        );
        this.estado.set('error');
      }
    });
  }

  iniciales(nombre: string): string {
    const siglas = nombre
      .split(/\s+/)
      .filter(Boolean)
      .slice(0, 2)
      .map(parte => parte[0]?.toUpperCase() ?? '');

    return siglas.join('') || '?';
  }

  esProgramada(estado: string): boolean {
    return /program/i.test(estado);
  }

  cambiarHistorial(): void {
    this.mostrarHistorial.update(valor => !valor);
  }
}
