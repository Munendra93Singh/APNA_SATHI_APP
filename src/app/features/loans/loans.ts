import { CurrencyPipe, DatePipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, DestroyRef, OnInit, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { ApiService } from '../../core/services/api.service';
import { TranslatePipe } from '../../core/services/language.service';

type LoanDirection = 'Lent' | 'Borrowed';

interface LoanItem {
  id: string;
  direction: LoanDirection;
  counterparty: string;
  principalAmount: number;
  repaidAmount: number;
  remainingAmount: number;
  dueDate: string | null;
  createdAt: string;
}

interface LoanResponse {
  items: LoanItem[];
}

@Component({
  selector: 'app-loans',
  imports: [CurrencyPipe, DatePipe, ReactiveFormsModule, TranslatePipe],
  templateUrl: './loans.html',
  styleUrl: './loans.css',
})
export class Loans implements OnInit {
  private readonly api = inject(ApiService);
  private readonly destroyRef = inject(DestroyRef);
  private readonly fb = inject(FormBuilder);
  protected readonly loans = signal<LoanItem[]>([]);
  protected readonly loading = signal(true);
  protected readonly saving = signal(false);
  protected readonly repayingId = signal<string | null>(null);
  protected readonly error = signal('');
  protected readonly success = signal('');
  protected readonly loanForm = this.fb.nonNullable.group({
    direction: this.fb.nonNullable.control<LoanDirection>('Lent'),
    counterparty: [''],
    principalAmount: [0],
    dueDate: [''],
  });
  protected readonly repaymentForm = this.fb.nonNullable.group({ amount: [0], repaymentDate: [this.today()] });

  ngOnInit(): void {
    this.load();
  }

  protected createLoan(): void {
    const form = this.loanForm.getRawValue();
    if (!form.counterparty.trim() || form.principalAmount <= 0) {
      this.error.set('Enter the person and a positive amount.');
      return;
    }
    this.save(this.api.post('life/loans', {
      ...form,
      counterparty: form.counterparty.trim(),
      dueDate: form.dueDate ? new Date(`${form.dueDate}T00:00:00`).toISOString() : null,
    }), 'Loan record saved.', () => {
      this.loanForm.reset({ direction: 'Lent', counterparty: '', principalAmount: 0, dueDate: '' });
    });
  }

  protected toggleRepayment(loanId: string): void {
    this.repayingId.set(this.repayingId() === loanId ? null : loanId);
    this.repaymentForm.reset({ amount: 0, repaymentDate: this.today() });
    this.error.set('');
  }

  protected recordRepayment(loan: LoanItem): void {
    const form = this.repaymentForm.getRawValue();
    if (form.amount <= 0 || !form.repaymentDate) {
      this.error.set('Enter a positive repayment amount and date.');
      return;
    }
    this.save(this.api.post(`life/loans/${loan.id}/repayments`, {
      amount: form.amount,
      repaymentDate: new Date(`${form.repaymentDate}T00:00:00`).toISOString(),
    }), 'Repayment and ledger entry saved.', () => {
      this.repayingId.set(null);
      this.repaymentForm.reset({ amount: 0, repaymentDate: this.today() });
    });
  }

  private load(): void {
    this.loading.set(true);
    this.api.get<LoanResponse>('life/loans')
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: response => {
          this.loans.set(response.data.items);
          this.loading.set(false);
        },
        error: (error: HttpErrorResponse) => {
          this.error.set(this.apiError(error, 'Could not load your loans.'));
          this.loading.set(false);
        },
      });
  }

  private save(request: ReturnType<ApiService['post']>, message: string, reset: () => void): void {
    if (this.saving()) return;
    this.saving.set(true);
    this.error.set('');
    this.success.set('');
    request.pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: () => {
        this.success.set(message);
        this.saving.set(false);
        reset();
        this.load();
      },
      error: (error: HttpErrorResponse) => {
        this.error.set(this.apiError(error, 'Could not save your changes.'));
        this.saving.set(false);
      },
    });
  }

  private today(): string {
    const date = new Date();
    return `${date.getFullYear()}-${String(date.getMonth() + 1).padStart(2, '0')}-${String(date.getDate()).padStart(2, '0')}`;
  }

  private apiError(error: HttpErrorResponse, fallback: string): string {
    return error.error?.errors?.join(' ') || error.error?.message || fallback;
  }
}
