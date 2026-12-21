import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';
import { ClinicService } from '../../core/services/clinic.service';
import { QueueService } from '../../core/services/queue.service';
import {
  AppointmentResponse,
  AppointmentStatus,
  CheckInWalkInRequest,
  CreateAppointmentRequest,
  CreateDoctorRequest,
  DoctorResponse,
  QueueItemResponse,
  QueueStatus,
  QueueType
} from '../../core/models/nextpatient.models';

type ReceptionTab = 'queue' | 'walkin' | 'book' | 'arrivals';

@Component({
  selector: 'app-reception',
  standalone: true,
  imports: [FormsModule, RouterLink],
  templateUrl: './reception.component.html',
  styleUrl: './reception.component.css'
})
export class ReceptionComponent implements OnInit {
  protected readonly authService = inject(AuthService);
  private readonly clinicService = inject(ClinicService);
  private readonly queueService = inject(QueueService);

  protected readonly QueueStatus = QueueStatus;
  protected readonly QueueType = QueueType;
  protected readonly AppointmentStatus = AppointmentStatus;

  readonly activeTab = signal<ReceptionTab>('queue');
  readonly doctors = signal<DoctorResponse[]>([]);
  readonly selectedDoctorId = signal<number | null>(null);
  readonly queueItems = signal<QueueItemResponse[]>([]);
  readonly appointments = signal<AppointmentResponse[]>([]);

  readonly loadingQueue = signal(false);
  readonly loadingAppointments = signal(false);
  readonly submitting = signal(false);
  readonly checkingInId = signal<number | null>(null);
  readonly copiedToken = signal<string | null>(null);
  readonly showAddDoctorModal = signal(false);

  readonly queueSearchQuery = signal('');
  readonly queueFilterMode = signal<'active' | 'history'>('active');
  readonly appointmentSearchQuery = signal('');
  readonly walkInPatientSearch = signal('');

  readonly errorMessage = signal<string | null>(null);
  readonly successMessage = signal<string | null>(null);

  walkInReason = '';
  bookPatientName = '';
  bookPatientPhone = '';

  readonly timeSlots = [
    { label: '09:30 AM', value: '09:30:00' },
    { label: '09:45 AM', value: '09:45:00' },
    { label: '10:00 AM', value: '10:00:00' },
    { label: '10:15 AM', value: '10:15:00' },
    { label: '10:30 AM', value: '10:30:00' },
    { label: '10:45 AM', value: '10:45:00' },
    { label: '11:00 AM', value: '11:00:00' },
    { label: '11:30 AM', value: '11:30:00' }
  ];

  walkInForm: CheckInWalkInRequest = {
    clinicId: 0,
    doctorId: 0,
    patientFullName: '',
    patientPhoneNumber: '',
    patientEmail: '',
    queueType: QueueType.WalkIn,
    priorityRank: 0
  };

  appointmentForm: CreateAppointmentRequest = {
    clinicId: 0,
    doctorId: 0,
    patientId: 1,
    scheduledDate: new Date().toISOString().slice(0, 10),
    slotTime: '10:00:00',
    reason: ''
  };

  doctorForm: CreateDoctorRequest = {
    fullName: '',
    specialization: '',
    roomNumber: '',
    averageConsultationMinutes: 15
  };

  // --- Computed Dashboard Metrics ---
  readonly selectedDoctor = computed(() =>
    this.doctors().find((d) => d.id === this.selectedDoctorId()) ?? null
  );

  readonly activeQueueItems = computed(() =>
    this.queueItems().filter(
      (i) =>
        i.status === QueueStatus.Waiting ||
        i.status === QueueStatus.InConsultation ||
        i.status === QueueStatus.Hold
    )
  );

  readonly activeQueueCount = computed(() => this.activeQueueItems().length);

  readonly historyQueueCount = computed(
    () =>
      this.queueItems().filter(
        (i) => i.status === QueueStatus.Done || i.status === QueueStatus.NoShow
      ).length
  );

  readonly waitingCount = computed(
    () => this.queueItems().filter((i) => i.status === QueueStatus.Waiting).length
  );

  readonly urgentWaitingCount = computed(
    () =>
      this.queueItems().filter(
        (i) =>
          i.status === QueueStatus.Waiting &&
          (i.queueType === QueueType.Emergency || i.priorityRank >= 2)
      ).length
  );

  readonly standardWaitingCount = computed(
    () => Math.max(0, this.waitingCount() - this.urgentWaitingCount())
  );

  readonly doneCount = computed(
    () => this.queueItems().filter((i) => i.status === QueueStatus.Done).length
  );

  readonly currentInConsultation = computed(
    () => this.queueItems().find((i) => i.status === QueueStatus.InConsultation) ?? null
  );

  readonly nextEstimatedWait = computed(() => {
    const avg = this.selectedDoctor()?.averageConsultationMinutes ?? 15;
    const inRoom = this.currentInConsultation() ? 1 : 0;
    return (this.waitingCount() + inRoom) * avg;
  });

