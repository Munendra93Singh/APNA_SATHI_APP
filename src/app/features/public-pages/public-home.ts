import { Component, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { LanguageService } from '../../core/services/language.service';

@Component({
  selector: 'app-public-home',
  imports: [RouterLink],
  template: `
    <section class="landing-hero" aria-labelledby="landing-title">
      <img class="landing-hero-image" src="assets/images/apna-sathi-village-hero.jpg" alt="">
      <div class="hero-copy">
        <p>{{ language.currentLanguage() === 'hi' ? 'आप बोलो,' : 'You speak,' }}</p>
        <h1 id="landing-title">APNA SATHI</h1>
        <h2>{{ language.currentLanguage() === 'hi' ? 'आपके जीवन के हर काम को आसान बनाए' : 'Make everyday life a little easier' }}</h2>
        <span>{{ language.currentLanguage() === 'hi' ? 'एक आवाज़, हर समाधान' : 'One voice, everyday support' }}</span>
      </div>
    </section>

    <section class="voice-dock" aria-label="Voice assistant">
      <span class="voice-wave wave-left" aria-hidden="true"><i></i><i></i><i></i><i></i><i></i><i></i><i></i></span>
      <a class="voice-mic" routerLink="/app/assistant" [attr.aria-label]="language.currentLanguage() === 'hi' ? 'आवाज़ सहायक खोलें' : 'Open voice assistant'">
        <svg viewBox="0 0 32 32" aria-hidden="true"><path d="M16 20.5a5 5 0 0 0 5-5v-6a5 5 0 0 0-10 0v6a5 5 0 0 0 5 5Zm8-5a1.5 1.5 0 0 0-3 0 5 5 0 0 1-10 0 1.5 1.5 0 0 0-3 0 8 8 0 0 0 6.5 7.87V27h3v-3.63A8 8 0 0 0 24 15.5Z"/></svg>
      </a>
      <span class="voice-wave wave-right" aria-hidden="true"><i></i><i></i><i></i><i></i><i></i><i></i><i></i></span>
      <div class="voice-copy">
        <h2>{{ language.currentLanguage() === 'hi' ? 'बोलें या टाइप करें' : 'Speak or type' }}</h2>
        <p>{{ language.currentLanguage() === 'hi' ? 'हिंदी या हिंग्लिश में अपनी बात कहें' : 'Talk naturally in Hindi or Hinglish' }}</p>
      </div>
    </section>

    <section class="quick-actions" aria-label="Quick actions">
      @for (action of actions; track action.labelHi) {
        <a class="quick-action" [routerLink]="action.route">
          <span class="action-icon" [class]="action.tone" aria-hidden="true">{{ action.icon }}</span>
          <strong>{{ language.currentLanguage() === 'hi' ? action.labelHi : action.labelEn }}</strong>
        </a>
      }
    </section>

    <section class="trust-strip" aria-label="APNA SATHI principles">
      <div><span>🎙</span><p><strong>{{ language.currentLanguage() === 'hi' ? 'AI वॉइस असिस्टेंट' : 'AI voice assistant' }}</strong><small>{{ language.currentLanguage() === 'hi' ? 'हिंदी में बात करें, काम आसान करें' : 'Speak naturally and simplify tasks' }}</small></p></div>
      <div><span>✓</span><p><strong>{{ language.currentLanguage() === 'hi' ? 'आपकी मंज़ूरी पहले' : 'Your approval comes first' }}</strong><small>{{ language.currentLanguage() === 'hi' ? 'सेव होने से पहले हर काम देखें' : 'Review actions before they are saved' }}</small></p></div>
      <div><span>▥</span><p><strong>{{ language.currentLanguage() === 'hi' ? 'हर काम एक जगह' : 'Everyday tools together' }}</strong><small>{{ language.currentLanguage() === 'hi' ? 'हिसाब, काम, परिवार और बहुत कुछ' : 'Ledger, tasks, family and more' }}</small></p></div>
      <div><span>🌱</span><p><strong>{{ language.currentLanguage() === 'hi' ? 'गांव से शहर तक' : 'For every community' }}</strong><small>{{ language.currentLanguage() === 'hi' ? 'हर भारतीय के लिए, हर जगह' : 'Useful support wherever you live' }}</small></p></div>
    </section>
  `
})
export class PublicHome {
  protected readonly language = inject(LanguageService);
  protected readonly actions = [
    { icon: '▰', tone: 'tone-green', labelHi: 'खर्च जोड़ें', labelEn: 'Add expense', route: '/app/ledger' },
    { icon: '↗', tone: 'tone-green', labelHi: 'आमदनी जोड़ें', labelEn: 'Add income', route: '/app/ledger' },
    { icon: '₹', tone: 'tone-green', labelHi: 'उधार दिया', labelEn: 'Money lent', route: '/app/loans' },
    { icon: '₹', tone: 'tone-green', labelHi: 'उधार लिया', labelEn: 'Money borrowed', route: '/app/loans' },
    { icon: '▦', tone: 'tone-green', labelHi: 'याद दिलाएं', labelEn: 'Reminders', route: '/app/reminders' },
    { icon: '♧', tone: 'tone-green', labelHi: 'कॉन्टैक्ट जोड़ें', labelEn: 'Add contact', route: '/app/contacts' },
    { icon: '▤', tone: 'tone-green', labelHi: 'डॉक्यूमेंट अपलोड करें', labelEn: 'Upload document', route: '/app/documents' }
  ];
}
