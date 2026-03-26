import { Routes } from '@angular/router';
import { authGuard, loginGuard } from './guards/auth.guard';
import { LayoutComponent } from './components/layout/layout.component';

export const routes: Routes = [
  {
    path: 'login',
    canActivate: [loginGuard],
    loadComponent: () =>
      import('./pages/login/login.component').then((m) => m.LoginComponent),
  },
  {
    path: '',
    component: LayoutComponent,
    canActivate: [authGuard],
    children: [
      {
        path: 'dashboard',
        loadComponent: () =>
          import('./pages/dashboard/dashboard.component').then(
            (m) => m.DashboardComponent
          ),
      },
      {
        path: 'customers',
        loadComponent: () =>
          import(
            './pages/customers/customer-list/customer-list.component'
          ).then((m) => m.CustomerListComponent),
      },
      {
        path: 'customers/new',
        loadComponent: () =>
          import(
            './pages/customers/customer-form/customer-form.component'
          ).then((m) => m.CustomerFormComponent),
      },
      {
        path: 'customers/edit/:id',
        loadComponent: () =>
          import(
            './pages/customers/customer-form/customer-form.component'
          ).then((m) => m.CustomerFormComponent),
      },
      { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
    ],
  },
  { path: '**', redirectTo: 'login' },
];
