import { HttpErrorResponse } from '@angular/common/http';
import { Component, DestroyRef, OnInit, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { AuthService, AuthenticatedProfile } from '../../core/services/auth.service';
import { ApiService } from '../../core/services/api.service';
import { TranslatePipe } from '../../core/services/language.service';

@Component({
  selector: 'app-profile',
  imports: [ReactiveFormsModule, TranslatePipe],
  templateUrl: './profile.html',
  styleUrl: './profile.css',
})
export class Profile implements OnInit {
  private readonly api = inject(ApiService);
  private readonly auth = inject(AuthService);
  private readonly destroyRef = inject(DestroyRef);
  private readonly fb = inject(FormBuilder);
  protected readonly profile = signal<AuthenticatedProfile | null>(null);
  protected loading = true;
  protected saving = false;
  protected error = '';
  protected success = '';
  protected readonly form = this.fb.nonNullable.group({
    fullName: ['', Validators.required],
    mobileNumber: [{ value: '', disabled: true }],
    email: ['', Validators.email],
    village: ['', Validators.required],
    district: ['', Validators.required],
    state: ['', Validators.required],
  });

  ngOnInit(): void {
    const cachedProfile = this.auth.currentProfile();
    if (cachedProfile) this.applyProfile(cachedProfile);
    this.loadProfile();
  }

  protected submit(): void {
    this.error = '';
    this.success = '';
    if (this.form.invalid || this.saving) {
      this.form.markAllAsTouched();
      return;
    }

    this.saving = true;
    const { fullName, email, village, district, state } = this.form.getRawValue();
    this.api.put<AuthenticatedProfile>('profile/me', { fullName, email: email || null, village, district, state })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: response => {
          this.applyProfile(response.data);
          this.auth.updateProfile(response.data);
          this.success = 'Profile updated successfully.';
          this.saving = false;
        },
        error: (error: HttpErrorResponse) => {
          this.error = error.error?.errors?.join(' ') || error.error?.message ||
            'Could not save your profile. Please try again.';
          this.saving = false;
        }
      });
  }

  private loadProfile(): void {
    this.api.get<AuthenticatedProfile>('profile/me').pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: response => {
        this.applyProfile(response.data);
        this.auth.updateProfile(response.data);
      },
      error: (error: HttpErrorResponse) => {
        this.error = error.error?.message || 'Could not load your profile.';
        this.loading = false;
      }
    });
  }

  private applyProfile(profile: AuthenticatedProfile): void {
    this.profile.set(profile);
    this.form.patchValue({
      fullName: profile.fullName,
      mobileNumber: profile.mobileNumber,
      email: profile.email ?? '',
      village: profile.village,
      district: profile.district,
      state: profile.state,
    });
    this.loading = false;
  }
}
