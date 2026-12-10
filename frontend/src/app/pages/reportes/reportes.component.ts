import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ApiService, mensajeDeError } from '../../core/api.service';
import { ToastService } from '../../core/toast.service';

@Component({
  selector: 'app-reportes',
  imports: [FormsModule],
  templateUrl: './reportes.component.html',
  styleUrl: './reportes.component.css'
})
export class ReportesComponent implements OnInit {
  private api = inject(ApiService);
  private toast = inject(ToastService);

  fecha = this.hoyIso();
  reporte = signal<any>(null);
  cargando = signal(false);

  ngOnInit() {
    this.cargar();
  }

  private hoyIso(): string {
    const d = new Date();
    const mes = String(d.getMonth() + 1).padStart(2, '0');
    const dia = String(d.getDate()).padStart(2, '0');
    return `${d.getFullYear()}-${mes}-${dia}`;
  }

  cargar() {
    if (!this.fecha) {
      this.toast.error('Seleccione una fecha para ver el reporte.');
      return;
    }

    this.cargando.set(true);
    this.api.citasDelDia(this.fecha).subscribe({
      next: (r) => {
        this.reporte.set(r);
        this.cargando.set(false);
      },
      error: (e) => {
        this.cargando.set(false);
        this.toast.error(mensajeDeError(e));
      }
    });
  }

  irHoy() {
    this.fecha = this.hoyIso();
    this.cargar();
  }

  moneda(valor: number): string {
    return 'L ' + (valor ?? 0).toLocaleString('es-HN', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
  }

  claseEstado(estado: string): string {
    if (estado === 'Completada') return 'badge badge-ok';
    if (estado === 'Cancelada') return 'badge badge-danger';
    return 'badge badge-warn';
  }
}