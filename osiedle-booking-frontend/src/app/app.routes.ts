import { Routes } from '@angular/router';
import { HomePageComponent } from './features/home/pages/home-page/home-page';
import { SalonDetailsPageComponent } from './features/salon-details/pages/salon-details-page/salon-details-page';
import { RegisterPageComponent } from './features/auth/pages/register-page/register-page';
import { RegisterBusinessPageComponent } from './features/auth/pages/register-business-page/register-business-page';
import { MainLayoutComponent } from './core/layouts/main-layout/main-layout';
import { AuthLayoutComponent } from './core/layouts/auth-layout/auth-layout';
import { UserFlowPageComponent } from './features/auth/pages/user-flow/user-flow';
import { LoginPageComponent } from './features/auth/pages/login-page/login-page';
import { ProfilePageComponent } from './features/profile/pages/profile-page/profile-page';
import { LegalPageComponent } from './features/legal/pages/legal-page/legal-page';
import { AdminPanelPageComponent } from './features/admin-panel/pages/admin-panel-page/admin-panel-page';
import { ClientsPageComponent } from './features/admin-panel/pages/clients-page/clients-page';
import { authGuard } from './core/guards/auth.guard';
import { businessRequiredGuard } from './core/guards/business-required.guard';
import { guestGuard } from './core/guards/guest.guard';
import { BUSINESS_OWNER_ROLE, roleGuard } from './core/guards/role.guard';

export const routes: Routes = [
  {
    path: 'business',
    canActivate: [authGuard, roleGuard(BUSINESS_OWNER_ROLE)],
    children: [
      {
        path: 'onboarding',
        loadComponent: () =>
          import(
            './features/business/pages/business-onboarding-page/business-onboarding-page'
          ).then((module) => module.BusinessOnboardingPageComponent),
      },
      {
        path: '',
        canActivate: [businessRequiredGuard],
        children: [
          { path: '', pathMatch: 'full', redirectTo: 'dashboard' },
          { path: 'dashboard', component: AdminPanelPageComponent },
          { path: 'calendar', pathMatch: 'full', redirectTo: 'dashboard' },
          { path: 'clients', component: ClientsPageComponent },
          {
            path: 'settings',
            loadComponent: () =>
              import('./features/admin-panel/pages/salon-settings-page/salon-settings-page').then(
                (module) => module.SalonSettingsPageComponent,
              ),
          },
          {
            path: 'services',
            loadComponent: () =>
              import('./features/admin-panel/pages/services-page/services-page').then(
                (module) => module.ServicesPageComponent,
              ),
          },
        ],
      },
    ],
  },
  {
    // Старые ссылки /admin/* продолжают работать и ведут в новый кабинет /business/*.
    path: 'admin',
    canActivate: [roleGuard(BUSINESS_OWNER_ROLE)],
    children: [
      { path: '', pathMatch: 'full', redirectTo: '/business/dashboard' },
      { path: 'calendar', pathMatch: 'full', redirectTo: '/business/dashboard' },
      { path: 'clients', pathMatch: 'full', redirectTo: '/business/clients' },
      { path: 'settings', pathMatch: 'full', redirectTo: '/business/settings' },
      { path: 'services', pathMatch: 'full', redirectTo: '/business/services' },
    ],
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
      { path: 'register', component: RegisterPageComponent, canActivate: [guestGuard] },
      {
        path: 'auth/partner',
        component: RegisterBusinessPageComponent,
        canActivate: [guestGuard],
      },
      { path: 'user-flow', component: UserFlowPageComponent },
      { path: 'login', component: LoginPageComponent, canActivate: [guestGuard] },
      {
        path: 'Authentication/confirm-email',
        loadComponent: () =>
          import(
            './features/auth/pages/confirm-email-page-component/confirm-email-page-component'
          ).then((m) => m.ConfirmEmailPageComponent),
      },
    ],
  },
];
