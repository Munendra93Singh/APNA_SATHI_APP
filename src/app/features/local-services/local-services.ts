import { HttpErrorResponse } from '@angular/common/http';
import { DecimalPipe } from '@angular/common';
import { Component, DestroyRef, OnInit, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ApiService } from '../../core/services/api.service';
import { TranslatePipe } from '../../core/services/language.service';

interface LocalServiceItem {
  id: string;
  category: string;
  title: string;
  description: string | null;
  pinCode: string | null;
  providerName: string;
  providerPhone: string | null;
  village: string;
  ratingCount: number;
  averageRating: number | null;
}

interface LocalServicesResponse {
  items: LocalServiceItem[];
}

@Component({
  selector: 'app-local-services',
  imports: [DecimalPipe, ReactiveFormsModule, TranslatePipe],
  templateUrl: './local-services.html',
  styleUrl: './local-services.css',
})
export class LocalServices implements OnInit {
  private readonly api = inject(ApiService);
  private readonly destroyRef = inject(DestroyRef);
  private readonly fb = inject(FormBuilder);
  protected readonly services = signal<LocalServiceItem[]>([]);
  protected readonly loading = signal(true);
  protected readonly savingReview = signal(false);
  protected readonly reviewingId = signal<string | null>(null);
  protected readonly error = signal('');
  protected readonly success = signal('');
  protected readonly searchForm = this.fb.nonNullable.group({ search: [''], pinCode: [''] });
  protected readonly reviewForm = this.fb.nonNullable.group({
    rating: [5, [Validators.required, Validators.min(1), Validators.max(5)]],
    comment: ['', Validators.maxLength(500)],
  });

  ngOnInit(): void {
    this.search();
  }

  protected search(): void {
    this.loading.set(true);
    this.error.set('');
    const values = this.searchForm.getRawValue();
    const query = new URLSearchParams();
    if (values.search.trim()) query.set('search', values.search.trim());
    if (values.pinCode.trim()) query.set('pinCode', values.pinCode.trim());
    this.api.get<LocalServicesResponse>(`local-services?${query.toString()}`)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: response => {
          this.services.set(response.data.items);
          this.loading.set(false);
        },
        error: (error: HttpErrorResponse) => {
          this.error.set(this.apiError(error, 'Could not load local services.'));
          this.loading.set(false);
        },
      });
  }

  protected openReview(serviceId: string): void {
    this.reviewingId.set(this.reviewingId() === serviceId ? null : serviceId);
    this.reviewForm.reset({ rating: 5, comment: '' });
    this.error.set('');
    this.success.set('');
  }

  protected saveReview(serviceId: string): void {
    if (this.reviewForm.invalid || this.savingReview()) {
      this.reviewForm.markAllAsTouched();
      return;
    }
    this.savingReview.set(true);
    this.error.set('');
    this.success.set('');
    this.api.post(`local-services/${serviceId}/reviews`, this.reviewForm.getRawValue())
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.success.set('Your review has been saved.');
          this.reviewingId.set(null);
          this.savingReview.set(false);
          this.search();
        },
        error: (error: HttpErrorResponse) => {
          this.error.set(this.apiError(error, 'Could not save your review.'));
          this.savingReview.set(false);
        },
      });
  }

  private apiError(error: HttpErrorResponse, fallback: string): string {
    return error.error?.errors?.join(' ') || error.error?.message || fallback;
  }
}
