import { Injectable, inject, signal, computed } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { Observable, tap } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  ClinicAuthResponse,
  ClinicResponse,
  LoginClinicRequest,
  RegisterClinicRequest
} from '../models/nextpatient.models';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly router = inject(Router);

  private readonly tokenKey = 'nextpatient_token';
  private readonly clinicKey = 'nextpatient_clinic';

  // Reactive signal holding the logged-in clinic (if any)
  private readonly currentClinicSignal = signal<ClinicResponse | null>(this.loadStoredClinic());

  readonly currentClinic = this.currentClinicSignal.asReadonly();
  readonly isAuthenticated = computed(() => !!this.getToken() && !!this.currentClinicSignal());

  register(payload: RegisterClinicRequest): Observable<ClinicAuthResponse> {
    return this.http
      .post<ClinicAuthResponse>(`${environment.apiUrl}/clinics/register`, payload)
      .pipe(tap((res) => this.saveSession(res)));
  }

  login(payload: LoginClinicRequest): Observable<ClinicAuthResponse> {
    return this.http
      .post<ClinicAuthResponse>(`${environment.apiUrl}/clinics/login`, payload)
      .pipe(tap((res) => this.saveSession(res)));
  }

  logout(): void {
    localStorage.removeItem(this.tokenKey);
    localStorage.removeItem(this.clinicKey);
    this.currentClinicSignal.set(null);
    this.router.navigate(['/login']);
  }

  getToken(): string | null {
    return localStorage.getItem(this.tokenKey);
  }

  getClinicId(): number | null {
    return this.currentClinicSignal()?.id ?? null;
  }

  private saveSession(response: ClinicAuthResponse): void {
    localStorage.setItem(this.tokenKey, response.token);
    localStorage.setItem(this.clinicKey, JSON.stringify(response.clinic));
    this.currentClinicSignal.set(response.clinic);
  }

  private loadStoredClinic(): ClinicResponse | null {
    const raw = localStorage.getItem(this.clinicKey);
    if (!raw) return null;

    try {
      return JSON.parse(raw) as ClinicResponse;
    } catch {
      return null;
    }
  }
}