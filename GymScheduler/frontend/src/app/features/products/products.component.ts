import { Component, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ProductsService } from '../../core/services/products.service';
import { Product } from '../../core/models';

@Component({
  selector: 'app-products',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './products.component.html',
})
export class ProductsComponent implements OnInit {
  readonly products = signal<Product[]>([]);
  readonly error = signal<string | null>(null);
  readonly saving = signal(false);

  showForm = false;
  editing: Product | null = null;
  formName = '';
  formSessionCount = 1;
  formPrice = 0;

  constructor(private readonly productsService: ProductsService) {}

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.productsService.getAll().subscribe({
      next: (products) => this.products.set(products),
      error: () => this.error.set('Could not load products.'),
    });
  }

  startCreate(): void {
    this.editing = null;
    this.formName = '';
    this.formSessionCount = 1;
    this.formPrice = 0;
    this.showForm = true;
  }

  startEdit(product: Product): void {
    this.editing = product;
    this.formName = product.name;
    this.formSessionCount = product.sessionCount;
    this.formPrice = product.priceGbp;
    this.showForm = true;
  }

  cancel(): void {
    this.showForm = false;
    this.editing = null;
  }

  save(): void {
    this.saving.set(true);
    this.error.set(null);

    const done = () => {
      this.saving.set(false);
      this.showForm = false;
      this.editing = null;
      this.load();
    };
    const fail = () => {
      this.saving.set(false);
      this.error.set('Could not save product.');
    };

    if (this.editing) {
      this.productsService
        .update(this.editing.id, {
          name: this.formName,
          sessionCount: this.formSessionCount,
          priceGbp: this.formPrice,
          isActive: this.editing.isActive,
        })
        .subscribe({ next: done, error: fail });
    } else {
      this.productsService
        .create({ name: this.formName, sessionCount: this.formSessionCount, priceGbp: this.formPrice })
        .subscribe({ next: done, error: fail });
    }
  }

  toggleActive(product: Product): void {
    this.productsService
      .update(product.id, {
        name: product.name,
        sessionCount: product.sessionCount,
        priceGbp: product.priceGbp,
        isActive: !product.isActive,
      })
      .subscribe({ next: () => this.load(), error: () => this.error.set('Could not update product.') });
  }
}
