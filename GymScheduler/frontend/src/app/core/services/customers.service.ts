import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { API_BASE_URL } from '../config';
import { Customer, CreateCustomerRequest } from '../models';

@Injectable({ providedIn: 'root' })
export class CustomersService {
  constructor(private readonly http: HttpClient) {}

  getAll(): Observable<Customer[]> {
    return this.http.get<Customer[]>(`${API_BASE_URL}/customers`);
  }

  getById(id: string): Observable<Customer> {
    return this.http.get<Customer>(`${API_BASE_URL}/customers/${id}`);
  }

  create(request: CreateCustomerRequest): Observable<Customer> {
    return this.http.post<Customer>(`${API_BASE_URL}/customers`, request);
  }

  update(id: string, request: CreateCustomerRequest): Observable<Customer> {
    return this.http.put<Customer>(`${API_BASE_URL}/customers/${id}`, request);
  }

  delete(id: string): Observable<void> {
    return this.http.delete<void>(`${API_BASE_URL}/customers/${id}`);
  }
}
