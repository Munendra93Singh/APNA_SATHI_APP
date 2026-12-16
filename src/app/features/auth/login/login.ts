import { Component } from '@angular/core';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { AuthService } from '../../../core/services/auth.service';
import { TranslatePipe } from '../../../core/services/language.service';

@Component({
  selector: 'app-login',
  imports: [ReactiveFormsModule, RouterLink, TranslatePipe],
  templateUrl: './login.html',
  styleUrl: './login.css',
})
export class Login {
  protected form;
  protected error = '';
  protected registered = false;
  protected submitting = false;
  private readonly returnUrl: string;
  constructor(private fb: FormBuilder, private auth: AuthService, private router: Router, route: ActivatedRoute) {
    this.registered = route.snapshot.queryParamMap.get('registered') === 'true';
    const requestedUrl = route.snapshot.queryParamMap.get('returnUrl');
    this.returnUrl = requestedUrl && (requestedUrl.startsWith('/app/') || requestedUrl.startsWith('/admin/'))
      ? requestedUrl
      : '/app/dashboard';
    this.form = this.fb.nonNullable.group({
      mobile: ['', [Validators.required, Validators.pattern(/^[6-9]\d{9}$/)]],
      password: ['', [Validators.required, Validators.minLength(8)]]
    });
  }
  submit(): void {
    this.error = '';
    if (this.form.invalid || this.submitting) {
      this.form.markAllAsTouched();
      return;
    }

    this.submitting = true;
    const { mobile, password } = this.form.getRawValue();
    this.auth.login(mobile, password).subscribe({
      next: () => void this.router.navigateByUrl(this.returnUrl),
      error: (error: HttpErrorResponse) => {
        this.error = error.error?.errors?.join(' ') || error.error?.message ||
          'Login failed. Check the API and database connection.';
        this.submitting = false;
      }
    });
  }
}
