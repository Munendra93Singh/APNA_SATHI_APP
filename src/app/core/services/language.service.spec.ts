import { provideZonelessChangeDetection } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { LanguageService } from './language.service';

describe('LanguageService', () => {
  let language: LanguageService;

  beforeEach(() => {
    TestBed.configureTestingModule({ providers: [provideZonelessChangeDetection()] });
    language = TestBed.inject(LanguageService);
  });

  it('starts in Hindi and translates interface labels', () => {
    expect(language.currentLanguage()).toBe('hi');
    expect(language.translate('Dashboard')).toBe('डैशबोर्ड');
  });

  it('toggles the shared interface language to English and back', () => {
    language.toggle();
    expect(language.currentLanguage()).toBe('en');
    expect(language.translate('Dashboard')).toBe('Dashboard');
    language.toggle();
    expect(language.currentLanguage()).toBe('hi');
  });
});
