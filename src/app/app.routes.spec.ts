import { adminGuard } from './core/guards/admin.guard';
import { authGuard } from './core/guards/auth.guard';
import { routes } from './app.routes';

describe('application experience routes', () => {
  it('keeps public pages public and separates the two authenticated layouts', () => {
    const publicRoute = routes.find(route => route.path === '');
    const appRoute = routes.find(route => route.path === 'app');
    const adminRoute = routes.find(route => route.path === 'admin');

    expect(publicRoute?.loadComponent).toBeDefined();
    expect(publicRoute?.canActivate).toBeUndefined();
    expect(publicRoute?.children?.find(route => route.path === '')?.loadComponent).toBeDefined();
    expect(appRoute?.loadComponent).toBeDefined();
    expect(appRoute?.canActivate).toContain(authGuard);
    expect(adminRoute?.loadComponent).toBeDefined();
    expect(adminRoute?.canActivateChild).toContain(adminGuard);
  });

  it('retains the dashboard at its new authenticated URL and redirects the old URL', () => {
    const appRoute = routes.find(route => route.path === 'app');
    expect(appRoute?.children?.some(route => route.path === 'dashboard')).toBeTrue();
    expect(routes.find(route => route.path === 'dashboard')?.redirectTo).toBe('app/dashboard');
  });

  it('declares all requested admin sections under the guarded admin layout', () => {
    const adminRoute = routes.find(route => route.path === 'admin');
    const paths = adminRoute?.children?.map(route => route.path) ?? [];

    expect(paths).toContain('users');
    expect(paths).toContain('roles');
    expect(paths).toContain('ai-monitoring');
    expect(paths).toContain('audit-logs');
  });
});
