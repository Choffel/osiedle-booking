import { Routes } from '@angular/router';
import { HomePageComponent } from './features/home/pages/home-page/home-page';
import { SalonDetailsPageComponent } from './features/salon-details/pages/salon-details-page/salon-details-page';
import { RegisterPage } from './features/auth/pages/register-page/register-page';
import { RegisterBusinessPage } from './features/auth/pages/register-business-page/register-business-page';
import { MainLayoutComponent } from './core/layouts/main-layout/main-layout';
import { AuthLayoutComponent } from './core/layouts/auth-layout/auth-layout';
import { UserFlowPageComponent } from './features/auth/pages/user-flow/user-flow';
import { LoginPageComponent } from './features/auth/pages/login-page/login-page';
import { ProfilePageComponent } from './features/profile/pages/profile-page/profile-page';
import { LegalPageComponent } from './features/legal/pages/legal-page/legal-page';
import { AdminPanelPageComponent } from './features/admin-panel/pages/admin-panel-page/admin-panel-page';
import { ClientsPageComponent } from './features/admin-panel/pages/clients-page/clients-page';

export const routes: Routes = [
  { path: 'admin/calendar', component: AdminPanelPageComponent },
  { path: 'admin/clients', component: ClientsPageComponent },
  {
    path: 'admin/settings',
    loadComponent: () =>
      import('./features/admin-panel/pages/salon-settings-page/salon-settings-page').then(
        (module) => module.SalonSettingsPageComponent,
      ),
  },
  {
    path: 'admin/services',
    loadComponent: () =>
      import('./features/admin-panel/pages/services-page/services-page').then(
        (module) => module.ServicesPageComponent,
      ),
  },
  {
    path: '',
    component: MainLayoutComponent,
    children: [
      { path: '', component: HomePageComponent },
      { path: 'profile', component: ProfilePageComponent },
      { path: 'terms', component: LegalPageComponent, data: { document: 'terms' } },
      { path: 'privacy', component: LegalPageComponent, data: { document: 'privacy' } },
      { path: 'salons/:id', component: SalonDetailsPageComponent },
    ],
  },
  {
    path: '',
    component: AuthLayoutComponent,
    children: [
      { path: 'register', component: RegisterPage },
      {
        path: 'auth/owner-register',
        loadComponent: () =>
          import('./features/auth/pages/owner-registration-page/owner-registration').then(
            (m) => m.OwnerRegistration,
          ),
      },
      { path: 'auth/partner', component: RegisterBusinessPage },
      { path: 'user-flow', component: UserFlowPageComponent },
      { path: 'login', component: LoginPageComponent },
      {
        path: 'confirm-email',
        loadComponent: () =>
          import('./features/auth/pages/confirm-email-page-component/confirm-email-page-component').then(
            (m) => m.ConfirmEmailPageComponent,
          ),
      },
      {
        path: 'Authentication/confirm-email',
        redirectTo: 'confirm-email',
        pathMatch: 'full',
      },
      {
        path: 'Authentication/login',
        redirectTo: 'login',
        pathMatch: 'full',
      },
    ],
  },
];
