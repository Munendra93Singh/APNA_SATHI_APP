import { HttpErrorResponse } from '@angular/common/http';
import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { catchError, map, of, switchMap } from 'rxjs';
import { ApiService } from '../services/api.service';
import { AuthService } from '../services/auth.service';

export const adminGuard: CanActivateFn = (_route, state) => {
  const auth = inject(AuthService);
  const api = inject(ApiService);
  const router = inject(Router);

  return auth.restoreSession().pipe(
    switchMap(isAuthenticated => {
      if (!isAuthenticated) {
        return of(router.createUrlTree(['/login'], { queryParams: { returnUrl: state.url } }));
      }
      return api.getAdmin<{ isAdmin: boolean }>('session').pipe(
        map(response => response.data.isAdmin),
        catchError((error: HttpErrorResponse) => {
          if (error.status === 401) return of(router.createUrlTree(['/login']));
          if (error.status === 403) return of(router.createUrlTree(['/app/dashboard']));
          return of(false);
        })
      );
    })
  );
};
