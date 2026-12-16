import { Injectable, inject } from '@angular/core';
import { ApiResponse, ApiService } from './api.service';

export type PersonaCode =
  | 'farmer' | 'worker' | 'student' | 'homemaker'
  | 'professional' | 'shopkeeper' | 'senior-citizen' | 'other';

export interface UserPreferences {
  preferredLanguage: 'hi' | 'en';
  personalizationEnabled: boolean;
  onboardingCompleted: boolean;
  selectedRoles: PersonaCode[];
}

@Injectable({ providedIn: 'root' })
export class PreferencesService {
  private readonly api = inject(ApiService);

  getMine() {
    return this.api.get<UserPreferences>('preferences/me');
  }

  saveMine(preferences: Pick<UserPreferences, 'preferredLanguage' | 'personalizationEnabled' | 'selectedRoles'>) {
    return this.api.put<UserPreferences>('preferences/me', preferences);
  }
}
