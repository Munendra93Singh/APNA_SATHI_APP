import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, switchMap, throwError } from 'rxjs';
import { AuthService } from '../services/auth.service';

export const authInterceptor: HttpInterceptorFn = (request, next) => {
  const auth = inject(AuthService);
  const isAuthEndpoint = /\/auth\/(login|register|refresh|logout)$/.test(request.url);
  const token = auth.accessToken();
  const authorizedRequest = token && !isAuthEndpoint
    ? request.clone({ setHeaders: { Authorization: `Bearer ${token}` } })
    : request;

  return next(authorizedRequest).pipe(catchError((error: HttpErrorResponse) => {
    if (error.status !== 401 || !token || isAuthEndpoint) return throwError(() => error);
    return auth.refresh().pipe(
      switchMap(response => next(request.clone({
        setHeaders: { Authorization: `Bearer ${response.data.accessToken}` }
      }))),
      catchError(refreshError => {
        auth.clearSession();
        return throwError(() => refreshError);
      })
    );
  }));
};
