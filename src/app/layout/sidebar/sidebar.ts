import { Component, DestroyRef, OnInit, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { TranslatePipe } from '../../core/services/language.service';
import { AuthService } from '../../core/services/auth.service';
import { ApiService } from '../../core/services/api.service';
import { catchError, map, of, switchMap } from 'rxjs';

interface SidebarProfile {
  fullName: string;
  village: string;
  district: string;
  state: string;
  userType: string;
}

@Component({
  selector: 'app-sidebar',
  imports: [RouterLink, RouterLinkActive, TranslatePipe],
  templateUrl: './sidebar.html',
  styleUrl: './sidebar.css',
})
export class Sidebar implements OnInit {
  private readonly auth = inject(AuthService);
  private readonly api = inject(ApiService);
  private readonly destroyRef = inject(DestroyRef);

  protected readonly signedIn = signal(false);
  protected readonly profile = signal<SidebarProfile | null>(null);
  protected readonly profileUnavailable = signal(false);

  protected readonly links = [
    { route: '/app/dashboard', icon: '⌂', label: 'Dashboard' },
    { route: '/app/assistant', icon: '🎙', label: 'AI Assistant' },
    { route: '/app/ledger', icon: '▤', label: 'My Ledger' },
    { route: '/app/transactions', icon: '↔', label: 'Transactions' },
    { route: '/app/loans', icon: '₹', label: 'Loans' },
    { route: '/app/reminders', icon: '◷', label: 'Reminders' },
    { route: '/app/tasks', icon: '✓', label: 'Tasks' },
    { route: '/app/contacts', icon: '♙', label: 'Contacts' },
    { route: '/app/memory', icon: '✦', label: 'Personal Memory' },
    { route: '/app/reports', icon: '▥', label: 'Reports' },
    { route: '/app/farmer', icon: '🌾', label: 'Farmer Support' },
    { route: '/app/jobs', icon: '▣', label: 'Jobs' },
    { route: '/app/schemes', icon: '◇', label: 'Government Schemes' },
    { route: '/app/local-services', icon: '⌖', label: 'Local Help' },
    { route: '/app/family', icon: '♧', label: 'Family Circle' },
    { route: '/app/documents', icon: '▤', label: 'Documents' },
    { route: '/app/settings', icon: '⚙', label: 'Settings' },
  ];

  ngOnInit(): void {
    this.auth.restoreSession().pipe(
      switchMap(signedIn => {
        this.signedIn.set(signedIn);
        if (!signedIn) return of(null);
        return this.api.get<SidebarProfile>('profile/me').pipe(
          map(response => response.data),
          catchError(() => {
            this.profileUnavailable.set(true);
            return of(null);
          })
        );
      }),
      takeUntilDestroyed(this.destroyRef)
    ).subscribe(profile => this.profile.set(profile));
  }

  protected get initials(): string {
    return this.profile()?.fullName.trim().charAt(0).toLocaleUpperCase() || 'S';
  }

  protected get greetingName(): string {
    return this.profile()?.fullName.trim().split(/\s+/)[0] ?? '';
  }

  protected get location(): string {
    const profile = this.profile();
    return profile ? [profile.village, profile.district].filter(Boolean).join(', ') : '';
  }
}
