import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { API_BASE_URL } from '../config';
import { PortalStatus } from '../models';

/** Public, unauthenticated by design - see PortalController on the API side. */
@Injectable({ providedIn: 'root' })
export class PortalService {
  constructor(private readonly http: HttpClient) {}

  getStatus(customerId: string): Observable<PortalStatus> {
    return this.http.get<PortalStatus>(`${API_BASE_URL}/portal/${customerId}`);
  }
}
