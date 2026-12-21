import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  ClinicResponse,
  CreateDoctorRequest,
  DoctorResponse
} from '../models/nextpatient.models';

@Injectable({
  providedIn: 'root'
})
export class ClinicService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiUrl}/clinics`;

  getCurrentClinic(): Observable<ClinicResponse> {
    return this.http.get<ClinicResponse>(`${this.baseUrl}/me`);
  }

  getDoctors(): Observable<DoctorResponse[]> {
    return this.http.get<DoctorResponse[]>(`${this.baseUrl}/doctors`);
  }

  addDoctor(payload: CreateDoctorRequest): Observable<DoctorResponse> {
    return this.http.post<DoctorResponse>(`${this.baseUrl}/doctors`, payload);
  }
}