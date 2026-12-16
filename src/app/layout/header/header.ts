import { Component, DestroyRef, inject } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { RouterLink } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';
import { LanguageService, TranslatePipe } from '../../core/services/language.service';
import { PreferencesService } from '../../core/services/preferences.service';
import { of, switchMap } from 'rxjs';

@Component({
  selector: 'app-header',
  imports: [RouterLink, TranslatePipe],
  templateUrl: './header.html',
  styleUrl: './header.css',
})
export class Header {
  protected readonly auth = inject(AuthService);
  protected readonly language = inject(LanguageService);
  private readonly preferences = inject(PreferencesService);
  private readonly destroyRef = inject(DestroyRef);
  protected logoutError = '';
  protected languageError = '';

  protected changeLanguage(): void {
    const nextLanguage = this.language.currentLanguage() === 'hi' ? 'en' : 'hi';
    this.language.setLanguage(nextLanguage);
    this.languageError = '';
    if (!this.auth.isAuthenticated()) return;

    this.preferences.getMine().pipe(
      switchMap(response => response.data.onboardingCompleted
        ? this.preferences.saveMine({ ...response.data, preferredLanguage: nextLanguage })
        : of(response)),
      takeUntilDestroyed(this.destroyRef)
    ).subscribe({
      error: () => this.languageError = 'Language changed for this session but could not be saved to your account.'
    });
  }

  protected logout(): void {
    this.logoutError = '';
    this.auth.logout().subscribe({
      error: () => this.logoutError = 'Could not revoke the server session. Signed out locally.'
    });
  }
}
