import { Routes } from '@angular/router';
import { ClinicAuthComponent } from './features/auth/clinic-auth.component';
import { PatientTrackerComponent } from './features/tracker/patient-tracker.component';
import { authGuard } from './core/guards/auth.guard';
import { ReceptionComponent } from './features/reception/reception.component';

export const routes: Routes = [
  { path: 'login', component: ClinicAuthComponent },
  { path: 'reception', component: ReceptionComponent, canActivate: [authGuard] },
  { path: 'track/:token', component: PatientTrackerComponent },
  { path: '', redirectTo: 'login', pathMatch: 'full' },
  { path: '**', redirectTo: 'login' }
];
