import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import type { Observable } from 'rxjs';
import { API_BASE_URL } from './api-base-url';

@Injectable({ providedIn: 'root' })
export class ApiClient {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = inject(API_BASE_URL).replace(/\/+$/, '');

  get<T>(path: string): Observable<T> {
    const resource = path.replace(/^\/+/, '');
    return this.http.get<T>(`${this.baseUrl}/${resource}`);
  }

  post<T>(path: string, body: unknown): Observable<T> {
    const resource = path.replace(/^\/+/, '');
    return this.http.post<T>(`${this.baseUrl}/${resource}`, body);
  }

  put<T>(path: string, body: unknown): Observable<T> {
    const resource = path.replace(/^\/+/, '');
    return this.http.put<T>(`${this.baseUrl}/${resource}`, body);
  }
}
