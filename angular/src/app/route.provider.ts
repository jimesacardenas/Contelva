import { RoutesService, eLayoutType } from '@abp/ng.core';
import { provideAppInitializer, inject } from '@angular/core';
export const APP_ROUTE_PROVIDER = [
  provideAppInitializer(() => {
    configureRoutes();
  }),
];
function configureRoutes() {
  const routes = inject(RoutesService);
  routes.add([
    {
      path: '/',
      name: '::Menu:Home',
      iconClass: 'fas fa-home',
      order: 1,
      layout: eLayoutType.application,
    },
    {
      path: '/incomes',
      name: '::Menu:Incomes',
      iconClass: 'fas fa-file-invoice',
      order: 2,
      layout: eLayoutType.application,
    },
    {
      path: '/expenses',
      name: '::Menu:Expenses',
      iconClass: 'fas fa-receipt',
      order: 3,
      layout: eLayoutType.application,
    },
    {
      path: '/profile',
      name: '::Menu:Profile',
      iconClass: 'fas fa-id-card',
      order: 4,
      layout: eLayoutType.application,
    },
    {
      // Not in the menu: the start screen links to it. Without this entry, ABP shows it without the layout.
      path: '/estimates',
      name: '::Menu:Estimate',
      layout: eLayoutType.application,
      invisible: true,
    },
  ]);
}
