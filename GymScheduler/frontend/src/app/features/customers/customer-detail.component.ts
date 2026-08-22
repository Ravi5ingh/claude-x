import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import * as QRCode from 'qrcode';
import { CustomersService } from '../../core/services/customers.service';
import { SessionsService } from '../../core/services/sessions.service';
import { PaymentsService } from '../../core/services/payments.service';
import { ProductsService } from '../../core/services/products.service';
import { Customer, GymSession, Payment, Product } from '../../core/models';

@Component({
  selector: 'app-customer-detail',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './customer-detail.component.html',
})
export class CustomerDetailComponent implements OnInit {
  customerId!: string;
  readonly customer = signal<Customer | null>(null);
  readonly sessions = signal<GymSession[]>([]);
  readonly payments = signal<Payment[]>([]);
  readonly products = signal<Product[]>([]);
  readonly error = signal<string | null>(null);

  showQr = false;
  qrDataUrl = signal<string | null>(null);
  portalUrl = '';

  showSessionForm = false;
  sessionDate = new Date().toISOString().slice(0, 10);
  sessionNotes = '';

  showPaymentForm = false;
  paymentAmount = 0;
  paymentDate = new Date().toISOString().slice(0, 10);
  paymentProductId = '';
  paymentNotes = '';

  constructor(
    private readonly route: ActivatedRoute,
    private readonly customersService: CustomersService,
    private readonly sessionsService: SessionsService,
    private readonly paymentsService: PaymentsService,
    private readonly productsService: ProductsService
  ) {}

  ngOnInit(): void {
    this.customerId = this.route.snapshot.paramMap.get('id')!;
    this.load();
    this.productsService.getAll().subscribe({ next: (p) => this.products.set(p.filter((x) => x.isActive)) });
  }

  load(): void {
    this.customersService.getById(this.customerId).subscribe({
      next: (c) => {
        this.customer.set(c);
        this.portalUrl = `${window.location.origin}${c.portalPath}`;
      },
      error: () => this.error.set('Customer not found.'),
    });
    this.sessionsService.getAll(this.customerId).subscribe({ next: (s) => this.sessions.set(s) });
    this.paymentsService.getAll(this.customerId).subscribe({ next: (p) => this.payments.set(p) });
  }

  toggleQr(): void {
    this.showQr = !this.showQr;
    if (this.showQr && !this.qrDataUrl()) {
      QRCode.toDataURL(this.portalUrl, { width: 240 }).then((url) => this.qrDataUrl.set(url));
    }
  }

  addSession(): void {
    this.sessionsService
      .create({ customerId: this.customerId, date: this.sessionDate, notes: this.sessionNotes || null })
      .subscribe({
        next: () => {
          this.showSessionForm = false;
          this.sessionNotes = '';
          this.load();
        },
        error: () => this.error.set('Could not record session.'),
      });
  }

  addPayment(): void {
    this.paymentsService
      .create({
        customerId: this.customerId,
        productId: this.paymentProductId || null,
        amountGbp: this.paymentAmount,
        date: this.paymentDate,
        notes: this.paymentNotes || null,
      })
      .subscribe({
        next: () => {
          this.showPaymentForm = false;
          this.paymentAmount = 0;
          this.paymentNotes = '';
          this.paymentProductId = '';
          this.load();
        },
        error: () => this.error.set('Could not record payment.'),
      });
  }

  onProductChange(): void {
    const product = this.products().find((p) => p.id === this.paymentProductId);
    if (product) this.paymentAmount = product.priceGbp;
  }

  deleteSession(session: GymSession): void {
    if (!confirm(`Delete the session on ${session.date.slice(0, 10)}? This can't be undone.`)) return;
    this.sessionsService.delete(session.id).subscribe({
      next: () => this.load(),
      error: () => this.error.set('Could not delete session.'),
    });
  }

  deletePayment(payment: Payment): void {
    if (!confirm(`Delete the £${payment.amountGbp} payment on ${payment.date.slice(0, 10)}? This can't be undone.`)) return;
    this.paymentsService.delete(payment.id).subscribe({
      next: () => this.load(),
      error: () => this.error.set('Could not delete payment.'),
    });
  }
}
