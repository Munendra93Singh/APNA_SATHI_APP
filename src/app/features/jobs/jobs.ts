import { HttpErrorResponse } from '@angular/common/http';
import { DatePipe } from '@angular/common';
import { Component, DestroyRef, OnInit, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { ApiService } from '../../core/services/api.service';
import { TranslatePipe } from '../../core/services/language.service';

interface Job {
  id: string;
  title: string;
  location: string;
  salary: number | null;
  jobType: string;
  description: string | null;
  companyName: string;
}

interface JobApplication {
  id: string;
  jobId: string;
  jobTitle: string;
  status: string;
  createdAt: string;
}

interface JobSearchResponse {
  items: Job[];
  total: number;
}

interface JobApplicationResponse {
  items: JobApplication[];
}

@Component({
  selector: 'app-jobs',
  imports: [DatePipe, ReactiveFormsModule, TranslatePipe],
  templateUrl: './jobs.html',
  styleUrl: './jobs.css',
})
export class Jobs implements OnInit {
  private readonly api = inject(ApiService);
  private readonly destroyRef = inject(DestroyRef);
  private readonly fb = inject(FormBuilder);
  protected readonly jobs = signal<Job[]>([]);
  protected readonly applications = signal<JobApplication[]>([]);
  protected readonly total = signal(0);
  protected readonly loading = signal(true);
  protected readonly applyingId = signal<string | null>(null);
  protected readonly error = signal('');
  protected readonly success = signal('');
  protected readonly searchForm = this.fb.nonNullable.group({ search: [''], location: [''] });

  ngOnInit(): void {
    this.search();
    this.loadApplications();
  }

  protected search(): void {
    this.loading.set(true);
    this.error.set('');
    const query = new URLSearchParams();
    const { search, location } = this.searchForm.getRawValue();
    if (search.trim()) query.set('search', search.trim());
    if (location.trim()) query.set('location', location.trim());
    this.api.get<JobSearchResponse>(`jobs?${query.toString()}`)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: response => {
          this.jobs.set(response.data.items);
          this.total.set(response.data.total);
          this.loading.set(false);
        },
        error: error => {
          this.error.set(this.apiError(error, 'Could not load jobs.'));
          this.loading.set(false);
        },
      });
  }

  protected hasApplied(jobId: string): boolean {
    return this.applications().some(application => application.jobId === jobId);
  }

  protected apply(job: Job): void {
    if (this.applyingId()) return;
    this.applyingId.set(job.id);
    this.error.set('');
    this.success.set('');
    this.api.post(`jobs/${job.id}/apply`, {})
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.success.set('Your application was submitted.');
          this.applyingId.set(null);
          this.loadApplications();
        },
        error: (error: HttpErrorResponse) => {
          this.error.set(this.apiError(error, 'Could not submit your application.'));
          this.applyingId.set(null);
        },
      });
  }

  private loadApplications(): void {
    this.api.get<JobApplicationResponse>('jobs/my-applications')
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: response => this.applications.set(response.data.items),
        error: (error: HttpErrorResponse) => this.error.set(this.apiError(error, 'Could not load your applications.')),
      });
  }

  private apiError(error: HttpErrorResponse, fallback: string): string {
    return error.error?.errors?.join(' ') || error.error?.message || fallback;
  }
}
