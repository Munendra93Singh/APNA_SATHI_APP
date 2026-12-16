import { Component, OnInit, inject, signal } from '@angular/core';
import { CurrencyPipe, DatePipe } from '@angular/common';
import { ApiService } from '../../core/services/api.service';

interface AdminDashboardSummary {
  totalRegisteredUsers: number;
  activeUsers: number;
  suspendedUsers: number;
  newRegistrationsLast7Days: number;
  totalVoiceInteractions: number;
  pendingUnverifiedJobs: number;
  databaseHealthy: boolean;
  estimatedAiApiCost: number | null;
  aiCostTrackingEnabled: boolean;
  recentAdministrativeActivities: Array<{
    action: string;
    entityName: string;
    entityId: string | null;
    actorUserId: string | null;
    createdAt: string;
  }>;
}

@Component({
  selector: 'app-admin-dashboard',
  imports: [CurrencyPipe, DatePipe],
  templateUrl: './admin-dashboard.html',
  styleUrl: './admin-dashboard.css'
})
export class AdminDashboard implements OnInit {
  private readonly api = inject(ApiService);
  protected readonly summary = signal<AdminDashboardSummary | null>(null);
  protected readonly error = signal('');
  protected readonly loading = signal(true);

  ngOnInit(): void {
    this.api.getAdmin<AdminDashboardSummary>('dashboard').subscribe({
      next: response => {
        this.summary.set(response.data);
        this.loading.set(false);
      },
      error: error => {
        this.error.set(error.error?.message ?? 'Could not load administrative metrics.');
        this.loading.set(false);
      }
    });
  }
}
