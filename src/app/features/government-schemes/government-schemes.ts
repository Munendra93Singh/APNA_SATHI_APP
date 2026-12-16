import { DatePipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, DestroyRef, OnInit, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { ApiService } from '../../core/services/api.service';
import { TranslatePipe } from '../../core/services/language.service';

interface GovernmentScheme {
  id: string;
  name: string;
  category: string;
  eligibilitySummary: string | null;
  officialUrl: string;
  lastVerifiedAt: string | null;
}

@Component({
  selector: 'app-government-schemes',
  imports: [DatePipe, ReactiveFormsModule, TranslatePipe],
  templateUrl: './government-schemes.html',
  styleUrl: './government-schemes.css',
})
export class GovernmentSchemes implements OnInit {
  private readonly api = inject(ApiService);
  private readonly destroyRef = inject(DestroyRef);
  private readonly fb = inject(FormBuilder);
  protected readonly schemes = signal<GovernmentScheme[]>([]);
  protected readonly loading = signal(true);
  protected readonly error = signal('');
  protected readonly searchForm = this.fb.nonNullable.group({ search: [''] });

  ngOnInit(): void {
    this.search();
  }

  protected search(): void {
    this.loading.set(true);
    this.error.set('');
    const search = this.searchForm.controls.search.value.trim();
    const query = search ? `?search=${encodeURIComponent(search)}` : '';
    this.api.get<GovernmentScheme[]>(`government-schemes${query}`)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: response => {
          this.schemes.set(response.data);
          this.loading.set(false);
        },
        error: (error: HttpErrorResponse) => {
          this.error.set(error.error?.errors?.join(' ') || error.error?.message || 'Could not load schemes.');
          this.loading.set(false);
        },
      });
  }
}
