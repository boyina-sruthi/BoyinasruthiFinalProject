import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, BehaviorSubject, map } from 'rxjs';
import { tap } from 'rxjs/operators';

export interface User {
  id: number;
  name: string;
  email: string;
  role: string;
}

export interface LoginResponse {
  message: string;
  id: number;
  role: string;
  token: string;
  redirectUrl: string;
}

export interface RegisterResponse {
  message: string;
  id: number;
  role: string;
  redirectUrl: string;
}

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private apiUrl = 'https://localhost:54743/api/usersapi';
  private currentUserSubject = new BehaviorSubject<User | null>(null);
  public currentUser$ = this.currentUserSubject.asObservable();
  public isLoggedIn$ = this.currentUser$.pipe(
    map((user: User | null) => !!user)
  );

  constructor(private http: HttpClient) {
    const token = localStorage.getItem('token');
    if (token) {
      try {
        const payload = JSON.parse(atob(token.split('.')[1]));
        this.currentUserSubject.next({
          id: +payload.nameid,
          name: payload.unique_name || '',
          email: payload.email,
          role: payload.role
        });
      } catch {
        localStorage.removeItem('token');
      }
    }
  }

  register(user: { name: string; email: string; password: string; role: string }): Observable<RegisterResponse> {
    return this.http.post<RegisterResponse>(`${this.apiUrl}/register`, user, { withCredentials: true });
  }

  login(credentials: { email: string; password: string }): Observable<LoginResponse> {
    return this.http.post<LoginResponse>(`${this.apiUrl}/login`, credentials, { withCredentials: true }).pipe(
      tap(response => {
        localStorage.setItem('token', response.token);
        this.currentUserSubject.next({
          id: response.id,
          name: '', // Optional: can fetch from backend
          email: credentials.email,
          role: response.role
        });
      })
    );
  }

  logout(): void {
    localStorage.removeItem('token');
    this.currentUserSubject.next(null);
  }

  get currentUser(): User | null {
    return this.currentUserSubject.value;
  }

  isLoggedIn(): boolean {
    return !!localStorage.getItem('token');
  }

  getUserRole(): string {
    return this.currentUser?.role || '';
  }

  getUserId(): number {
    return this.currentUser?.id || 0;
  }
}
