import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { CustomersService } from '../../core/services/customers.service';
import { Customer } from '../../core/models';

@Component({
  selector: 'app-customers-list',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './customers-list.component.html',
})
export class CustomersListComponent implements OnInit {
  readonly customers = signal<Customer[]>([]);
  readonly error = signal<string | null>(null);
  readonly saving = signal(false);

  showForm = false;
  formName = '';
  formContact = '';

  constructor(private readonly customersService: CustomersService) {}

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.customersService.getAll().subscribe({
      next: (customers) => this.customers.set(customers),
      error: () => this.error.set('Could not load customers.'),
    });
  }

  startCreate(): void {
    this.formName = '';
    this.formContact = '';
    this.showForm = true;
  }

  cancel(): void {
    this.showForm = false;
  }

  save(): void {
    this.saving.set(true);
    this.error.set(null);
    this.customersService.create({ name: this.formName, contactInfo: this.formContact || null }).subscribe({
      next: () => {
        this.saving.set(false);
        this.showForm = false;
        this.load();
      },
      error: () => {
        this.saving.set(false);
        this.error.set('Could not create customer.');
      },
    });
  }
}
