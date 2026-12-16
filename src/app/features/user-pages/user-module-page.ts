import { DatePipe, DecimalPipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, DestroyRef, inject, signal } from '@angular/core';
import { takeUntilDestroyed, toSignal } from '@angular/core/rxjs-interop';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { forkJoin, Observable } from 'rxjs';
import { ApiResponse, ApiService } from '../../core/services/api.service';

interface ModuleItem {
  id: string;
  fullName?: string;
  mobileNumber?: string;
  email?: string | null;
  relationship?: string | null;
  notes?: string | null;
  name?: string;
  title?: string;
  description?: string | null;
  key?: string;
  value?: string;
  category?: string;
  status?: string;
  priority?: string;
  dueAt?: string;
  remindAt?: string;
  expiryDate?: string | null;
  isOwner?: boolean;
  memberCount?: number;
  transactionDate?: string;
  amount?: number;
  type?: string;
  categoryName?: string;
}

interface Preferences {
  preferredLanguage: string;
  personalizationEnabled: boolean;
  onboardingCompleted: boolean;
  selectedRoles: string[];
}

interface LifeSummary {
  finance: { income: number; expenses: number; balance: number };
  outstandingLoans: number;
}

interface TransactionList {
  items: ModuleItem[];
}

@Component({
  selector: 'app-user-module-page',
  imports: [DatePipe, DecimalPipe, ReactiveFormsModule],
  templateUrl: './user-module-page.html',
  styleUrl: './user-module-page.css',
})
export class UserModulePage {
  private readonly route = inject(ActivatedRoute);
  private readonly api = inject(ApiService);
  private readonly destroyRef = inject(DestroyRef);
  private readonly fb = inject(FormBuilder);
  protected readonly page = toSignal(this.route.data, { initialValue: this.route.snapshot.data });
  protected readonly module = this.route.snapshot.url[0]?.path ?? '';
  protected readonly items = signal<ModuleItem[]>([]);
  protected readonly summary = signal<LifeSummary | null>(null);
  protected readonly selectedRoles = signal<string[]>([]);
  protected readonly loading = signal(true);
  protected readonly saving = signal(false);
  protected readonly error = signal('');
  protected readonly success = signal('');
  protected readonly editingId = signal<string | null>(null);
  protected readonly availableRoles = [
    { code: 'farmer', label: 'Farmer' },
    { code: 'worker', label: 'Worker' },
    { code: 'student', label: 'Student' },
    { code: 'homemaker', label: 'Homemaker' },
    { code: 'professional', label: 'Professional' },
    { code: 'shopkeeper', label: 'Shopkeeper' },
    { code: 'senior-citizen', label: 'Senior citizen' },
    { code: 'other', label: 'Other' },
  ];

  protected readonly form = this.fb.nonNullable.group({
    fullName: [''],
    mobileNumber: [''],
    email: [''],
    relationship: [''],
    notes: [''],
    title: [''],
    description: [''],
    dueAt: [this.defaultDateTime()],
    priority: ['Normal'],
    key: [''],
    value: [''],
    category: ['Other'],
    expiryDate: [''],
  });
  protected readonly preferencesForm = this.fb.nonNullable.group({
    preferredLanguage: ['hi'],
    personalizationEnabled: [false],
  });

  constructor() {
    this.load();
  }

