import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { forkJoin } from 'rxjs';
import { AsistenciaGeneral, DashboardPera } from '../../models/reporte';
import { ServicioReportes } from '../../services/reportes';

@Component({
  selector: 'app-reportes',
  imports: [CommonModule, FormsModule],
  templateUrl: './reportes.html',
  styleUrl: './reportes.scss'
})
export class Reportes implements OnInit {
  private readonly servicio = inject(ServicioReportes);

  readonly periodo = signal('');
  readonly cargando = signal(true);
  readonly error = signal('');
  readonly dashboard = signal<DashboardPera | null>(null);
  readonly asistencia = signal<AsistenciaGeneral | null>(null);

  ngOnInit(): void {
    this.cargar();
  }

  cargar(): void {
    this.cargando.set(true);
    this.error.set('');

    const periodo = this.periodo().trim();

    forkJoin({
      dashboard: this.servicio.dashboard(periodo),
      asistencia: this.servicio.asistenciaGeneral(periodo)
    }).subscribe({
      next: datos => {
        this.dashboard.set(datos.dashboard);
        this.asistencia.set(datos.asistencia);
        this.cargando.set(false);
      },
      error: (e: unknown) => {
        this.error.set(e instanceof Error ? e.message : 'No se pudieron cargar los reportes.');
        this.cargando.set(false);
      }
    });
  }
}
