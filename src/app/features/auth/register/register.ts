import { Component } from '@angular/core';
import { AbstractControl, ReactiveFormsModule, FormBuilder, ValidationErrors, ValidatorFn, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { AuthService } from '../../../core/services/auth.service';
import { TranslatePipe } from '../../../core/services/language.service';

const passwordsMatch: ValidatorFn = (control: AbstractControl): ValidationErrors | null =>
  control.get('password')?.value === control.get('confirmPassword')?.value ? null : { passwordMismatch: true };

@Component({
  selector: 'app-register',
  imports: [ReactiveFormsModule, RouterLink, TranslatePipe],
  templateUrl: './register.html',
  styleUrl: './register.css',
})
export class Register {
  protected form;
  protected error = '';
  protected submitting = false;

  constructor(private fb: FormBuilder, private auth: AuthService, private router: Router) {
    this.form = this.fb.nonNullable.group({
      fullName: ['', Validators.required], mobile: ['', [Validators.required, Validators.pattern(/^[6-9]\d{9}$/)]],
      email: ['', Validators.email], password: ['', [Validators.required, Validators.minLength(8)]],
      confirmPassword: ['', Validators.required],
      village: ['', Validators.required], district: ['Bareilly', Validators.required],
      state: ['Uttar Pradesh', Validators.required], userType: ['Family', Validators.required]
    }, { validators: passwordsMatch });
  }

  submit(): void {
    this.error = '';
    if (this.form.invalid || this.submitting) {
      this.form.markAllAsTouched();
      return;
    }

    this.submitting = true;
    const value = this.form.getRawValue();
    this.auth.register({
      fullName: value.fullName.trim(),
      mobileNumber: value.mobile,
      email: value.email.trim() || null,
      password: value.password,
      village: value.village.trim(),
      district: value.district.trim(),
      state: value.state.trim(),
      userType: value.userType
    }).subscribe({
      next: () => void this.router.navigate(['/login'], { queryParams: { registered: 'true' } }),
      error: (error: HttpErrorResponse) => {
        this.error = error.error?.errors?.join(' ') || error.error?.message ||
          'Registration could not be completed. Check the API and database connection.';
        this.submitting = false;
      }
    });
  }
}
