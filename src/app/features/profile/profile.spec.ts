import { provideZonelessChangeDetection } from '@angular/core';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting, HttpTestingController } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { environment } from '../../../environments/environment';
import { AuthService, AuthenticatedProfile } from '../../core/services/auth.service';
import { Profile } from './profile';

describe('Profile', () => {
  let http: HttpTestingController;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Profile],
      providers: [
        provideZonelessChangeDetection(),
        provideRouter([]),
        provideHttpClient(),
        provideHttpClientTesting(),
      ],
    }).compileComponents();
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('shows the login profile on first entry while refreshing it from the API', () => {
    const profile: AuthenticatedProfile = {
      fullName: 'Test User',
      mobileNumber: '9876543210',
      email: null,
      village: 'Aonla',
      district: 'Bareilly',
      state: 'Uttar Pradesh',
      userType: 'Family',
    };
    const auth = TestBed.inject(AuthService);

    auth.login(profile.mobileNumber, 'test-password').subscribe();
    http.expectOne(`${environment.apiUrl}/auth/login`).flush({
      success: true,
      message: 'Login successful',
      data: { accessToken: 'test-token', expiresIn: 900, profile },
      errors: [],
    });

    const fixture = TestBed.createComponent(Profile);
    fixture.detectChanges();

    expect(fixture.nativeElement.textContent).toContain('Test User');
    expect(fixture.nativeElement.textContent).not.toContain('Loading your profile...');

    http.expectOne(`${environment.apiUrl}/profile/me`).flush({
      success: true,
      message: 'Profile retrieved',
      data: profile,
      errors: [],
    });
    expect(fixture.nativeElement.textContent).toContain('Aonla');
  });
});
