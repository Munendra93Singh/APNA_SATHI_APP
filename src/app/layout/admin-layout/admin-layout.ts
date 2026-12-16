import { Component, inject, signal } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-admin-layout',
  imports: [RouterLink, RouterLinkActive, RouterOutlet],
  templateUrl: './admin-layout.html',
  styleUrl: './admin-layout.css'
})
export class AdminLayoutComponent {
  private readonly auth = inject(AuthService);
  protected readonly logoutError = signal('');

  protected readonly links = [
    { path: '/admin/dashboard', label: 'Dashboard', icon: '▦' },
    { path: '/admin/users', label: 'Users', icon: '♙' },
    { path: '/admin/roles', label: 'Roles', icon: '♜' },
    { path: '/admin/permissions', label: 'Permissions', icon: '⌑' },
    { path: '/admin/content', label: 'Content', icon: '▤' },
    { path: '/admin/jobs', label: 'Jobs', icon: '▣' },
    { path: '/admin/services', label: 'Local services', icon: '⌖' },
    { path: '/admin/schemes', label: 'Government schemes', icon: '◇' },
    { path: '/admin/farmer', label: 'Farmer data', icon: '🌾' },
    { path: '/admin/ai-monitoring', label: 'AI monitoring', icon: '◉' },
    { path: '/admin/support', label: 'Support', icon: '✉' },
    { path: '/admin/notifications', label: 'Notifications', icon: '♧' },
    { path: '/admin/system', label: 'System', icon: '⚙' },
    { path: '/admin/audit-logs', label: 'Audit logs', icon: '▧' }
  ];

  protected logout(): void {
    this.logoutError.set('');
    this.auth.logout().subscribe({
      error: (error: HttpErrorResponse) => this.logoutError.set(error.error?.message ?? 'Logout failed.')
    });
  }
}
