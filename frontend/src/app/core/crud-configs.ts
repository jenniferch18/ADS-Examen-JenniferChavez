export interface CampoConfig {
  clave: string;
  etiqueta: string;
  tipo: 'text' | 'email' | 'number' | 'date' | 'select';
  requerido?: boolean;
  max?: number;
  minValor?: number;
  maxValor?: number;
  paso?: string;
  opciones?: { recurso: string; valor: string; texto: (x: any) => string };
  completo?: boolean;
}

export interface ColumnaConfig {
  clave: string;
  etiqueta: string;
  formato?: 'moneda' | 'fecha';
}

export interface CrudConfig {
  titulo: string;
  subtitulo: string;
  recurso: string;
  singular: string;
  columnas: ColumnaConfig[];
  campos: CampoConfig[];
}

export const CONFIG_DUENOS: CrudConfig = {
  titulo: 'Dueños',
  subtitulo: 'Registro de los dueños de las mascotas',
  recurso: 'duenos',
  singular: 'dueño',
  columnas: [
    { clave: 'nombre', etiqueta: 'Nombre' },
    { clave: 'apellido', etiqueta: 'Apellido' },
    { clave: 'telefono', etiqueta: 'Teléfono' },
    { clave: 'correo', etiqueta: 'Correo' },
    { clave: 'direccion', etiqueta: 'Dirección' }
  ],
  campos: [
    { clave: 'nombre', etiqueta: 'Nombre', tipo: 'text', requerido: true, max: 100 },
    { clave: 'apellido', etiqueta: 'Apellido', tipo: 'text', requerido: true, max: 100 },
    { clave: 'telefono', etiqueta: 'Teléfono', tipo: 'text', requerido: true, max: 20 },
    { clave: 'correo', etiqueta: 'Correo', tipo: 'email', max: 150 },
    { clave: 'direccion', etiqueta: 'Dirección', tipo: 'text', max: 250, completo: true }
  ]
};

export const CONFIG_MASCOTAS: CrudConfig = {
  titulo: 'Mascotas',
  subtitulo: 'Pacientes registrados en la clínica',
  recurso: 'mascotas',
  singular: 'mascota',
  columnas: [
    { clave: 'nombre', etiqueta: 'Nombre' },
    { clave: 'especie', etiqueta: 'Especie' },
    { clave: 'raza', etiqueta: 'Raza' },
    { clave: 'fechaNacimiento', etiqueta: 'Nacimiento', formato: 'fecha' },
    { clave: 'peso', etiqueta: 'Peso (kg)' },
    { clave: 'duenoNombre', etiqueta: 'Dueño' }
  ],
  campos: [
    { clave: 'nombre', etiqueta: 'Nombre', tipo: 'text', requerido: true, max: 100 },
    { clave: 'especie', etiqueta: 'Especie', tipo: 'text', requerido: true, max: 50 },
    { clave: 'raza', etiqueta: 'Raza', tipo: 'text', max: 80 },
    { clave: 'fechaNacimiento', etiqueta: 'Fecha de nacimiento', tipo: 'date', requerido: true },
    { clave: 'peso', etiqueta: 'Peso (kg)', tipo: 'number', requerido: true, minValor: 0.01, maxValor: 999.99, paso: '0.01' },
    {
      clave: 'duenoId',
      etiqueta: 'Dueño',
      tipo: 'select',
      requerido: true,
      opciones: { recurso: 'duenos', valor: 'id', texto: (d: any) => `${d.nombre} ${d.apellido}` }
    }
  ]
};

export const CONFIG_VETERINARIOS: CrudConfig = {
  titulo: 'Veterinarios',
  subtitulo: 'Personal médico de la clínica',
  recurso: 'veterinarios',
  singular: 'veterinario',
  columnas: [
    { clave: 'nombre', etiqueta: 'Nombre' },
    { clave: 'apellido', etiqueta: 'Apellido' },
    { clave: 'telefono', etiqueta: 'Teléfono' },
    { clave: 'correo', etiqueta: 'Correo' },
    { clave: 'especialidadNombre', etiqueta: 'Especialidad' }
  ],
  campos: [
    { clave: 'nombre', etiqueta: 'Nombre', tipo: 'text', requerido: true, max: 100 },
    { clave: 'apellido', etiqueta: 'Apellido', tipo: 'text', requerido: true, max: 100 },
    { clave: 'telefono', etiqueta: 'Teléfono', tipo: 'text', requerido: true, max: 20 },
    { clave: 'correo', etiqueta: 'Correo', tipo: 'email', max: 150 },
    {
      clave: 'especialidadId',
      etiqueta: 'Especialidad',
      tipo: 'select',
      requerido: true,
      completo: true,
      opciones: { recurso: 'especialidades', valor: 'id', texto: (e: any) => e.nombre }
    }
  ]
};

export const CONFIG_SERVICIOS: CrudConfig = {
  titulo: 'Servicios',
  subtitulo: 'Catálogo de servicios y tratamientos',
  recurso: 'servicios',
  singular: 'servicio',
  columnas: [
    { clave: 'nombre', etiqueta: 'Servicio' },
    { clave: 'descripcion', etiqueta: 'Descripción' },
    { clave: 'precio', etiqueta: 'Precio', formato: 'moneda' },
    { clave: 'duracionMinutos', etiqueta: 'Duración (min)' }
  ],
  campos: [
    { clave: 'nombre', etiqueta: 'Nombre', tipo: 'text', requerido: true, max: 100, completo: true },
    { clave: 'descripcion', etiqueta: 'Descripción', tipo: 'text', max: 300, completo: true },
    { clave: 'precio', etiqueta: 'Precio (L)', tipo: 'number', requerido: true, minValor: 0.01, maxValor: 99999.99, paso: '0.01' },
    { clave: 'duracionMinutos', etiqueta: 'Duración (minutos)', tipo: 'number', requerido: true, minValor: 5, maxValor: 480, paso: '1' }
  ]
};