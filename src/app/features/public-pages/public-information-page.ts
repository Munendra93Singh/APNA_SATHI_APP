import { Component, inject } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { toSignal } from '@angular/core/rxjs-interop';

@Component({
  selector: 'app-public-information-page',
  imports: [RouterLink],
  template: `
    <section class="info-page">
      <p class="info-eyebrow">APNA SATHI</p>
      <h1>{{ page()['title'] }}</h1>
      <p>{{ page()['description'] }}</p>
      <div class="info-links">
        <a routerLink="/features">Explore features</a>
        <a routerLink="/register">Create an account</a>
      </div>
    </section>
  `,
  styles: [`
    :host { display: block; }
    .info-page { max-width: 780px; margin: 28px auto; border: 1px solid #e7ebf3; border-radius: 20px; padding: clamp(24px, 5vw, 52px); background: #fff; box-shadow: 0 12px 34px #1a31590b; }
    .info-eyebrow { margin: 0 0 10px; color: #3971cf; font-size: 10px; font-weight: 850; letter-spacing: .14em; }
    h1 { margin: 0; color: #23334f; font-size: clamp(28px, 4vw, 40px); letter-spacing: -.04em; }
    .info-page > p:last-of-type { margin: 16px 0 0; color: #67758c; font-size: 14px; line-height: 1.8; }
    .info-links { display: flex; flex-wrap: wrap; gap: 12px; margin-top: 24px; }
    .info-links a { border-radius: 9px; padding: 10px 13px; background: #edf3ff; color: #315fb4; font-size: 12px; font-weight: 700; text-decoration: none; }
  `]
})
export class PublicInformationPage {
  private readonly route = inject(ActivatedRoute);
  protected readonly page = toSignal(this.route.data, { initialValue: this.route.snapshot.data });
}
