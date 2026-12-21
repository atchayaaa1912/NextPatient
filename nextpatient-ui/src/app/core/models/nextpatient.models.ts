// --- Enums (matching C# backend numeric values) ---

export enum QueueType {
  Appointment = 0,
  WalkIn = 1,
  Emergency = 2
}

export enum QueueStatus {
  Waiting = 0,
  InConsultation = 1,
  Done = 2,
  NoShow = 3,
  Hold = 4
}

export enum AppointmentStatus {
  Booked = 0,
  CheckedIn = 1,
  Completed = 2,
  Cancelled = 3,
  NoShow = 4
}

// --- Clinic & Auth DTOs ---

export interface RegisterClinicRequest {
  name: string;
  loginEmail: string;
  password: string;
  address?: string;
  phone?: string;
  openingTime?: string; // "HH:mm:ss"
  closingTime?: string; // "HH:mm:ss"
}

export interface LoginClinicRequest {
  loginEmail: string;
  password: string;
}

export interface ClinicResponse {
  id: number;
  name: string;
  loginEmail: string;
  address?: string;
  phone?: string;
  openingTime: string;
  closingTime: string;
  defaultConsultationMinutes: number;
}

export interface ClinicAuthResponse {
  clinic: ClinicResponse;
  token: string;
}

export interface CreateDoctorRequest {
  fullName: string;
  specialization?: string;
  roomNumber?: string;
  averageConsultationMinutes?: number;
}

export interface DoctorResponse {
  id: number;
  clinicId: number;
  fullName: string;
  specialization?: string;
  roomNumber?: string;
  averageConsultationMinutes: number;
  isActive: boolean;
}

// --- Queue & Appointment DTOs ---

export interface CheckInWalkInRequest {
  clinicId: number;
  doctorId: number;
  patientId?: number;
  patientFullName?: string;
  patientPhoneNumber?: string;
  patientEmail?: string;
  queueType: QueueType;
  priorityRank: number;
}

export interface CreateAppointmentRequest {
  clinicId: number;
  doctorId: number;
  patientId: number;
  scheduledDate: string; // "YYYY-MM-DD"
  slotTime?: string;     // "HH:mm:ss"
  windowStart?: string;  // "HH:mm:ss"
  windowEnd?: string;    // "HH:mm:ss"
  reason?: string;
}

export interface CheckInAppointmentRequest {
  appointmentId: number;
  priorityRank: number;
}

export interface UpdateQueueStatusRequest {
  status: QueueStatus;
  priorityRank?: number;
}

export interface QueueItemResponse {
  queueEntryId: number;
  trackingToken: string;
  position: number;
  estimatedWaitMinutes: number;
  patientId: number;
  patientName: string;
  patientPhoneNumber: string;
  appointmentId?: number;
  queueType: QueueType;
  status: QueueStatus;
  priorityRank: number;
  checkedInAt: string;
  startedAt?: string;
}

export interface AppointmentResponse {
  id: number;
  clinicId: number;
  doctorId: number;
  doctorName: string;
  patientId: number;
  patientName: string;
  scheduledDate: string;
  slotTime?: string;
  windowStart?: string;
  windowEnd?: string;
  reason?: string;
  status: AppointmentStatus;
}

export interface PatientTrackingResponse {
  trackingToken: string;
  clinicName: string;
  doctorName: string;
  roomNumber?: string;
  patientName: string;
  status: QueueStatus;
  positionInQueue: number;
  estimatedWaitMinutes: number;
}