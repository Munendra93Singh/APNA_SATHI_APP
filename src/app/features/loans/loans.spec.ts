import { provideZonelessChangeDetection } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { environment } from '../../../environments/environment';
import { Loans } from './loans';

describe('Loans', () => {
  let http: HttpTestingController;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Loans],
      providers: [provideZonelessChangeDetection(), provideHttpClient(), provideHttpClientTesting()],
    }).compileComponents();
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('creates a loan and records a repayment through the API', () => {
    const fixture = TestBed.createComponent(Loans);
    fixture.detectChanges();
    http.expectOne(`${environment.apiUrl}/life/loans`).flush({
      success: true, message: 'Loans retrieved', data: { items: [] }, errors: [],
    });

    const setInput = (name: string, value: string) => {
      const input = fixture.nativeElement.querySelector(`[formControlName="${name}"]`) as HTMLInputElement;
      input.value = value;
      input.dispatchEvent(new Event('input'));
    };
    setInput('counterparty', 'Neighbor');
    setInput('principalAmount', '1000');
    (fixture.nativeElement.querySelector('form.loan-form button[type="submit"]') as HTMLButtonElement).click();

    http.expectOne(`${environment.apiUrl}/life/loans`).flush({
      success: true, message: 'Loan saved', data: { id: 'loan-1' }, errors: [],
    });
    const loan = {
      id: 'loan-1',
      direction: 'Lent' as const,
      counterparty: 'Neighbor',
      principalAmount: 1000,
      repaidAmount: 0,
      remainingAmount: 1000,
      dueDate: null,
      createdAt: '2026-12-16T00:00:00Z',
    };
    http.expectOne(`${environment.apiUrl}/life/loans`).flush({
      success: true, message: 'Loans retrieved', data: { items: [loan] }, errors: [],
    });
    fixture.detectChanges();
    expect(fixture.nativeElement.textContent).toContain('Neighbor');

    const buttons = fixture.nativeElement.querySelectorAll('button') as NodeListOf<HTMLButtonElement>;
    const repaymentButton = Array.from(buttons)
      .find(button => button.textContent?.includes('Record repayment')) as HTMLButtonElement;
    repaymentButton.click();
    fixture.detectChanges();
    setInput('amount', '250');
    setInput('repaymentDate', '2026-12-16');
    (fixture.nativeElement.querySelector('.repayment-form button[type="submit"]') as HTMLButtonElement).click();

    const repaymentRequest = http.expectOne(`${environment.apiUrl}/life/loans/loan-1/repayments`);
    expect(repaymentRequest.request.body.amount).toBe(250);
    expect(repaymentRequest.request.body.repaymentDate).toBe(new Date('2026-12-16T00:00:00').toISOString());
    repaymentRequest.flush({
      success: true, message: 'Repayment saved', data: { id: 'loan-1' }, errors: [],
    });
    http.expectOne(`${environment.apiUrl}/life/loans`).flush({
      success: true,
      message: 'Loans retrieved',
      data: { items: [{ ...loan, repaidAmount: 250, remainingAmount: 750 }] },
      errors: [],
    });
    fixture.detectChanges();
    expect(fixture.nativeElement.textContent).toContain('750');
  });
});
