import { HttpErrorResponse } from '@angular/common/http';
import { CurrencyPipe, DatePipe } from '@angular/common';
import { Component, DestroyRef, OnInit, computed, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { RouterLink } from '@angular/router';
import { catchError, forkJoin, map, of, switchMap, type Observable } from 'rxjs';
import { AuthService } from '../../core/services/auth.service';
import { LanguageService, TranslatePipe } from '../../core/services/language.service';
import { PersonaCode, PreferencesService, UserPreferences } from '../../core/services/preferences.service';
import { ApiResponse, ApiService } from '../../core/services/api.service';

interface LifeTask {
  id: string;
  title: string;
  dueAt: string;
  priority: string;
}

interface LifeReminder {
  id: string;
  title: string;
  remindAt: string;
}

interface LifeSummary {
  tasks: LifeTask[];
  reminders: LifeReminder[];
  outstandingLoans: number;
  finance: { income: number; expenses: number; balance: number };
}

interface LedgerTransaction {
  id: string;
  type: 'Income' | 'Expense';
  amount: number;
  categoryName: string;
  transactionDate: string;
  description: string | null;
}

interface LoanSummary {
  direction: 'Lent' | 'Borrowed';
  remainingAmount: number;
}

interface SavedMemory {
  key: string;
  value: string;
}

interface DashboardAction {
  route: string;
  icon: string;
  label: string;
  detail: string;
  personas: PersonaCode[];
}

@Component({
  selector: 'app-dashboard',
  imports: [CurrencyPipe, DatePipe, RouterLink, TranslatePipe],
  templateUrl: './dashboard.html',
})
export class Dashboard implements OnInit {
  private readonly auth = inject(AuthService);
  private readonly preferencesApi = inject(PreferencesService);
  private readonly language = inject(LanguageService);
  private readonly api = inject(ApiService);
  private readonly destroyRef = inject(DestroyRef);

  protected readonly signedIn = signal(false);
  protected readonly preferences = signal<UserPreferences | null>(null);
  protected readonly onboardingOpen = signal(false);
  protected readonly selectedRoles = signal<PersonaCode[]>([]);
  protected readonly selectedLanguage = signal<'hi' | 'en'>('hi');
  protected readonly consentGiven = signal(false);
  protected readonly todaySummary = signal<LifeSummary | null>(null);
  protected readonly reminders = signal<LifeReminder[]>([]);
  protected readonly transactions = signal<LedgerTransaction[]>([]);
  protected readonly loans = signal<LoanSummary[] | null>(null);
  protected readonly memories = signal<SavedMemory[]>([]);
  protected readonly loading = signal(true);
  protected readonly dataError = signal('');
  protected saving = false;
  protected error = '';

  protected readonly loanTotals = computed(() => (this.loans() ?? []).reduce(
    (totals, loan) => {
      if (loan.direction === 'Lent') totals.lent += Math.max(0, loan.remainingAmount);
      if (loan.direction === 'Borrowed') totals.borrowed += Math.max(0, loan.remainingAmount);
      return totals;
    },
    { lent: 0, borrowed: 0 }
  ));

  protected readonly financialCards = computed(() => {
    const summary = this.todaySummary();
    const totals = this.loanTotals();
    return [
      { label: 'Income this month', value: summary?.finance.income ?? null, icon: '↗', tone: 'income' },
      { label: 'Expenses this month', value: summary?.finance.expenses ?? null, icon: '↘', tone: 'expense' },
      { label: 'Remaining balance', value: summary?.finance.balance ?? null, icon: '₹', tone: 'balance' },
      { label: 'Money lent', value: this.loans() ? totals.lent : null, icon: '↗', tone: 'lent' },
      { label: 'Money borrowed', value: this.loans() ? totals.borrowed : null, icon: '↙', tone: 'borrowed' },
    ];
  });

  protected readonly financeRows = computed(() => {
    const finance = this.todaySummary()?.finance;
    if (!finance) return [];
    const max = Math.max(finance.income, finance.expenses, Math.abs(finance.balance), 1);
    return [
      { label: 'Income this month', value: finance.income, width: Math.round((finance.income / max) * 100), tone: 'income' },
      { label: 'Expenses this month', value: finance.expenses, width: Math.round((finance.expenses / max) * 100), tone: 'expense' },
      { label: 'Remaining balance', value: finance.balance, width: Math.round((Math.abs(finance.balance) / max) * 100), tone: 'balance' },
    ];
  });

  protected readonly expenseShare = computed(() => {
    const summary = this.todaySummary();
    if (!summary) return 0;
    const total = summary.finance.income + summary.finance.expenses;
    return total > 0 ? Math.round((summary.finance.expenses / total) * 100) : 0;
  });

  protected readonly personas: { code: PersonaCode; label: string }[] = [
    { code: 'farmer', label: 'Farmer' },
    { code: 'worker', label: 'Daily wage worker' },
    { code: 'student', label: 'Student' },
    { code: 'homemaker', label: 'Homemaker' },
    { code: 'professional', label: 'Working professional' },
    { code: 'shopkeeper', label: 'Small business owner' },
    { code: 'senior-citizen', label: 'Senior citizen' },
    { code: 'other', label: 'Other' },
  ];

  private readonly actions: DashboardAction[] = [
    { route: '/farmer', icon: '🌾', label: 'Farmer Support', detail: 'Mandi, crops and expenses', personas: ['farmer'] },
    { route: '/jobs', icon: '💼', label: 'Find jobs', detail: 'Find nearby work', personas: ['worker', 'student', 'professional'] },
    { route: '/household', icon: '🧾', label: 'Household', detail: 'Income and expenses', personas: ['homemaker', 'shopkeeper'] },
    { route: '/government-schemes', icon: '🏛️', label: 'Government Schemes', detail: 'Know your benefits', personas: ['senior-citizen', 'farmer', 'other'] },
    { route: '/local-services', icon: '📍', label: 'Local Help', detail: 'Find nearby services', personas: ['shopkeeper', 'homemaker', 'other'] },
    { route: '/assistant', icon: '🎙️', label: 'AI Assistant', detail: 'Ask your digital sathi', personas: ['farmer', 'worker', 'student', 'homemaker', 'professional', 'shopkeeper', 'senior-citizen', 'other'] },
  ];

  protected readonly dashboardActions = computed(() => {
    const saved = this.preferences();
    if (!saved?.personalizationEnabled || saved.selectedRoles.length === 0) return this.actions;
    const selected = new Set(saved.selectedRoles);
    return [...this.actions].sort((a, b) =>
      Number(b.personas.some(role => selected.has(role))) - Number(a.personas.some(role => selected.has(role)))
    );
  });

  protected isRecommended(action: DashboardAction): boolean {
    const saved = this.preferences();
    return !!saved?.personalizationEnabled &&
      action.personas.some(persona => saved.selectedRoles.includes(persona));
  }

  ngOnInit(): void {
    this.loadDashboard();
  }

  protected loadDashboard(): void {
    this.loading.set(true);
    this.dataError.set('');
    this.auth.restoreSession().pipe(
      switchMap(signedIn => {
        this.signedIn.set(signedIn);
        if (!signedIn) return of(null);
        return forkJoin({
          preferences: this.read(this.preferencesApi.getMine(), null),
          summary: this.read(this.api.get<LifeSummary>('life/today'), null),
          reminders: this.read(this.api.get<LifeReminder[]>('life/reminders'), []),
          transactions: this.read(
            this.api.get<{ items: LedgerTransaction[] }>('transactions?page=1&pageSize=5'),
            { items: [] }
          ),
          loans: this.read(this.api.get<{ items: LoanSummary[] }>('life/loans'), null),
          memories: this.read(this.api.get<SavedMemory[]>('life/memories'), []),
        });
      }),
      takeUntilDestroyed(this.destroyRef)
    ).subscribe({
      next: result => {
        this.loading.set(false);
        if (!result) return;
        this.preferences.set(result.preferences);
        this.todaySummary.set(result.summary);
        this.reminders.set(result.reminders);
        this.transactions.set(result.transactions.items);
        this.loans.set(result.loans?.items ?? null);
        this.memories.set(result.memories);

        const saved = result.preferences;
        if (!saved) return;
        this.selectedLanguage.set(saved.preferredLanguage);
        this.language.setLanguage(saved.preferredLanguage);
        this.selectedRoles.set(saved.selectedRoles);
        this.onboardingOpen.set(!saved.onboardingCompleted);
      },
      error: () => {
        this.loading.set(false);
        this.dataError.set('Could not load your dashboard. Please try again.');
      }
    });
  }

  private read<T>(request: Observable<ApiResponse<T>>, fallback: T): Observable<T>;
  private read<T>(request: Observable<ApiResponse<T>>, fallback: null): Observable<T | null>;
  private read<T>(request: Observable<ApiResponse<T>>, fallback: T | null): Observable<T | null> {
    return request.pipe(
      map(response => response.data),
      catchError(() => {
        this.dataError.set('Some dashboard information could not be loaded. Please try again.');
        return of(fallback);
      })
    );
  }

  protected setRole(code: PersonaCode, event: Event): void {
    const checked = (event.currentTarget as HTMLInputElement).checked;
    this.selectedRoles.update(roles =>
      checked ? [...new Set([...roles, code])] : roles.filter(role => role !== code)
    );
  }

  protected setConsent(event: Event): void {
    this.consentGiven.set((event.currentTarget as HTMLInputElement).checked);
  }

  protected setLanguage(event: Event): void {
    const value = (event.currentTarget as HTMLSelectElement).value;
    if (value === 'hi' || value === 'en') this.selectedLanguage.set(value);
  }

  protected savePreferences(personalizationEnabled: boolean): void {
    if (this.saving || (personalizationEnabled && (!this.consentGiven() || this.selectedRoles().length === 0))) return;
    this.saving = true;
    this.error = '';
    this.preferencesApi.saveMine({
      preferredLanguage: this.selectedLanguage(),
      personalizationEnabled,
      selectedRoles: personalizationEnabled ? this.selectedRoles() : [],
    }).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: response => {
        this.preferences.set(response.data);
        this.selectedRoles.set(response.data.selectedRoles);
        this.language.setLanguage(response.data.preferredLanguage);
        this.onboardingOpen.set(false);
        this.saving = false;
      },
      error: (error: HttpErrorResponse) => {
        this.error = error.error?.errors?.join(' ') || error.error?.message ||
          'Could not save your preferences. Please try again.';
        this.saving = false;
      }
    });
  }

  protected openOnboarding(): void {
    const saved = this.preferences();
    this.selectedRoles.set(saved?.selectedRoles ?? []);
    this.selectedLanguage.set(saved?.preferredLanguage ?? this.language.currentLanguage());
    this.consentGiven.set(false);
    this.error = '';
    this.onboardingOpen.set(true);
  }
}
