import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, input, output, signal } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { ApiErrorResponse, AuthService } from '../../services/auth.service';
import { PasswordInputComponent } from '../../../../shared/components/password-input/password-input';
import { BookingOtpAuthComponent } from '../../components/booking-otp-auth/booking-otp-auth';

@Component({
  imports: [RouterLink, PasswordInputComponent, ReactiveFormsModule, BookingOtpAuthComponent],
  selector: 'app-register-page',
  styleUrl: './register-page.scss',
  templateUrl: './register-page.html',
})
export class RegisterPageComponent {
  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);

  readonly embedded = input<boolean>(false);
  readonly business = input<boolean>(false);
  readonly submitLabel = input<string>('Dalej');
  readonly registered = output<string>();

  readonly isLoading = signal(false);
  readonly serverError = signal<string | null>(null);
  readonly isRegistered = signal(false);
  readonly registeredEmail = signal('');

  readonly registerForm = new FormGroup({
    email: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, Validators.email],
    }),
    firstName: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required],
    }),
    lastName: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required],
    }),
    password: new FormControl('', {
      nonNullable: true,
      validators: [
        Validators.required,
        Validators.minLength(8),
        Validators.pattern(/^(?=.*[A-Za-z])(?=.*\d).+$/),
      ],
    }),
    acceptTerms: new FormControl(false, {
      nonNullable: true,
      validators: [Validators.requiredTrue],
    }),
  });

  onSubmit(): void {
    if (this.registerForm.invalid) {
      this.registerForm.markAllAsTouched();
      return;
    }

    this.isLoading.set(true);
    this.serverError.set(null);

    const raw = this.registerForm.getRawValue();
    const payload = {
      firstName: raw.firstName.trim(),
      lastName: raw.lastName.trim(),
      email: raw.email.trim(),
      password: raw.password,
    };

    const register$ = this.business()
      ? this.authService.registerBusiness(payload)
      : this.authService.register(payload);

    register$.subscribe({
      next: () => {
        this.isLoading.set(false);
        this.registeredEmail.set(payload.email);

        if (this.embedded()) {
          this.registered.emit(payload.email);
          return;
        }

        this.isRegistered.set(true);
      },
      error: (err: HttpErrorResponse) => {
        this.isLoading.set(false);
        this.serverError.set(this.mapError(err));
      },
    });
  }

  onBusinessEmailConfirmed(): void {
    this.router.navigate(['/login'], {
      queryParams: { confirmed: 'true' },
    });
  }

  private mapError(err: HttpErrorResponse): string {
    let apiError: ApiErrorResponse | undefined;
    try {
      apiError = typeof err.error === 'string' ? JSON.parse(err.error) : err.error;
    } catch {
      apiError = undefined;
    }

    switch (apiError?.code) {
      case 'Identity.DuplicateEmail':
      case 'User.EmailAlreadyExists':
        return 'Konto z tym adresem e-mail już istnieje.';
      default:
        return apiError?.detail || 'Wystąpił błąd podczas rejestracji. Spróbuj ponownie.';
    }
  }
}
