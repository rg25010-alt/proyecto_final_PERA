import { Component, inject, OnInit } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { Acceso } from '../login/acceso';
import { inicioPorRol } from './modulos';

@Component({
  selector: 'app-inicio',
  imports: [RouterLink],
  templateUrl: './inicio.html',
  styleUrl: './inicio.scss',
})
export class Inicio implements OnInit {
  readonly acceso = inject(Acceso);
  private readonly router = inject(Router);
  readonly vistas = inicioPorRol;

  ngOnInit() {
    if (!this.acceso.perfil()) void this.router.navigateByUrl('/login', { replaceUrl: true });
  }

  disponible(ruta: string) {
    return this.router.config.some(entrada => entrada.path === ruta);
  }
}
