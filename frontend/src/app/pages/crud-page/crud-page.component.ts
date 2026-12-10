import { Component, OnInit, inject, signal } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { FormControl, FormGroup, ReactiveFormsModule, ValidatorFn, Validators } from '@angular/forms';
import { ApiService, mensajeDeError } from '../../core/api.service';
import { ToastService } from '../../core/toast.service';
import { CampoConfig, ColumnaConfig, CrudConfig } from '../../core/crud-configs';

@Component({
  selector: 'app-crud-page',
  imports: [ReactiveFormsModule],
  templateUrl: './crud-page.component.html',
  styleUrl: './crud-page.component.css'
})
export class CrudPageComponent implements OnInit {
  private api = inject(ApiService);
  private toast = inject(ToastService);
  private route = inject(ActivatedRoute);

  config: CrudConfig = this.route.snapshot.data['config'];

  filas = signal<any[]>([]);
  cargando = signal(false);
  buscar = '';
  opciones = signal<Record<string, any[]>>({});

  mostrarFormulario = signal(false);
  editandoId = signal<number | null>(null);
  guardando = signal(false);
  intentoGuardar = signal(false);
  filaAEliminar = signal<any | null>(null);

  form: FormGroup = new FormGroup({});

  ngOnInit() {
    this.construirFormulario();
    this.cargarOpciones();
    this.cargar();
  }

  private construirFormulario() {
    const controles: Record<string, FormControl> = {};
    for (const campo of this.config.campos) {
      const validadores: ValidatorFn[] = [];
      if (campo.requerido) validadores.push(Validators.required);
      if (campo.tipo === 'email') validadores.push(Validators.email);
      if (campo.max) validadores.push(Validators.maxLength(campo.max));
      if (campo.minValor !== undefined) validadores.push(Validators.min(campo.minValor));
      if (campo.maxValor !== undefined) validadores.push(Validators.max(campo.maxValor));
      controles[campo.clave] = new FormControl('', validadores);
    }
    this.form = new FormGroup(controles);
  }

  private cargarOpciones() {
    for (const campo of this.config.campos) {
      if (campo.tipo === 'select' && campo.opciones) {
        this.api.listar(campo.opciones.recurso).subscribe({
          next: (datos) => this.opciones.update((o) => ({ ...o, [campo.clave]: datos })),
          error: (e) => this.toast.error(mensajeDeError(e))
        });
      }
    }
  }

  cargar() {
    this.cargando.set(true);
    this.api.listar(this.config.recurso, { buscar: this.buscar }).subscribe({
      next: (datos) => {
        this.filas.set(datos);
        this.cargando.set(false);
      },
      error: (e) => {
        this.cargando.set(false);
        this.toast.error(mensajeDeError(e));
      }
    });
  }

  alBuscar(evento: Event) {
    this.buscar = (evento.target as HTMLInputElement).value;
    this.cargar();
  }

  valorCelda(fila: any, col: ColumnaConfig): string {
    const v = fila[col.clave];
    if (v === null || v === undefined || v === '') return '—';
    if (col.formato === 'moneda') {
      return 'L ' + Number(v).toLocaleString('es-HN', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
    }
    if (col.formato === 'fecha') {
      return new Date(v).toLocaleDateString('es-HN');
    }
    return String(v);
  }

  nombreFila(fila: any): string {
    return String(fila[this.config.columnas[0].clave] ?? '');
  }

  opcionesDe(campo: CampoConfig): any[] {
    return this.opciones()[campo.clave] ?? [];
  }

  valorOpcion(campo: CampoConfig, opcion: any): any {
    return opcion[campo.opciones!.valor];
  }

  textoOpcion(campo: CampoConfig, opcion: any): string {
    return campo.opciones!.texto(opcion);
  }

  mensajeCampo(campo: CampoConfig): string {
    const control = this.form.get(campo.clave);
    if (!control || !control.invalid || !(control.touched || this.intentoGuardar())) return '';
    if (control.errors?.['required']) return 'Este campo es obligatorio.';
    if (control.errors?.['email']) return 'Ingrese un correo válido.';
    if (control.errors?.['maxlength']) return `Máximo ${campo.max} caracteres.`;
    if (control.errors?.['min']) return `El valor mínimo es ${campo.minValor}.`;
    if (control.errors?.['max']) return `El valor máximo es ${campo.maxValor}.`;
    return 'Valor no válido.';
  }

  nuevo() {
    this.editandoId.set(null);
    this.intentoGuardar.set(false);
    const valores: Record<string, any> = {};
    for (const c of this.config.campos) valores[c.clave] = '';
    this.form.reset(valores);
    this.mostrarFormulario.set(true);
  }

  editar(fila: any) {
    this.editandoId.set(fila.id);
    this.intentoGuardar.set(false);
    const valores: Record<string, any> = {};
    for (const c of this.config.campos) {
      let v = fila[c.clave];
      if (v === null || v === undefined) v = '';
      if (c.tipo === 'date' && v) v = String(v).substring(0, 10);
      valores[c.clave] = v;
    }
    this.form.reset(valores);
    this.mostrarFormulario.set(true);
  }

  cancelar() {
    this.mostrarFormulario.set(false);
  }

  guardar() {
    this.intentoGuardar.set(true);
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      this.toast.error('Revise los campos marcados en el formulario.');
      return;
    }

    const cuerpo: Record<string, any> = {};
    for (const c of this.config.campos) {
      let v = this.form.value[c.clave];
      if (c.tipo === 'number' || c.tipo === 'select') {
        v = v === '' || v === null ? null : Number(v);
      } else if (typeof v === 'string') {
        v = v.trim();
        if (v === '') v = null;
      }
      cuerpo[c.clave] = v;
    }

    this.guardando.set(true);
    const id = this.editandoId();
    const peticion =
      id === null
        ? this.api.crear(this.config.recurso, cuerpo)
        : this.api.actualizar(this.config.recurso, id, cuerpo);

    peticion.subscribe({
      next: () => {
        this.guardando.set(false);
        this.mostrarFormulario.set(false);
        this.toast.exito(id === null ? 'Registro guardado correctamente.' : 'Registro actualizado correctamente.');
        this.cargar();
      },
      error: (e) => {
        this.guardando.set(false);
        this.toast.error(mensajeDeError(e));
      }
    });
  }

  pedirEliminar(fila: any) {
    this.filaAEliminar.set(fila);
  }

  cancelarEliminar() {
    this.filaAEliminar.set(null);
  }

  confirmarEliminar() {
    const fila = this.filaAEliminar();
    if (!fila) return;

    this.api.eliminar(this.config.recurso, fila.id).subscribe({
      next: () => {
        this.filaAEliminar.set(null);
        this.toast.exito('Registro eliminado correctamente.');
        this.cargar();
      },
      error: (e) => {
        this.filaAEliminar.set(null);
        this.toast.error(mensajeDeError(e));
      }
    });
  }
}