import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';

export function mensajeDeError(err: any): string {
  return err?.error?.mensaje ?? 'No se pudo completar la operación. Verifique que la API esté en ejecución.';
}

@Injectable({ providedIn: 'root' })
export class ApiService {
  private http = inject(HttpClient);
  private base = environment.apiUrl;

  listar<T = any>(recurso: string, filtros: Record<string, any> = {}): Observable<T[]> {
    let params = new HttpParams();
    for (const [clave, valor] of Object.entries(filtros)) {
      if (valor !== null && valor !== undefined && valor !== '') {
        params = params.set(clave, String(valor));
      }
    }
    return this.http.get<T[]>(`${this.base}/${recurso}`, { params });
  }

  obtener<T = any>(recurso: string, id: number): Observable<T> {
    return this.http.get<T>(`${this.base}/${recurso}/${id}`);
  }

  crear<T = any>(recurso: string, cuerpo: any): Observable<T> {
    return this.http.post<T>(`${this.base}/${recurso}`, cuerpo);
  }

  actualizar<T = any>(recurso: string, id: number, cuerpo: any): Observable<T> {
    return this.http.put<T>(`${this.base}/${recurso}/${id}`, cuerpo);
  }

  eliminar(recurso: string, id: number): Observable<void> {
    return this.http.delete<void>(`${this.base}/${recurso}/${id}`);
  }

  resumen(): Observable<any> {
    return this.http.get<any>(`${this.base}/reportes/resumen`);
  }

  citasDelDia(fecha: string): Observable<any> {
    const params = new HttpParams().set('fecha', fecha);
    return this.http.get<any>(`${this.base}/reportes/citas-del-dia`, { params });
  }
}