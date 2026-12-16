import { DatePipe, DecimalPipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, DestroyRef, OnInit, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { ApiService } from '../../core/services/api.service';
import { TranslatePipe } from '../../core/services/language.service';

interface MandiPrice {
  id: string;
  crop: string;
  mandi: string;
  district: string;
  minimumPrice: number;
  maximumPrice: number;
  modalPrice: number;
  priceDate: string;
  dataSource: string;
}

interface MandiResponse {
  items: MandiPrice[];
  isLiveData: boolean;
  notice: string;
}

interface FarmingExpense {
  id: string;
  category: string;
  amount: number;
  expenseDate: string;
  description: string | null;
}

interface FarmingSale {
  id: string;
  cropName: string;
  quantity: number;
  amount: number;
  saleDate: string;
}

interface FarmerSummary {
  expenses: FarmingExpense[];
  sales: FarmingSale[];
  totalExpenses: number;
  totalSales: number;
  profitLoss: number;
}

interface CropIssue {
  id: string;
  cropName: string;
  symptoms: string;
  status: string;
  createdAt: string;
}

@Component({
  selector: 'app-farmer',
  imports: [DatePipe, DecimalPipe, ReactiveFormsModule, TranslatePipe],
  templateUrl: './farmer.html',
  styleUrl: './farmer.css',
})
export class Farmer implements OnInit {
  private readonly api = inject(ApiService);
  private readonly destroyRef = inject(DestroyRef);
  private readonly fb = inject(FormBuilder);
  protected readonly mandiPrices = signal<MandiPrice[]>([]);
  protected readonly mandiNotice = signal('');
  protected readonly mandiLoading = signal(true);
  protected readonly summary = signal<FarmerSummary>({
    expenses: [], sales: [], totalExpenses: 0, totalSales: 0, profitLoss: 0,
  });
  protected readonly cropIssues = signal<CropIssue[]>([]);
  protected readonly loading = signal(true);
  protected readonly saving = signal(false);
  protected readonly error = signal('');
  protected readonly success = signal('');
  protected readonly filters = this.fb.nonNullable.group({ district: [''], mandi: [''], crop: [''] });
  protected readonly expenseForm = this.fb.nonNullable.group({
    category: ['Seeds'],
    amount: [0],
    expenseDate: [this.today()],
    description: [''],
  });
  protected readonly saleForm = this.fb.nonNullable.group({
    cropName: [''],
    quantity: [0],
    amount: [0],
    saleDate: [this.today()],
  });
  protected readonly issueForm = this.fb.nonNullable.group({
    cropName: [''],
    symptoms: [''],
  });

  ngOnInit(): void {
    this.loadMandiPrices();
    this.loadSummary();
    this.loadCropIssues();
  }

  protected searchMandi(): void {
    this.loadMandiPrices();
  }

  protected saveExpense(): void {
    const form = this.expenseForm.getRawValue();
    if (!form.category.trim() || form.amount <= 0 || !form.expenseDate) {
      this.error.set('Enter an expense category, positive amount and date.');
      return;
    }
    this.save('farmer/expenses', {
      category: form.category.trim(),
      amount: form.amount,
      expenseDate: new Date(`${form.expenseDate}T00:00:00`).toISOString(),
      description: form.description.trim() || null,
    }, 'Farm expense saved.');
  }

  protected saveSale(): void {
    const form = this.saleForm.getRawValue();
    if (!form.cropName.trim() || form.quantity <= 0 || form.amount <= 0 || !form.saleDate) {
      this.error.set('Enter a crop, positive quantity and amount, and sale date.');
      return;
    }
    this.save('farmer/sales', {
      cropName: form.cropName.trim(),
      quantity: form.quantity,
      amount: form.amount,
      saleDate: new Date(`${form.saleDate}T00:00:00`).toISOString(),
    }, 'Crop sale saved.');
  }

  protected saveCropIssue(): void {
    const form = this.issueForm.getRawValue();
    if (!form.cropName.trim() || !form.symptoms.trim()) {
      this.error.set('Enter the crop and describe the symptoms.');
      return;
    }
    this.save('farmer/crop-issues', {
      cropName: form.cropName.trim(),
      symptoms: form.symptoms.trim(),
    }, 'Crop issue report saved. A diagnosis provider is not connected.');
  }

  private loadMandiPrices(): void {
    this.mandiLoading.set(true);
    const params = new URLSearchParams();
    const filters = this.filters.getRawValue();
    if (filters.district.trim()) params.set('district', filters.district.trim());
    if (filters.mandi.trim()) params.set('mandi', filters.mandi.trim());
    if (filters.crop.trim()) params.set('crop', filters.crop.trim());
    this.api.get<MandiResponse>(`mandi-prices?${params.toString()}`)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: response => {
          this.mandiPrices.set(response.data.items);
          this.mandiNotice.set(response.data.notice);
          this.mandiLoading.set(false);
        },
        error: error => {
          this.error.set(this.apiError(error, 'Could not load market prices.'));
          this.mandiLoading.set(false);
        },
      });
  }

  private loadSummary(): void {
    this.api.get<FarmerSummary>('farmer/summary')
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: response => {
          this.summary.set(response.data);
          this.loading.set(false);
        },
        error: error => {
          this.error.set(this.apiError(error, 'Could not load farming records.'));
          this.loading.set(false);
        },
      });
  }

  private loadCropIssues(): void {
    this.api.get<CropIssue[]>('farmer/crop-issues')
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: response => this.cropIssues.set(response.data),
        error: error => this.error.set(this.apiError(error, 'Could not load crop issue reports.')),
      });
  }

  private save(path: string, payload: unknown, message: string): void {
    if (this.saving()) return;
    this.saving.set(true);
    this.error.set('');
    this.success.set('');
    this.api.post(path, payload).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: () => {
        this.success.set(message);
        this.saving.set(false);
        this.expenseForm.reset({ category: 'Seeds', amount: 0, expenseDate: this.today(), description: '' });
        this.saleForm.reset({ cropName: '', quantity: 0, amount: 0, saleDate: this.today() });
        this.issueForm.reset({ cropName: '', symptoms: '' });
        this.loadSummary();
        this.loadCropIssues();
      },
      error: (error: HttpErrorResponse) => {
        this.error.set(this.apiError(error, 'Could not save your farming record.'));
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
