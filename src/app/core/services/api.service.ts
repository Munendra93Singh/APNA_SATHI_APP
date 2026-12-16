import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { environment } from '../../../environments/environment';

export interface ApiResponse<T> {
  success: boolean;
  message: string;
  data: T;
  errors: string[];
}

@Injectable({ providedIn: 'root' })
export class ApiService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = this.resolveBaseUrl();

  private resolveBaseUrl(): string {
    if (typeof window === 'undefined') return environment.apiUrl;

    const apiUrl = new URL(environment.apiUrl);
    const localHosts = new Set(['localhost', '127.0.0.1', '::1']);
    if (localHosts.has(apiUrl.hostname) && localHosts.has(window.location.hostname)) {
      apiUrl.hostname = window.location.hostname;
    }
    return apiUrl.toString().replace(/\/$/, '');
  }

  get<T>(path: string) {
    return this.http.get<ApiResponse<T>>(`${this.baseUrl}/${path}`, { withCredentials: true });
  }
  getAdmin<T>(path: string) {
    return this.http.get<ApiResponse<T>>(`${this.baseUrl.replace(/\/api\/v1\/?$/, '')}/api/admin/${path}`, { withCredentials: true });
  }
  postAdmin<T>(path: string, body: unknown) {
    return this.http.post<ApiResponse<T>>(`${this.baseUrl.replace(/\/api\/v1\/?$/, '')}/api/admin/${path}`, body, { withCredentials: true });
  }
  patchAdmin<T>(path: string, body: unknown) {
    return this.http.patch<ApiResponse<T>>(`${this.baseUrl.replace(/\/api\/v1\/?$/, '')}/api/admin/${path}`, body, { withCredentials: true });
  }
  deleteAdmin<T>(path: string) {
    return this.http.delete<ApiResponse<T>>(`${this.baseUrl.replace(/\/api\/v1\/?$/, '')}/api/admin/${path}`, { withCredentials: true });
  }
  post<T>(path: string, body: unknown) {
    return this.http.post<ApiResponse<T>>(`${this.baseUrl}/${path}`, body, { withCredentials: true });
  }
  put<T>(path: string, body: unknown) {
    return this.http.put<ApiResponse<T>>(`${this.baseUrl}/${path}`, body, { withCredentials: true });
  }
  patch<T>(path: string, body: unknown) {
    return this.http.patch<ApiResponse<T>>(`${this.baseUrl}/${path}`, body, { withCredentials: true });
  }
  delete<T>(path: string) {
    return this.http.delete<ApiResponse<T>>(`${this.baseUrl}/${path}`, { withCredentials: true });
  }
}
