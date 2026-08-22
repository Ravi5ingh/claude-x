import { Routes } from '@angular/router';
import { trainerGuard } from './core/guards/trainer.guard';
import { LoginComponent } from './features/login/login.component';
import { DashboardComponent } from './features/dashboard/dashboard.component';
import { CustomersListComponent } from './features/customers/customers-list.component';
import { CustomerDetailComponent } from './features/customers/customer-detail.component';
import { ProductsComponent } from './features/products/products.component';
import { PortalComponent } from './features/portal/portal.component';

export const routes: Routes = [
  { path: 'login', component: LoginComponent },
  { path: 'portal/:id', component: PortalComponent },
  {
    path: '',
    component: DashboardComponent,
    canActivate: [trainerGuard],
    children: [
      { path: '', redirectTo: 'customers', pathMatch: 'full' },
      { path: 'customers', component: CustomersListComponent },
      { path: 'customers/:id', component: CustomerDetailComponent },
      { path: 'products', component: ProductsComponent },
    ],
  },
  { path: '**', redirectTo: '' },
];
