import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { API_BASE_URL } from '../config';
import { CreatePaymentRequest, Payment } from '../models';

@Injectable({ providedIn: 'root' })
export class PaymentsService {
  constructor(private readonly http: HttpClient) {}

  getAll(customerId?: string): Observable<Payment[]> {
    let params = new HttpParams();
    if (customerId) params = params.set('customerId', customerId);
    return this.http.get<Payment[]>(`${API_BASE_URL}/payments`, { params });
  }

  create(request: CreatePaymentRequest): Observable<Payment> {
    return this.http.post<Payment>(`${API_BASE_URL}/payments`, request);
  }

  delete(id: string): Observable<void> {
    return this.http.delete<void>(`${API_BASE_URL}/payments/${id}`);
  }
}