  protected submit(): void {
    this.error.set('');
    this.success.set('');

    if (this.module === 'settings') {
      this.savePreferences();
      return;
    }

    const values = this.form.getRawValue();
    let request: Observable<ApiResponse<unknown>>;
    let successMessage: string;

    if (this.module === 'tasks' || this.module === 'reminders') {
      if (!values.title.trim() || !values.dueAt) {
        this.error.set('Enter a title and date/time.');
        return;
      }
      const date = new Date(values.dueAt);
      if (Number.isNaN(date.getTime())) {
        this.error.set('Enter a valid date and time.');
        return;
      }
      const payload = {
        title: values.title.trim(),
        description: values.description.trim() || null,
      };
      request = this.module === 'tasks'
        ? this.api.post('life/tasks', { ...payload, dueAt: date.toISOString(), priority: values.priority })
        : this.api.post('life/reminders', { ...payload, remindAt: date.toISOString() });
      successMessage = this.module === 'tasks' ? 'Task saved.' : 'Reminder saved.';
    } else if (this.module === 'memory') {
      if (!values.key.trim() || !values.value.trim()) {
        this.error.set('Enter both a name and saved information.');
        return;
      }
      request = this.api.put('life/memories', { key: values.key.trim(), value: values.value.trim() });
      successMessage = 'Information saved.';
    } else if (this.module === 'documents') {
      if (!values.title.trim() || !values.category.trim()) {
        this.error.set('Enter a document name and category.');
        return;
      }
      const expiryDate = values.expiryDate
        ? new Date(`${values.expiryDate}T00:00:00`).toISOString()
        : null;
      request = this.api.post('life/documents', {
        title: values.title.trim(),
        category: values.category.trim(),
        expiryDate,
      });
      successMessage = 'Document details saved. The file itself was not uploaded.';
    } else if (this.module === 'family') {
      if (!values.title.trim()) {
        this.error.set('Enter a family circle name.');
        return;
      }
      request = this.api.post('life/family', { name: values.title.trim() });
      successMessage = 'Family circle created.';
    } else if (this.module === 'contacts') {
      const { fullName, mobileNumber, email, relationship, notes } = values;
      if (!fullName.trim() || (!mobileNumber.trim() && !email.trim())) {
        this.error.set('Enter a name and at least a phone number or email.');
        return;
      }
      const payload = {
        fullName: fullName.trim(),
        mobileNumber: mobileNumber.trim(),
        email: email.trim() || null,
        relationship: relationship.trim() || null,
        notes: notes.trim() || null,
      };
      const id = this.editingId();
      request = id
        ? this.api.put(`contacts/${id}`, payload)
        : this.api.post('contacts', payload);
      successMessage = id ? 'Contact updated.' : 'Contact saved.';
    } else {
      return;
    }

    this.saveRequest(request, successMessage);
  }

  protected toggleRole(event: Event, role: string): void {
    const checked = (event.currentTarget as HTMLInputElement).checked;
    this.selectedRoles.update(roles =>
      checked ? [...roles, role] : roles.filter(selected => selected !== role));
  }

  protected savePreferences(): void {
    const preferences = this.preferencesForm.getRawValue();
    if (preferences.personalizationEnabled && this.selectedRoles().length === 0) {
      this.error.set('Choose at least one interest to enable personalization.');
      return;
    }
    this.error.set('');
    this.success.set('');
    this.saveRequest(
      this.api.put<Preferences>('preferences/me', {
        ...preferences,
        selectedRoles: this.selectedRoles(),
      }),
      'Settings saved.',
      false,
    );
  }

  protected completeTask(id: string): void {
    this.saveRequest(this.api.patch(`life/tasks/${id}/complete`, {}), 'Task completed.');
  }

  protected updateReminder(id: string, status: 'Completed' | 'Cancelled'): void {
    this.saveRequest(
      this.api.patch(`life/reminders/${id}/status`, { status }),
      status === 'Completed' ? 'Reminder completed.' : 'Reminder cancelled.',
    );
  }

  protected removeItem(item: ModuleItem): void {
    if (!window.confirm('Delete this saved item?')) return;
    const path = this.module === 'memory'
      ? `life/memories/${encodeURIComponent(item.key ?? '')}`
      : this.module === 'contacts'
        ? `contacts/${item.id}`
      : this.module === 'documents'
        ? `life/documents/${item.id}`
        : `life/tasks/${item.id}`;
    this.saveRequest(this.api.delete(path), 'Item deleted.');
  }

