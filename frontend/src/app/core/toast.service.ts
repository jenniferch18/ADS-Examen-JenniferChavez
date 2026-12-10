import { Injectable, signal } from '@angular/core';

@Injectable({ providedIn: 'root' })
export class ToastService {
  mensaje = signal('');
  tipo = signal<'ok' | 'error'>('ok');
  private temporizador: any;

  exito(texto: string) {
    this.mostrar(texto, 'ok');
  }

  error(texto: string) {
    this.mostrar(texto, 'error');
  }

  private mostrar(texto: string, tipo: 'ok' | 'error') {
    this.mensaje.set(texto);
    this.tipo.set(tipo);
    clearTimeout(this.temporizador);
    this.temporizador = setTimeout(() => this.mensaje.set(''), 4000);
  }
}