  readonly filteredQueueItems = computed(() => {
    const q = this.queueSearchQuery().trim().toLowerCase();
    const mode = this.queueFilterMode();

    return this.queueItems().filter((item) => {
      const matchesMode =
        mode === 'active'
          ? item.status === QueueStatus.Waiting ||
            item.status === QueueStatus.InConsultation ||
            item.status === QueueStatus.Hold
          : item.status === QueueStatus.Done || item.status === QueueStatus.NoShow;

      if (!matchesMode) return false;
      if (!q) return true;

      return (
        item.patientName.toLowerCase().includes(q) ||
        item.patientPhoneNumber.toLowerCase().includes(q)
      );
    });
  });

  readonly expectedArrivalsCount = computed(
    () => this.appointments().filter((a) => a.status === AppointmentStatus.Booked).length
  );

  readonly filteredAppointments = computed(() => {
    const q = this.appointmentSearchQuery().trim().toLowerCase();
    return this.appointments().filter((appt) => {
      if (!q) return true;
      const code = `apt-${appt.id}`;
      return (
        appt.patientName.toLowerCase().includes(q) ||
        code.includes(q) ||
        appt.doctorName.toLowerCase().includes(q)
      );
    });
  });

  readonly matchingExistingPatients = computed(() => {
    const q = this.walkInPatientSearch().trim().toLowerCase();
    if (!q) return [];
    const seen = new Map<number, QueueItemResponse>();
    for (const item of this.queueItems()) {
      if (
        !seen.has(item.patientId) &&
        (item.patientName.toLowerCase().includes(q) ||
          item.patientPhoneNumber.toLowerCase().includes(q))
      ) {
        seen.set(item.patientId, item);
      }
    }
    return Array.from(seen.values());
  });

  ngOnInit(): void {
    const clinicId = this.authService.currentClinic()?.id ?? 0;
    this.walkInForm.clinicId = clinicId;
    this.appointmentForm.clinicId = clinicId;
    this.loadDoctors();
    this.loadAppointments();
  }

  selectTab(tab: ReceptionTab): void {
    this.activeTab.set(tab);
    this.errorMessage.set(null);
    this.successMessage.set(null);

    if (tab === 'queue') {
      this.loadQueue();
    } else if (tab === 'arrivals') {
      this.loadAppointments();
    }
  }

  loadDoctors(): void {
    this.clinicService.getDoctors().subscribe({
      next: (docs) => {
        this.doctors.set(docs);
        if (docs.length > 0) {
          const defaultId = this.selectedDoctorId() ?? docs[0].id;
          this.selectedDoctorId.set(defaultId);
          this.walkInForm.doctorId = defaultId;
          this.appointmentForm.doctorId = defaultId;
          this.loadQueue();
        }
      },
      error: () => {
        this.errorMessage.set('Unable to load clinic doctors.');
      }
    });
  }

  onDoctorChange(doctorId: number): void {
    const id = Number(doctorId);
    this.selectedDoctorId.set(id);
    this.walkInForm.doctorId = id;
    this.appointmentForm.doctorId = id;
    this.loadQueue();
  }

  loadQueue(): void {
    const docId = this.selectedDoctorId();
    if (!docId) return;

    this.loadingQueue.set(true);
    this.queueService.getDoctorQueue(docId).subscribe({
      next: (items) => {
        this.queueItems.set(items);
        this.loadingQueue.set(false);
      },
      error: () => {
        this.loadingQueue.set(false);
        this.errorMessage.set('Failed to load queue for selected doctor.');
      }
    });
  }

  loadAppointments(): void {
    this.loadingAppointments.set(true);
    this.queueService.getAppointments().subscribe({
      next: (list) => {
        this.appointments.set(list);
        this.loadingAppointments.set(false);
      },
      error: () => {
        this.loadingAppointments.set(false);
      }
    });
  }

  setWalkInType(type: QueueType): void {
    this.walkInForm.queueType = type;
    if (type === QueueType.Emergency && this.walkInForm.priorityRank === 0) {
      this.walkInForm.priorityRank = 2;
    } else if (type === QueueType.WalkIn && this.walkInForm.priorityRank === 2) {
      this.walkInForm.priorityRank = 0;
    }
  }

  onWalkInSearch(query: string): void {
    this.walkInPatientSearch.set(query);
  }

  fillExistingPatient(item: QueueItemResponse): void {
    this.walkInForm.patientId = item.patientId;
    this.walkInForm.patientFullName = item.patientName;
    this.walkInForm.patientPhoneNumber = item.patientPhoneNumber;
    this.walkInPatientSearch.set('');
  }

  clearWalkInForm(): void {
    const clinicId = this.authService.currentClinic()?.id ?? 0;
    const doctorId = this.selectedDoctorId() ?? 0;
    this.walkInForm = {
      clinicId,
      doctorId,
      patientFullName: '',
      patientPhoneNumber: '',
      patientEmail: '',
      queueType: QueueType.WalkIn,
      priorityRank: 0
    };
    this.walkInReason = '';
  }

