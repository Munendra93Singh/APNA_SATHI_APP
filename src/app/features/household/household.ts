import { HttpErrorResponse } from '@angular/common/http';
import { CurrencyPipe, DatePipe } from '@angular/common';
import { Component, DestroyRef, OnInit, computed, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ApiService } from '../../core/services/api.service';
import { LanguageService, TranslatePipe } from '../../core/services/language.service';

type TransactionType = 'Income' | 'Expense';

interface ExpenseCategory {
  id: string;
  name: string;
  type: TransactionType;
}

interface LedgerTransaction {
  id: string;
  type: TransactionType;
  amount: number;
  categoryId: string;
  categoryName: string;
  transactionDate: string;
  description: string | null;
}

interface TransactionsResponse {
  items: LedgerTransaction[];
  total: number;
  income: number;
  expenses: number;
  balance: number;
}

@Component({
  selector: 'app-household',
  imports: [CurrencyPipe, DatePipe, ReactiveFormsModule, TranslatePipe],
  templateUrl: './household.html',
  styleUrl: './household.css',
})
export class Household implements OnInit {
  private readonly api = inject(ApiService);
  private readonly destroyRef = inject(DestroyRef);
  private readonly formBuilder = inject(FormBuilder);
  private readonly language = inject(LanguageService);
  private currentPage = 1;
  private readonly pageSize = 50;

  readonly categories = signal<ExpenseCategory[]>([]);
  readonly transactions = signal<LedgerTransaction[]>([]);
  readonly categoriesLoading = signal(true);
  readonly categoriesErrorMessage = signal('');
  readonly total = signal(0);
  readonly income = signal(0);
  readonly expenses = signal(0);
  readonly balance = signal(0);
  readonly selectedType = signal<TransactionType>('Expense');
  readonly isLoading = signal(true);
  readonly isLoadingMore = signal(false);
  readonly isSaving = signal(false);
  readonly deletingId = signal<string | null>(null);
  readonly errorMessage = signal('');
  readonly successMessage = signal('');
  readonly categoriesForType = computed(() => this.categories().filter(category => category.type === this.selectedType()));
  readonly hasMore = computed(() => this.transactions().length < this.total());

  readonly form = this.formBuilder.nonNullable.group({
    type: this.formBuilder.nonNullable.control<TransactionType>('Expense', Validators.required),
    amount: this.formBuilder.nonNullable.control(0, [Validators.required, Validators.min(0.01)]),
    categoryId: this.formBuilder.nonNullable.control('', Validators.required),
    transactionDate: this.formBuilder.nonNullable.control(this.today(), Validators.required),
    description: this.formBuilder.nonNullable.control('', Validators.maxLength(500)),
  });

  ngOnInit(): void {
    this.loadCategories();
    this.loadTransactions(false);
  }

  setType(event: Event): void {
    if (!(event.currentTarget instanceof HTMLSelectElement)) return;
    const type = event.currentTarget.value;
    if (type !== 'Income' && type !== 'Expense') return;
    this.selectedType.set(type);
    this.form.controls.type.setValue(type);
    this.form.controls.categoryId.reset('');
  }

  submit(): void {
    if (this.form.invalid || this.isSaving() || this.categoriesLoading() || this.categoriesForType().length === 0) {
      this.form.markAllAsTouched();
      return;
    }

    const form = this.form.getRawValue();
    this.isSaving.set(true);
    this.errorMessage.set('');
    this.successMessage.set('');
    this.api.post<LedgerTransaction>('transactions', {
      ...form,
      transactionDate: new Date(`${form.transactionDate}T00:00:00`).toISOString(),
      description: form.description.trim() || null,
    }).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: () => {
        this.form.reset({
          type: this.selectedType(),
          amount: 0,
          categoryId: '',
          transactionDate: this.today(),
          description: '',
        });
        this.successMessage.set('Transaction saved.');
        this.isSaving.set(false);
        this.loadTransactions(false);
      },
      error: (error: HttpErrorResponse) => {
        this.errorMessage.set(this.apiError(error, 'Could not save your transaction. Please try again.'));
        this.isSaving.set(false);
      },
    });
  }

  loadMore(): void {
    if (!this.hasMore() || this.isLoadingMore()) return;
    this.currentPage += 1;
    this.loadTransactions(true);
  }

  deleteTransaction(transaction: LedgerTransaction): void {
    if (this.deletingId() || !window.confirm(this.language.translate('Delete this transaction?'))) return;
    this.deletingId.set(transaction.id);
    this.errorMessage.set('');
    this.successMessage.set('');
    this.api.delete<null>(`transactions/${transaction.id}`).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: () => {
        this.deletingId.set(null);
        this.successMessage.set('Transaction deleted.');
        this.loadTransactions(false);
      },
      error: (error: HttpErrorResponse) => {
        this.errorMessage.set(this.apiError(error, 'Could not delete the transaction. Please try again.'));
        this.deletingId.set(null);
      },
    });
  }

  private loadCategories(): void {
    this.api.get<ExpenseCategory[]>('transactions/categories')
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: result => {
          this.categories.set(result.data);
          this.categoriesLoading.set(false);
        },
        error: (error: HttpErrorResponse) => {
          this.categoriesErrorMessage.set(this.apiError(error, 'Could not load transaction categories.'));
          this.categoriesLoading.set(false);
        },
      });
  }

  private loadTransactions(append: boolean): void {
    if (append) this.isLoadingMore.set(true);
    else {
      this.currentPage = 1;
      this.isLoading.set(true);
    }
    this.errorMessage.set('');

    const now = new Date();
    const fromDate = new Date(now.getFullYear(), now.getMonth(), 1).toISOString();
    const toDate = new Date(now.getFullYear(), now.getMonth() + 1, 1).toISOString();
    const query = new URLSearchParams({
      page: String(this.currentPage),
      pageSize: String(this.pageSize),
      fromDate,
      toDate,
    });

    this.api.get<TransactionsResponse>(`transactions?${query.toString()}`)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: result => {
          const data = result.data;
          this.transactions.update(items => append ? [...items, ...data.items] : data.items);
          this.total.set(data.total);
          this.income.set(data.income);
          this.expenses.set(data.expenses);
          this.balance.set(data.balance);
          this.isLoading.set(false);
          this.isLoadingMore.set(false);
        },
        error: (error: HttpErrorResponse) => {
          this.errorMessage.set(this.apiError(error, 'Could not load your transactions.'));
          this.isLoading.set(false);
          this.isLoadingMore.set(false);
        },
      });
  }

  private today(): string {
    const date = new Date();
    const month = String(date.getMonth() + 1).padStart(2, '0');
    const day = String(date.getDate()).padStart(2, '0');
    return `${date.getFullYear()}-${month}-${day}`;
  }

  private apiError(error: HttpErrorResponse, fallback: string): string {
    return error.error?.errors?.join(' ') || error.error?.message || fallback;
  }
}
