import { Component, OnInit, inject, signal } from '@angular/core';
import { ApiService, mensajeDeError } from '../../core/api.service';
import { ToastService } from '../../core/toast.service';

@Component({
  selector: 'app-dashboard',
  imports: [],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.css'
})
export class DashboardComponent implements OnInit {
  private api = inject(ApiService);
  private toast = inject(ToastService);

  resumen = signal<any>(null);
  reporte = signal<any>(null);
  hoy = new Date().toLocaleDateString('es-HN', {
    weekday: 'long',
    day: 'numeric',
    month: 'long',
    year: 'numeric'
  });

  ngOnInit() {
    this.api.resumen().subscribe({
      next: (r) => this.resumen.set(r),
      error: (e) => this.toast.error(mensajeDeError(e))
    });

    this.api.citasDelDia(this.fechaIso()).subscribe({
      next: (r) => this.reporte.set(r),
      error: (e) => this.toast.error(mensajeDeError(e))
    });
  }

  fechaIso(): string {
    const d = new Date();
    const mes = String(d.getMonth() + 1).padStart(2, '0');
    const dia = String(d.getDate()).padStart(2, '0');
    return `${d.getFullYear()}-${mes}-${dia}`;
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