  submitWalkIn(): void {
    const clinicId = this.authService.currentClinic()?.id ?? this.walkInForm.clinicId;
    const doctorId = this.selectedDoctorId() ?? this.walkInForm.doctorId;

    if (!clinicId || !doctorId || !this.walkInForm.patientFullName || !this.walkInForm.patientPhoneNumber) {
      this.errorMessage.set('Please select a doctor and enter patient name and phone.');
      return;
    }

    this.submitting.set(true);
    this.errorMessage.set(null);
    this.successMessage.set(null);

    const payload: CheckInWalkInRequest = {
      ...this.walkInForm,
      clinicId,
      doctorId,
      patientEmail: this.walkInForm.patientEmail?.trim() || undefined
    };

    this.queueService.checkInWalkIn(payload).subscribe({
      next: (created) => {
        this.submitting.set(false);
        this.clearWalkInForm();
        this.activeTab.set('queue');
        this.successMessage.set(`${created.patientName} added to live queue (#${created.position}).`);
        this.loadQueue();
      },
      error: (err) => {
        this.submitting.set(false);
        this.errorMessage.set(typeof err.error === 'string' ? err.error : 'Walk-in check-in failed.');
      }
    });
  }

  submitAppointment(): void {
    const clinicId = this.authService.currentClinic()?.id ?? this.appointmentForm.clinicId;
    if (!clinicId || !this.appointmentForm.doctorId || !this.appointmentForm.patientId || !this.appointmentForm.scheduledDate) {
      this.errorMessage.set('Please complete all required appointment fields.');
      return;
    }

    this.submitting.set(true);
    this.errorMessage.set(null);
    this.successMessage.set(null);

    const payload: CreateAppointmentRequest = {
      ...this.appointmentForm,
      clinicId,
      reason: this.appointmentForm.reason?.trim() || undefined
    };

    this.queueService.createAppointment(payload).subscribe({
      next: () => {
        this.submitting.set(false);
        this.bookPatientName = '';
        this.bookPatientPhone = '';
        this.appointmentForm.reason = '';
        this.successMessage.set('Appointment booked successfully.');
        this.loadAppointments();
      },
      error: (err) => {
        this.submitting.set(false);
        this.errorMessage.set(typeof err.error === 'string' ? err.error : 'Could not book appointment.');
      }
    });
  }

  checkInBookedAppointment(appointmentId: number): void {
    this.checkingInId.set(appointmentId);
    this.errorMessage.set(null);
    this.successMessage.set(null);

    this.queueService.checkInAppointment({ appointmentId, priorityRank: 0 }).subscribe({
      next: (item) => {
        this.checkingInId.set(null);
        this.successMessage.set(`${item.patientName} checked into live queue (#${item.position}).`);
        this.loadAppointments();
        this.loadQueue();
      },
      error: (err) => {
        this.checkingInId.set(null);
        if (err.status === 409) {
          this.errorMessage.set('This appointment has already been checked into the queue.');
        } else {
          this.errorMessage.set(typeof err.error === 'string' ? err.error : 'Appointment check-in failed.');
        }
      }
    });
  }

  changeStatus(queueEntryId: number, status: QueueStatus): void {
    this.queueService.updateStatus(queueEntryId, { status }).subscribe({
      next: () => {
        this.loadQueue();
      },
      error: () => {
        this.errorMessage.set('Failed to update patient status.');
      }
    });
  }

  openAddDoctorModal(): void {
    this.showAddDoctorModal.set(true);
  }

  closeAddDoctorModal(): void {
    this.showAddDoctorModal.set(false);
  }

  submitDoctor(): void {
    if (!this.doctorForm.fullName) {
      this.errorMessage.set('Doctor name is required.');
      return;
    }

    this.submitting.set(true);
    this.errorMessage.set(null);

    this.clinicService.addDoctor(this.doctorForm).subscribe({
      next: (doc) => {
        this.submitting.set(false);
        this.doctorForm = {
          fullName: '',
          specialization: '',
          roomNumber: '',
          averageConsultationMinutes: 15
        };
        this.closeAddDoctorModal();
        this.successMessage.set(`${doc.fullName} added to clinic.`);
        this.loadDoctors();
      },
      error: () => {
        this.submitting.set(false);
        this.errorMessage.set('Failed to add doctor.');
      }
    });
  }

  copyTrackingLink(token: string): void {
    const url = `${window.location.origin}/track/${token}`;
    navigator.clipboard.writeText(url);
    this.copiedToken.set(token);
    setTimeout(() => this.copiedToken.set(null), 2000);
  }

  formatTime(isoString?: string): string {
    if (!isoString) return '';
    const date = new Date(isoString);
    if (isNaN(date.getTime())) return isoString;
    return date.toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' });
  }

  formatSlotTime(slot?: string): string {
    if (!slot) return '—';
    const [hStr, mStr] = slot.split(':');
    const h = Number(hStr);
    if (isNaN(h)) return slot;
    const ampm = h >= 12 ? 'PM' : 'AM';
    const h12 = h % 12 === 0 ? 12 : h % 12;
    return `${h12.toString().padStart(2, '0')}:${mStr} ${ampm}`;
  }

  logout(): void {
    this.authService.logout();
  }
}