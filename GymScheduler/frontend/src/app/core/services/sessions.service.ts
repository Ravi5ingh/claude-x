import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { API_BASE_URL } from '../config';
import { CreateSessionRequest, GymSession } from '../models';

@Injectable({ providedIn: 'root' })
export class SessionsService {
  constructor(private readonly http: HttpClient) {}

  getAll(customerId?: string): Observable<GymSession[]> {
    let params = new HttpParams();
    if (customerId) params = params.set('customerId', customerId);
    return this.http.get<GymSession[]>(`${API_BASE_URL}/sessions`, { params });
  }

  create(request: CreateSessionRequest): Observable<GymSession> {
    return this.http.post<GymSession>(`${API_BASE_URL}/sessions`, request);
  }

  delete(id: string): Observable<void> {
    return this.http.delete<void>(`${API_BASE_URL}/sessions/${id}`);
  }
}
