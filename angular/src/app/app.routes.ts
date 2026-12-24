import { authGuard, permissionGuard } from '@abp/ng.core';
import { Routes } from '@angular/router';
export const APP_ROUTES: Routes = [
  {
    path: '',
    pathMatch: 'full',
    loadComponent: () => import('./home/home.component').then(c => c.HomeComponent),
  },
  {
    path: 'profile',
    canActivate: [authGuard],
    loadComponent: () => import('./profiles/profile.component').then(c => c.ProfileComponent),
  },
  {
    path: 'incomes',
    canActivate: [authGuard],
    loadChildren: () => import('./ledger/ledger.routes').then(c => c.INCOME_ROUTES),
  },
  {
    path: 'expenses',
    canActivate: [authGuard],
    loadChildren: () => import('./ledger/ledger.routes').then(c => c.EXPENSE_ROUTES),
  },
  {
    path: 'estimates/:year/:quarter/:model',
    canActivate: [authGuard],
    loadComponent: () => import('./taxes/pages/estimate.component').then(c => c.EstimateComponent),
  },
  {
    path: 'account',
    loadChildren: () => import('@abp/ng.account').then(c => c.createRoutes()),
  },
  {
    path: 'identity',
    loadChildren: () => import('@abp/ng.identity').then(c => c.createRoutes()),
  },
  {
    path: 'setting-management',
    loadChildren: () => import('@abp/ng.setting-management').then(c => c.createRoutes()),
  },
];