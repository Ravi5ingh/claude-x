import { Injectable, computed, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';
import { API_BASE_URL } from '../config';
import { ChangePasswordRequest, LoginRequest, LoginResponse } from '../models';

const STORAGE_KEY = 'gymscheduler.session';

interface StoredSession {
  token: string;
  expiresAtUtc: string;
  email: string;
}

/**
 * Trainer auth only - customers never log in. Token lives in sessionStorage
 * (cleared when the tab closes), not localStorage, to limit how long an XSS
 * payload could keep using a stolen token.
 */
@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly session = signal<StoredSession | null>(this.readStoredSession());

  readonly isLoggedIn = computed(() => {
    const s = this.session();
    return !!s && new Date(s.expiresAtUtc).getTime() > Date.now();
  });

  readonly trainerEmail = computed(() => this.session()?.email ?? null);

  constructor(private readonly http: HttpClient) {}

  get token(): string | null {
    const s = this.session();
    if (!s) return null;
    if (new Date(s.expiresAtUtc).getTime() <= Date.now()) {
      this.logout();
      return null;
    }
    return s.token;
  }

  login(request: LoginRequest): Observable<LoginResponse> {
    return this.http.post<LoginResponse>(`${API_BASE_URL}/auth/login`, request).pipe(
      tap((res) => {
        const stored: StoredSession = { token: res.token, expiresAtUtc: res.expiresAtUtc, email: res.email };
        this.session.set(stored);
        sessionStorage.setItem(STORAGE_KEY, JSON.stringify(stored));
      })
    );
  }

  changePassword(request: ChangePasswordRequest): Observable<void> {
    return this.http.put<void>(`${API_BASE_URL}/auth/change-password`, request);
  }

  logout(): void {
    this.session.set(null);
    sessionStorage.removeItem(STORAGE_KEY);
  }

  private readStoredSession(): StoredSession | null {
    const raw = sessionStorage.getItem(STORAGE_KEY);
    if (!raw) return null;
    try {
      return JSON.parse(raw) as StoredSession;
    } catch {
      return null;
    }
  }
}
