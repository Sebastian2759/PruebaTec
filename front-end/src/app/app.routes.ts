import { Routes } from '@angular/router';

export const routes: Routes = [
  {
    path: '',
    pathMatch: 'full',
    redirectTo: 'users'
  },
  {
    path: 'users',
    loadComponent: () =>
      import('./features/users/pages/users-page/users-page.component').then(m => m.UsersPageComponent)
  },
  {
    path: 'activities',
    loadComponent: () =>
      import('./features/activities/pages/activities-page/activities-page.component').then(m => m.ActivitiesPageComponent)
  },
  {
    path: '**',
    redirectTo: 'users'
  }
];
