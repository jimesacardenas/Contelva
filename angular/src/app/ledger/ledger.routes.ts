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

export const EXPENSE_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () => import('./pages/expenses.component').then(c => c.ExpensesComponent),
  },
  {
    path: 'new',
    loadComponent: () => import('./pages/new-expense.component').then(c => c.NewExpenseComponent),
  },
];
