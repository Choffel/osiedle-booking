import { Component, inject, signal } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { PasswordInputComponent } from '../../../../shared/components/password-input/password-input';
import { BUSINESS_OWNER_ROLE } from '../../../../core/guards/role.guard';
import { AuthService, ApiErrorResponse } from '../../services/auth.service';
import { TokenService } from '../../services/token.service';

@Component({
  imports: [RouterLink, PasswordInputComponent, ReactiveFormsModule],
  selector: 'app-login-page',
  styleUrl: './login-page.scss',
  templateUrl: './login-page.html',
})
export class LoginPageComponent {
  private readonly authService = inject(AuthService);
  private readonly tokenService = inject(TokenService);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);

  readonly isLoading = signal(false);
  readonly serverError = signal<string | null>(null);

  readonly loginForm = new FormGroup({
    email: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, Validators.email],
    }),
    password: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, Validators.minLength(6)],
    }),
  });

  onSubmit(): void {
    if (this.loginForm.invalid) {
      this.loginForm.markAllAsTouched();
      return;
    }

    this.isLoading.set(true);
    this.serverError.set(null);

    this.authService.login(this.loginForm.getRawValue()).subscribe({
      next: () => {
        this.isLoading.set(false);

        const returnUrl = this.route.snapshot.queryParamMap.get('returnUrl');
        const target = isSafeInternalUrl(returnUrl)
          ? returnUrl
          : this.tokenService.hasRole(BUSINESS_OWNER_ROLE)
            ? '/business/dashboard'
            : '/';

        this.router.navigateByUrl(target);
      },
      error: (err: HttpErrorResponse) => {
        this.isLoading.set(false);

        const apiError = err.error as ApiErrorResponse | undefined;

        if (apiError?.code === 'Identity.InvalidCredentials' || err.status === 401) {
          this.serverError.set('Nieprawidłowy adres e-mail lub hasło.');
          return;
        }

        this.serverError.set('Wystąpił błąd podczas logowania. Spróbuj ponownie.');
      },
    });
  }
}

function isSafeInternalUrl(url: string | null): url is string {
  return !!url && url.startsWith('/') && !url.startsWith('//');
}
