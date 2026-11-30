import { Component, computed, DestroyRef, HostListener, inject, signal } from '@angular/core';
import { NavigationEnd, Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { Acceso } from './pages/login/acceso';
import { inicioPorRol } from './pages/inicio/modulos';

@Component({
  imports: [RouterLink, RouterLinkActive, RouterOutlet],
  selector: 'app-root',
  styleUrl: './app.scss',
  templateUrl: './app.html',
})
export class App {
  private readonly acceso = inject(Acceso);
  private readonly router = inject(Router);
  private readonly destroyRef = inject(DestroyRef);

  readonly perfil = this.acceso.perfil;
  readonly vistas = inicioPorRol;
  readonly menuAbierto = signal(false);
  readonly saliendo = signal(false);
  readonly error = signal('');
  readonly rutaActual = signal(this.router.url);

  readonly destinoMarca = computed(() => (this.perfil() ? '/inicio' : '/login'));

  readonly mostrarVolver = computed(() => {
    const ruta = this.rutaActual().split('?')[0].replace(/\/$/, '') || '/';
    return !!this.perfil() && ruta !== '/inicio' && ruta !== '/login';
  });

  readonly destinoVolver = computed(() =>
    this.rutaActual().startsWith('/expediente-detalle/') ? '/estudiantes' : '/inicio',
  );

  readonly etiquetaVolver = computed(() =>
    this.destinoVolver() === '/estudiantes' ? 'Volver al listado' : 'Inicio',
  );

  readonly enlaces = computed(() => {
    const perfil = this.perfil();
    if (!perfil) return [];
    return [
      { titulo: 'Inicio', ruta: 'inicio' },
      ...this.vistas[perfil.rol].modulos.filter(modulo => this.disponible(modulo.ruta)),
    ];
  });

  constructor() {
    const suscripcion = this.router.events.subscribe(evento => {
      if (evento instanceof NavigationEnd) {
        this.rutaActual.set(evento.urlAfterRedirects);
        this.menuAbierto.set(false);
      }
    });
    this.destroyRef.onDestroy(() => suscripcion.unsubscribe());
  }

  disponible(ruta: string) {
    return this.router.config.some(entrada => entrada.path === ruta);
  }

  alternarMenu() {
    this.menuAbierto.update(abierto => !abierto);
  }

  cerrarMenu() {
    this.menuAbierto.set(false);
  }

  @HostListener('document:keydown.escape')
  cerrarConEscape() {
    this.cerrarMenu();
  }

  async salir() {
    if (this.saliendo()) return;
    this.saliendo.set(true);
    this.error.set('');
    try {
      await this.acceso.salir();
      this.cerrarMenu();
      await this.router.navigateByUrl('/login', { replaceUrl: true });
    } catch {
      this.error.set('No se pudo cerrar la sesión. Volvé a intentarlo.');
    } finally {
      this.saliendo.set(false);
    }
  }
}