  protected editContact(item: ModuleItem): void {
    this.editingId.set(item.id);
    this.form.patchValue({
      fullName: item.fullName ?? '',
      mobileNumber: item.mobileNumber ?? '',
      email: item.email ?? '',
      relationship: item.relationship ?? '',
      notes: item.notes ?? '',
    });
  }

  protected cancelEdit(): void {
    this.resetForm();
  }

  private load(): void {
    this.loading.set(true);
    this.error.set('');
    switch (this.module) {
      case 'tasks':
        this.loadList(this.api.get<ModuleItem[]>('life/tasks'));
        break;
      case 'reminders':
        this.loadList(this.api.get<ModuleItem[]>('life/reminders'));
        break;
      case 'memory':
        this.loadList(this.api.get<ModuleItem[]>('life/memories'));
        break;
      case 'documents':
        this.loadList(this.api.get<ModuleItem[]>('life/documents'));
        break;
      case 'family':
        this.loadList(this.api.get<ModuleItem[]>('life/family'));
        break;
      case 'contacts':
        this.loadList(this.api.get<ModuleItem[]>('contacts'));
        break;
      case 'settings':
        this.api.get<Preferences>('preferences/me').pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
          next: response => {
            this.preferencesForm.patchValue({
              preferredLanguage: response.data.preferredLanguage,
              personalizationEnabled: response.data.personalizationEnabled,
            });
            this.selectedRoles.set(response.data.selectedRoles);
            this.loading.set(false);
          },
          error: error => this.failLoad(error),
        });
        break;
      case 'reports':
        this.loadReports();
        break;
      default:
        this.loading.set(false);
        this.error.set('This section is not connected to a database workflow yet.');
    }
  }

  private loadList(request: Observable<ApiResponse<ModuleItem[]>>): void {
    request.pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: response => {
        this.items.set(response.data);
        this.loading.set(false);
      },
      error: error => this.failLoad(error),
    });
  }

  private loadReports(): void {
    forkJoin({
      summary: this.api.get<LifeSummary>('life/today'),
      transactions: this.api.get<TransactionList>('transactions?page=1&pageSize=50'),
    }).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: response => {
        this.summary.set(response.summary.data);
        this.items.set(response.transactions.data.items);
        this.loading.set(false);
      },
      error: error => this.failLoad(error),
    });
  }

  private saveRequest<T>(
    request: Observable<ApiResponse<T>>,
    successMessage: string,
    reload = true,
  ): void {
    if (this.saving()) return;
    this.saving.set(true);
    request.pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: () => {
        this.success.set(successMessage);
        this.saving.set(false);
        this.resetForm();
        if (reload) this.load();
      },
      error: error => {
        this.error.set(this.apiError(error, 'Could not save your changes.'));
        this.saving.set(false);
      },
    });
  }

  private resetForm(): void {
    this.form.reset({
      fullName: '',
      mobileNumber: '',
      email: '',
      relationship: '',
      notes: '',
      title: '',
      description: '',
      dueAt: this.defaultDateTime(),
      priority: 'Normal',
      key: '',
      value: '',
      category: 'Other',
      expiryDate: '',
    });
    this.editingId.set(null);
  }

  private defaultDateTime(): string {
    const date = new Date(Date.now() + 60 * 60 * 1000);
    const pad = (value: number) => String(value).padStart(2, '0');
    return `${date.getFullYear()}-${pad(date.getMonth() + 1)}-${pad(date.getDate())}T${pad(date.getHours())}:${pad(date.getMinutes())}`;
  }

  private failLoad(error: HttpErrorResponse): void {
    this.error.set(this.apiError(error, 'Could not load this section.'));
    this.loading.set(false);
  }

  private apiError(error: HttpErrorResponse, fallback: string): string {
    return error.error?.errors?.join(' ') || error.error?.message || fallback;
  }
}
