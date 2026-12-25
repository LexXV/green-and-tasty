import { HttpErrorResponse } from '@angular/common/http';
import { inject, Injectable, signal } from '@angular/core';
import { Router } from '@angular/router';
import { tap } from 'rxjs';
import { ApiClient } from './api-client';

export interface Credentials {
  email: string;
  password: string;
}

export interface Registration extends Credentials {
  firstName: string;
  lastName: string;
  confirmPassword: string;
}

interface Tokens {
  idToken: string;
  accessToken: string;
}

export interface User {
  id: string;
  firstName: string;
  lastName: string;
  email: string;
  role: 'Customer' | 'Waiter' | 'Admin';
}

export const emailPattern = /^[\w.-]+@[\w-]+(?:\.\w{2,3})+$/;

export function validationText(response: HttpErrorResponse): string {
  const body = response.error;
  if (typeof body === 'string') return body;
  if (body?.errors) {
    const fields = Object.values(body.errors).flat().join(' ');
    if (fields) return fields;
  }
  return body?.error || body?.message || body?.title || 'Check the supplied details.';
}

function readStorage(key: string): unknown {
  try {
    return JSON.parse(localStorage.getItem(key) ?? 'null');
  } catch {
    return null;
  }
}

function validTokens(value: unknown): value is Tokens {
  const tokens = value as Partial<Tokens> | null;
  return (
    typeof tokens?.idToken === 'string' &&
    tokens.idToken.length > 0 &&
    typeof tokens.accessToken === 'string' &&
    tokens.accessToken.length > 0
  );
}

function validProfile(value: unknown): value is User {
  const profile = value as Partial<User> | null;
  return (
    !!profile &&
    (profile.role === 'Customer' || profile.role === 'Waiter' || profile.role === 'Admin') &&
    [profile.id, profile.firstName, profile.lastName, profile.email].every(
      (field) => typeof field === 'string' && field.length > 0,
    )
  );
}

@Injectable({ providedIn: 'root' })
export class AccountSession {
  private generation = 0;
  get sessionGeneration() {
    return this.generation;
  }

  private readonly router = inject(Router);
  private readonly profile = signal<User | null>(null);
  readonly user = this.profile.asReadonly();
  readonly notice = signal('');
  private tokens: Tokens | null = null;
  private signInNotice = '';

  constructor() {
    const auth = readStorage('auth');
    const user = readStorage('user');
    if (validTokens(auth) && validProfile(user)) {
      this.tokens = auth;
      this.profile.set(user);
    } else {
      this.clear();
    }
  }

  get idToken(): string | undefined {
    return this.tokens?.idToken;
  }

  get accessToken(): string | undefined {
    return this.tokens?.accessToken;
  }

  // The token pair authorizes the profile lookup. Only its response establishes the role.
  begin(auth: Tokens) {
    this.clear();
    if (!validTokens(auth)) throw new Error('Missing account credentials');
    this.tokens = { idToken: auth.idToken, accessToken: auth.accessToken };
    localStorage.setItem('auth', JSON.stringify(this.tokens));
  }

  refresh(user: User) {
    if (!this.tokens || !validProfile(user)) throw new Error('Incomplete account profile');
    localStorage.setItem('user', JSON.stringify(user));
    this.profile.set(user);
  }

  complete(user: User) {
    this.refresh(user);
    const landing = { Customer: '/main', Waiter: '/waiter-reservations', Admin: '/reports' };
    void this.router.navigateByUrl(landing[user.role]);
  }

  clear() {
    this.generation++;
    this.profile.set(null);
    this.tokens = null;
    this.notice.set('');
    this.signInNotice = '';
    localStorage.removeItem('auth');
    localStorage.removeItem('user');
  }

  signOut() {
    this.clear();
    void this.router.navigateByUrl('/main');
  }

  expire(message = '') {
    this.clear();
    this.signInNotice = message;
    void this.router.navigateByUrl('/login');
  }

  takeSignInNotice() {
    const message = this.signInNotice;
    this.signInNotice = '';
    return message;
  }
}

@Injectable({ providedIn: 'root' })
export class AccountClient {
  private readonly unresolved = new Set<string>();

  private registrationKey(email: string) {
    return `green-and-tasty:pending-registration:${email}`;
  }

  registrationUnresolved(email: string) {
    if (this.unresolved.has(email)) return true;
    try {
      return sessionStorage.getItem(this.registrationKey(email)) === '1';
    } catch {
      return null;
    }
  }

  private resolveRegistration(email: string) {
    this.unresolved.delete(email);
    try {
      sessionStorage.removeItem(this.registrationKey(email));
    } catch {
      // The marker may remain until the tab session ends.
    }
  }

  private readonly api = inject(ApiClient);
  private readonly session = inject(AccountSession);

  register(fields: Registration) {
    const key = fields.email;
    if (this.registrationUnresolved(key) !== false) return null;
    try {
      sessionStorage.setItem(this.registrationKey(key), '1');
    } catch {
      return null;
    }
    this.unresolved.add(key);
    return this.api.post<{ message: string }>('/register', fields).pipe(
      tap({
        next: () => this.resolveRegistration(key),
        error: (response: HttpErrorResponse) => {
          if (response.status === 400 || response.status === 422) this.resolveRegistration(key);
        },
      }),
    );
  }

  signIn(credentials: Credentials) {
    return this.api
      .post<Tokens & { message: string }>('/signin', credentials)
      .pipe(tap((auth) => this.session.begin(auth)));
  }

  loadProfile() {
    return this.api.get<User>('/me').pipe(
      tap((user) => {
        this.session.complete(user);
        this.resolveRegistration(user.email);
      }),
    );
  }
}
