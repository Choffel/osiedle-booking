import { Component, inject } from '@angular/core';
import { Router } from '@angular/router';

export type AuthRoute =
  | '/auth/partner'
  | '/register'
  | '/login'
  | '/user-flow'
  | '/Authentication/confirm-email';

@Component({
  selector: 'app-home-page',
  standalone: true,
  templateUrl: './home-page.html',
  styleUrl: './home-page.scss',
})
export class HomePageComponent {
  private readonly router = inject(Router);

  goTo(route: AuthRoute): void {
    void this.router.navigate([route]);
  }
}
