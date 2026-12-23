import { Routes } from '@angular/router';

export const INCOME_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () => import('./pages/incomes.component').then(c => c.IncomesComponent),
  },
  {
    path: 'new',
    loadComponent: () => import('./pages/new-income.component').then(c => c.NewIncomeComponent),
  },
];
