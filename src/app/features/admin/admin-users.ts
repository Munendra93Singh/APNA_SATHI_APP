import { Component, OnInit, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { ApiService } from '../../core/services/api.service';

interface AdminUser {
  id: string;
  fullName: string;
  mobileNumber: string;
  email: string | null;
  isActive: boolean;
  createdAt: string;
  roles: string[];
}

interface AdminUserList {
  items: AdminUser[];
  totalCount: number;
  page: number;
  pageSize: number;
}

@Component({
  selector: 'app-admin-users',
  imports: [DatePipe],
  templateUrl: './admin-users.html',
  styleUrl: './admin-users.css'
})
export class AdminUsers implements OnInit {
  private readonly api = inject(ApiService);
  protected readonly result = signal<AdminUserList | null>(null);
  protected readonly roles = signal<string[]>([]);
  protected readonly search = signal('');
  protected readonly status = signal('all');
  protected readonly error = signal('');
  protected readonly loading = signal(false);

  ngOnInit(): void {
    this.loadUsers();
    this.api.getAdmin<string[]>('roles').subscribe({
      next: response => this.roles.set(response.data),
      error: error => this.error.set(error.error?.message ?? 'Could not load roles.')
    });
  }

  protected loadUsers(search = this.search(), status = this.status()): void {
    this.search.set(search.trim());
    this.status.set(status);
    this.loading.set(true);
    this.error.set('');
    const query = `users?search=${encodeURIComponent(this.search())}&status=${encodeURIComponent(this.status())}`;
    this.api.getAdmin<AdminUserList>(query).subscribe({
      next: response => {
        this.result.set(response.data);
        this.loading.set(false);
      },
      error: error => {
        this.error.set(error.error?.message ?? 'Could not load users.');
        this.loading.set(false);
      }
    });
  }

  protected setStatus(status: string): void {
    this.loadUsers(this.search(), status);
  }

  protected toggleStatus(user: AdminUser): void {
    const action = user.isActive ? 'suspend' : 'activate';
    if (!window.confirm(`Are you sure you want to ${action} ${user.fullName}?`)) return;
    this.api.patchAdmin(`users/${user.id}/status`, { isActive: !user.isActive }).subscribe({
      next: () => this.loadUsers(),
      error: error => this.error.set(error.error?.message ?? `Could not ${action} this account.`)
    });
  }

  protected assignRole(user: AdminUser, roleName: string): void {
    if (!roleName) return;
    this.api.postAdmin(`users/${user.id}/roles`, { roleName }).subscribe({
      next: () => this.loadUsers(),
      error: error => this.error.set(error.error?.message ?? 'Could not assign this role.')
    });
  }

  protected revokeRole(user: AdminUser, roleName: string): void {
    if (!window.confirm(`Revoke ${roleName} from ${user.fullName}?`)) return;
    this.api.deleteAdmin(`users/${user.id}/roles/${encodeURIComponent(roleName)}`).subscribe({
      next: () => this.loadUsers(),
      error: error => this.error.set(error.error?.message ?? 'Could not revoke this role.')
    });
  }
}
