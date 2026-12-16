import { provideZonelessChangeDetection } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { environment } from '../../../environments/environment';
import { Household } from './household';

describe('Household', () => {
  let http: HttpTestingController;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Household],
      providers: [provideZonelessChangeDetection(), provideHttpClient(), provideHttpClientTesting()],
    }).compileComponents();
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('loads real monthly totals and saves a validated transaction through the API', () => {
    const fixture = TestBed.createComponent(Household);
    fixture.detectChanges();
    http.expectOne(`${environment.apiUrl}/transactions/categories`).flush({
      success: true,
      message: 'Categories retrieved',
      data: [{ id: 'food-category', name: 'Food', type: 'Expense' }],
      errors: [],
    });
    http.expectOne(request => request.urlWithParams.startsWith(`${environment.apiUrl}/transactions?`)).flush({
      success: true,
      message: 'Transactions retrieved',
      data: { items: [], total: 0, income: 0, expenses: 0, balance: 0 },
      errors: [],
    });

    const household = fixture.componentInstance;
    household.form.setValue({
      type: 'Expense',
      amount: 125,
      categoryId: 'food-category',
      transactionDate: '2026-12-15',
      description: 'Groceries',
    });
    household.submit();

    const createRequest = http.expectOne(`${environment.apiUrl}/transactions`);
    expect(createRequest.request.body).toEqual({
      type: 'Expense',
      amount: 125,
      categoryId: 'food-category',
      transactionDate: new Date('2026-12-15T00:00:00').toISOString(),
      description: 'Groceries',
    });
    createRequest.flush({
      success: true,
      message: 'Transaction created',
      data: {
        id: 'transaction-1',
        type: 'Expense',
        amount: 125,
        categoryId: 'food-category',
        categoryName: 'Food',
        transactionDate: '2026-12-15T00:00:00Z',
        description: 'Groceries',
      },
      errors: [],
    });
    http.expectOne(request => request.urlWithParams.startsWith(`${environment.apiUrl}/transactions?`)).flush({
      success: true,
      message: 'Transactions retrieved',
      data: {
        items: [{
          id: 'transaction-1',
          type: 'Expense',
          amount: 125,
          categoryId: 'food-category',
          categoryName: 'Food',
          transactionDate: '2026-12-15T00:00:00Z',
          description: 'Groceries',
        }],
        total: 1,
        income: 0,
        expenses: 125,
        balance: -125,
      },
      errors: [],
    });

    expect(household.transactions().length).toBe(1);
    expect(household.expenses()).toBe(125);
    expect(household.balance()).toBe(-125);
  });

  it('shows an explicit load error instead of demo ledger data', () => {
    const fixture = TestBed.createComponent(Household);
    fixture.detectChanges();
    http.expectOne(`${environment.apiUrl}/transactions/categories`).flush({
      success: true, message: 'Categories retrieved', data: [], errors: [],
    });
    http.expectOne(request => request.urlWithParams.startsWith(`${environment.apiUrl}/transactions?`))
      .flush('Database unavailable', { status: 503, statusText: 'Service Unavailable' });

    expect(fixture.componentInstance.transactions()).toEqual([]);
    expect(fixture.componentInstance.errorMessage()).toBe('Could not load your transactions.');
  });
});
