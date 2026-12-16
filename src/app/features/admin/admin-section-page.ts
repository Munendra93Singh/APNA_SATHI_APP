import { Component, DestroyRef, OnInit, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { ActivatedRoute } from '@angular/router';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { catchError, map, of, switchMap, tap } from 'rxjs';
import { ApiService } from '../../core/services/api.service';

interface AdminAuditEntry {
  id: string;
  actorUserId: string | null;
  action: string;
  entityName: string;
  entityId: string | null;
  createdAt: string;
}

@Component({
  selector: 'app-admin-section-page',
  imports: [DatePipe],
  template: `
    <section class="admin-section">
      <p class="eyebrow">ADMINISTRATION</p>
      <h1>{{ page().title }}</h1>
      <p class="description">{{ page().description }}</p>
      @if (page().endpoint === 'roles') {
        @if (error()) { <p class="error" role="alert">{{ error() }}</p> }
        <div class="role-list">
          @for (role of roles(); track role) { <span>{{ role }}</span> }
          @empty { @if (loaded()) { <p>No roles are configured.</p> } }
        </div>
      } @else if (page().endpoint === 'audit-logs') {
        @if (error()) { <p class="error" role="alert">{{ error() }}</p> }
        <div class="audit-list">
          @for (entry of logs(); track entry.id) {
            <article><strong>{{ entry.action }}</strong><span>{{ entry.entityName }} · {{ entry.entityId || '—' }}</span><small>{{ entry.createdAt | date:'medium' }} · actor {{ entry.actorUserId || '—' }}</small></article>
          }
          @empty { @if (loaded()) { <p>No administrative actions have been recorded.</p> } }
        </div>
      } @else {
        <div class="incomplete"><strong>Not implemented yet</strong><span>This section is not connected to a management API. No placeholder records or actions are shown.</span></div>
      }
    </section>
  `,
  styles: [`
    :host { display: block; }
    .admin-section { display: grid; gap: 10px; }
    .eyebrow { margin: 0; color: #74839b; font-size: 9px; font-weight: 850; letter-spacing: .13em; }
    h1 { margin: 0; color: #24334e; font-size: 24px; font-weight: 850; }
    .description { max-width: 760px; margin: 0; color: #7b879a; font-size: 12px; line-height: 1.6; }
    .incomplete, .role-list, .audit-list { border: 1px solid #e6ebf3; border-radius: 11px; padding: 14px; background: #fff; }
    .incomplete { display: grid; gap: 5px; color: #42516a; font-size: 11px; }
    .incomplete span { color: #8792a4; }
    .role-list { display: flex; flex-wrap: wrap; gap: 7px; }
    .role-list span { border-radius: 20px; padding: 6px 10px; background: #edf3ff; color: #315fb4; font-size: 10px; }
    .audit-list { display: grid; padding: 0 14px; }
    .audit-list article { display: grid; grid-template-columns: 1fr 1fr auto; gap: 10px; border-bottom: 1px solid #edf0f5; padding: 10px 0; color: #65728a; font-size: 10px; }
    .audit-list strong { color: #3a4860; }
    .audit-list small { color: #8994a6; }
    .error { color: #b42318; font-size: 11px; }
    @media (max-width: 650px) { .audit-list article { grid-template-columns: 1fr; gap: 4px; } }
  `]
})
export class AdminSectionPage implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly api = inject(ApiService);
  private readonly destroyRef = inject(DestroyRef);

  protected readonly page = signal(this.route.snapshot.data as { title: string; description: string; endpoint?: string });
  protected readonly roles = signal<string[]>([]);
  protected readonly logs = signal<AdminAuditEntry[]>([]);
  protected readonly error = signal('');
  protected readonly loaded = signal(false);

  ngOnInit(): void {
    this.route.data.pipe(
      map(data => data as { title: string; description: string; endpoint?: string }),
      tap(data => {
        this.page.set(data);
        this.error.set('');
        this.loaded.set(false);
      }),
      switchMap(data => {
        if (data.endpoint === 'roles') {
          return this.api.getAdmin<string[]>('roles').pipe(
            tap(response => this.roles.set(response.data)),
            map(() => true),
            catchError(error => {
              this.error.set(error.error?.message ?? 'Could not load roles.');
              return of(true);
            })
          );
        }
        if (data.endpoint === 'audit-logs') {
          return this.api.getAdmin<AdminAuditEntry[]>('audit-logs').pipe(
            tap(response => this.logs.set(response.data)),
            map(() => true),
            catchError(error => {
              this.error.set(error.error?.message ?? 'Could not load administrative audit logs.');
              return of(true);
            })
          );
        }
        return Promise.resolve(true);
      }),
      takeUntilDestroyed(this.destroyRef)
    ).subscribe({
      next: () => this.loaded.set(true),
      error: error => {
        this.error.set(error.error?.message ?? 'Could not load this administrative data.');
        this.loaded.set(true);
      }
    });
  }
}
