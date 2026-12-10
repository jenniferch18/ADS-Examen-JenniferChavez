import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ApiService, mensajeDeError } from '../../core/api.service';
import { ToastService } from '../../core/toast.service';

interface LineaDetalle {
  servicioId: number | '';
  cantidad: number;
}

@Component({
  selector: 'app-citas',
  imports: [FormsModule],
  templateUrl: './citas.component.html',
  styleUrl: './citas.component.css'
})
export class CitasComponent implements OnInit {
  private api = inject(ApiService);
  private toast = inject(ToastService);

  citas = signal<any[]>([]);
  mascotas = signal<any[]>([]);
  veterinarios = signal<any[]>([]);
  servicios = signal<any[]>([]);
  cargando = signal(false);

  filtroFecha = '';
  filtroVeterinario: number | '' = '';
  filtroEstado = '';

  mostrarFormulario = signal(false);
  editandoId = signal<number | null>(null);
  guardando = signal(false);
  intentoGuardar = signal(false);
  citaAEliminar = signal<any | null>(null);

  fechaHora = '';
  estado = 'Programada';
  observaciones = '';
  mascotaId: number | '' = '';
  veterinarioId: number | '' = '';
  detalles = signal<LineaDetalle[]>([{ servicioId: '', cantidad: 1 }]);

  ngOnInit() {
    this.api.listar('mascotas').subscribe({
      next: (d) => this.mascotas.set(d),
      error: (e) => this.toast.error(mensajeDeError(e))
    });
    this.api.listar('veterinarios').subscribe({
      next: (d) => this.veterinarios.set(d),
      error: (e) => this.toast.error(mensajeDeError(e))
    });
    this.api.listar('servicios').subscribe({
      next: (d) => this.servicios.set(d),
      error: (e) => this.toast.error(mensajeDeError(e))
    });
    this.cargar();
  }

  cargar() {
    this.cargando.set(true);
    this.api
      .listar('citas', {
        fecha: this.filtroFecha,
        veterinarioId: this.filtroVeterinario,
        estado: this.filtroEstado
      })
      .subscribe({
        next: (d) => {
          this.citas.set(d);
          this.cargando.set(false);
        },
        error: (e) => {
          this.cargando.set(false);
          this.toast.error(mensajeDeError(e));
        }
      });
  }

  limpiarFiltros() {
    this.filtroFecha = '';
    this.filtroVeterinario = '';
    this.filtroEstado = '';
    this.cargar();
  }

  moneda(valor: number): string {
    return 'L ' + (valor ?? 0).toLocaleString('es-HN', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
  }

  fechaTexto(valor: string): string {
    const d = new Date(valor);
    return (
      d.toLocaleDateString('es-HN') +
      ' ' +
      d.toLocaleTimeString('es-HN', { hour: '2-digit', minute: '2-digit' })
    );
  }

  serviciosTexto(cita: any): string {
    return cita.detalles.map((d: any) => d.servicioNombre).join(', ');
  }

  claseEstado(estado: string): string {
    if (estado === 'Completada') return 'badge badge-ok';
    if (estado === 'Cancelada') return 'badge badge-danger';
    return 'badge badge-warn';
  }

  // ---------- Formulario ----------
  nuevo() {
    this.editandoId.set(null);
    this.intentoGuardar.set(false);
    this.fechaHora = '';
    this.estado = 'Programada';
    this.observaciones = '';
    this.mascotaId = '';
    this.veterinarioId = '';
    this.detalles.set([{ servicioId: '', cantidad: 1 }]);
    this.mostrarFormulario.set(true);
  }

  editar(cita: any) {
    this.editandoId.set(cita.id);
    this.intentoGuardar.set(false);
    this.fechaHora = String(cita.fechaHora).substring(0, 16);
    this.estado = cita.estado;
    this.observaciones = cita.observaciones ?? '';
    this.mascotaId = cita.mascotaId;
    this.veterinarioId = cita.veterinarioId;
    this.detalles.set(
      cita.detalles.map((d: any) => ({ servicioId: d.servicioId, cantidad: d.cantidad }))
    );
    this.mostrarFormulario.set(true);
  }

  cancelar() {
    this.mostrarFormulario.set(false);
  }

  agregarLinea() {
    this.detalles.update((l) => [...l, { servicioId: '', cantidad: 1 }]);
  }

  quitarLinea(indice: number) {
    this.detalles.update((l) => l.filter((_, i) => i !== indice));
  }

  precioDe(servicioId: number | ''): number {
    const s = this.servicios().find((x) => x.id === Number(servicioId));
    return s ? s.precio : 0;
  }

  subtotal(linea: LineaDetalle): number {
    return this.precioDe(linea.servicioId) * (Number(linea.cantidad) || 0);
  }

  total(): number {
    return this.detalles().reduce((suma, l) => suma + this.subtotal(l), 0);
  }

  error(valor: any): boolean {
    return this.intentoGuardar() && (valor === '' || valor === null || valor === undefined);
  }

  guardar() {
    this.intentoGuardar.set(true);

    const lineas = this.detalles();
    const lineasValidas = lineas.every(
      (l) => l.servicioId !== '' && Number(l.cantidad) >= 1 && Number(l.cantidad) <= 20
    );

    if (!this.fechaHora || this.mascotaId === '' || this.veterinarioId === '' || lineas.length === 0 || !lineasValidas) {
      this.toast.error('Complete todos los campos y agregue al menos un servicio válido.');
      return;
    }

    const cuerpo = {
      fechaHora: this.fechaHora.length === 16 ? this.fechaHora + ':00' : this.fechaHora,
      estado: this.estado,
      observaciones: this.observaciones.trim() === '' ? null : this.observaciones.trim(),
      mascotaId: Number(this.mascotaId),
      veterinarioId: Number(this.veterinarioId),
      detalles: lineas.map((l) => ({ servicioId: Number(l.servicioId), cantidad: Number(l.cantidad) }))
    };

    this.guardando.set(true);
    const id = this.editandoId();
    const peticion = id === null ? this.api.crear('citas', cuerpo) : this.api.actualizar('citas', id, cuerpo);

    peticion.subscribe({
      next: () => {
        this.guardando.set(false);
        this.mostrarFormulario.set(false);
        this.toast.exito(id === null ? 'Cita agendada correctamente.' : 'Cita actualizada correctamente.');
        this.cargar();
      },
      error: (e) => {
        this.guardando.set(false);
        this.toast.error(mensajeDeError(e));
      }
    });
  }

  pedirEliminar(cita: any) {
    this.citaAEliminar.set(cita);
  }

  cancelarEliminar() {
    this.citaAEliminar.set(null);
  }

  confirmarEliminar() {
    const cita = this.citaAEliminar();
    if (!cita) return;

    this.api.eliminar('citas', cita.id).subscribe({
      next: () => {
        this.citaAEliminar.set(null);
        this.toast.exito('Cita eliminada correctamente.');
        this.cargar();
      },
      error: (e) => {
        this.citaAEliminar.set(null);
        this.toast.error(mensajeDeError(e));
      }
    });
  }
}