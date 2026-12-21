import { Component, OnInit, inject, signal } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { QueueService } from '../../core/services/queue.service';
import { PatientTrackingResponse, QueueStatus } from '../../core/models/nextpatient.models';

@Component({
  selector: 'app-patient-tracker',
  standalone: true,
  templateUrl: './patient-tracker.component.html',
  styleUrl: './patient-tracker.component.css'
})
export class PatientTrackerComponent implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly queueService = inject(QueueService);

  protected readonly QueueStatus = QueueStatus;

  readonly trackingData = signal<PatientTrackingResponse | null>(null);
  readonly loading = signal(true);
  readonly refreshing = signal(false);
  readonly errorMessage = signal<string | null>(null);

  private token = '';

  ngOnInit(): void {
    this.token = this.route.snapshot.paramMap.get('token') ?? '';
    if (!this.token) {
      this.errorMessage.set('Missing tracking token in link.');
      this.loading.set(false);
      return;
    }
    this.fetchTracking(false);
  }

  refreshStatus(): void {
    if (!this.token) return;
    this.fetchTracking(true);
  }

  getStatusLabel(status: QueueStatus): string {
    switch (status) {
      case QueueStatus.InConsultation:
        return 'In Consultation';
      case QueueStatus.Done:
        return 'Completed';
      case QueueStatus.Hold:
        return 'On Hold';
      case QueueStatus.NoShow:
        return 'No Show';
      case QueueStatus.Waiting:
      default:
        return 'Waiting';
    }
  }

  private fetchTracking(isRefresh: boolean): void {
    if (isRefresh) {
      this.refreshing.set(true);
    } else {
      this.loading.set(true);
    }
    this.errorMessage.set(null);

    this.queueService.trackByToken(this.token).subscribe({
      next: (data) => {
        this.trackingData.set(data);
        this.loading.set(false);
        this.refreshing.set(false);
      },
      error: (err) => {
        this.loading.set(false);
        this.refreshing.set(false);
        this.errorMessage.set(
          err.status === 404
            ? 'Tracking link not found or expired.'
            : 'Unable to load live queue status right now.'
        );
      }
    });
  }
}