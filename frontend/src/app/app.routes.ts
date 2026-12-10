import { Routes } from '@angular/router';
import { DashboardComponent } from './pages/dashboard/dashboard.component';
import { CrudPageComponent } from './pages/crud-page/crud-page.component';
import { CitasComponent } from './pages/citas/citas.component';
import { ReportesComponent } from './pages/reportes/reportes.component';
import {
  CONFIG_DUENOS,
  CONFIG_MASCOTAS,
  CONFIG_VETERINARIOS,
  CONFIG_SERVICIOS
} from './core/crud-configs';

export const routes: Routes = [
  { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
  { path: 'dashboard', component: DashboardComponent },
  { path: 'duenos', component: CrudPageComponent, data: { config: CONFIG_DUENOS } },
  { path: 'mascotas', component: CrudPageComponent, data: { config: CONFIG_MASCOTAS } },
  { path: 'veterinarios', component: CrudPageComponent, data: { config: CONFIG_VETERINARIOS } },
  { path: 'servicios', component: CrudPageComponent, data: { config: CONFIG_SERVICIOS } },
  { path: 'citas', component: CitasComponent },
  { path: 'reportes', component: ReportesComponent },
  { path: '**', redirectTo: 'dashboard' }
];