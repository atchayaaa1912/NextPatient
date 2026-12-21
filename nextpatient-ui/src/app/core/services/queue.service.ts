import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  AppointmentResponse,
  CheckInAppointmentRequest,
  CheckInWalkInRequest,
  CreateAppointmentRequest,
  PatientTrackingResponse,
  QueueItemResponse,
  UpdateQueueStatusRequest
} from '../models/nextpatient.models';

@Injectable({
  providedIn: 'root'
})
export class QueueService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiUrl}/queue`;

  getDoctorQueue(doctorId: number): Observable<QueueItemResponse[]> {
    return this.http.get<QueueItemResponse[]>(`${this.baseUrl}/doctor/${doctorId}`);
  }

  trackByToken(trackingToken: string): Observable<PatientTrackingResponse> {
    return this.http.get<PatientTrackingResponse>(`${this.baseUrl}/track/${trackingToken}`);
  }

  checkInWalkIn(payload: CheckInWalkInRequest): Observable<QueueItemResponse> {
    return this.http.post<QueueItemResponse>(`${this.baseUrl}/walk-in`, payload);
  }

  getAppointments(date?: string, doctorId?: number): Observable<AppointmentResponse[]> {
    let params = new HttpParams();

    if (date) {
      params = params.set('date', date);
    }

    if (doctorId !== undefined && doctorId !== null) {
      params = params.set('doctorId', doctorId.toString());
    }

    return this.http.get<AppointmentResponse[]>(`${this.baseUrl}/appointments`, { params });
  }

  createAppointment(payload: CreateAppointmentRequest): Observable<AppointmentResponse> {
    return this.http.post<AppointmentResponse>(`${this.baseUrl}/appointments`, payload);
  }

  checkInAppointment(payload: CheckInAppointmentRequest): Observable<QueueItemResponse> {
    return this.http.post<QueueItemResponse>(`${this.baseUrl}/check-in-appointment`, payload);
  }

  updateStatus(queueEntryId: number, payload: UpdateQueueStatusRequest): Observable<QueueItemResponse> {
    return this.http.patch<QueueItemResponse>(`${this.baseUrl}/${queueEntryId}/status`, payload);
  }
}