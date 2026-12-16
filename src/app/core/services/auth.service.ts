import { Injectable, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, finalize, map, Observable, of, shareReplay, tap, throwError } from 'rxjs';
import { ApiResponse, ApiService } from './api.service';

export interface AuthTokenResponse {
  accessToken: string;
  expiresIn: number;
  fullName?: string;
  profile?: AuthenticatedProfile;
}

export interface AuthenticatedProfile {
  fullName: string;
  mobileNumber: string;
  email: string | null;
  village: string;
  district: string;
  state: string;
  userType: string;
}

export interface RegistrationRequest {
  fullName: string;
  mobileNumber: string;
  email: string | null;
  password: string;
  village: string;
  district: string;
  state: string;
  userType: string;
}

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly api = inject(ApiService);
  private readonly router = inject(Router);
  private readonly tokenState = signal<string | null>(null);
  private readonly profileState = signal<AuthenticatedProfile | null>(null);
  private refreshRequest?: Observable<ApiResponse<AuthTokenResponse>>;

  readonly accessToken = this.tokenState.asReadonly();
  readonly currentProfile = this.profileState.asReadonly();
  readonly isAuthenticated = () => this.tokenState() !== null;

  register(request: RegistrationRequest) {
    return this.api.post<{ id: string; fullName: string }>('auth/register', request);
  }

  login(mobileNumber: string, password: string) {
    return this.api.post<AuthTokenResponse>('auth/login', { mobileNumber, password }).pipe(
      tap(response => {
        this.tokenState.set(response.data.accessToken);
        this.profileState.set(response.data.profile ?? null);
      })
    );
  }

  updateProfile(profile: AuthenticatedProfile): void {
    this.profileState.set(profile);
  }

  refresh(): Observable<ApiResponse<AuthTokenResponse>> {
    if (!this.refreshRequest) {
      this.refreshRequest = this.api.post<AuthTokenResponse>('auth/refresh', {}).pipe(
        tap(response => this.tokenState.set(response.data.accessToken)),
        finalize(() => this.refreshRequest = undefined),
        shareReplay(1)
      );
    }
    return this.refreshRequest;
  }

  restoreSession(): Observable<boolean> {
    if (this.isAuthenticated()) return of(true);
    return this.refresh().pipe(
      map(() => true),
      catchError(() => {
        this.tokenState.set(null);
        return of(false);
      })
    );
  }

  logout(): Observable<ApiResponse<null>> {
    return this.api.post<null>('auth/logout', {}).pipe(
      tap(() => this.finishLogout()),
      catchError(error => {
        this.finishLogout();
        return throwError(() => error);
      })
    );
  }

  clearSession(): void {
    this.tokenState.set(null);
    this.profileState.set(null);
  }

  private finishLogout(): void {
    this.tokenState.set(null);
    void this.router.navigate(['/login']);
  }
}
