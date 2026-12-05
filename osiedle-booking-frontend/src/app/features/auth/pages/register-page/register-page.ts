import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, input, output, signal } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { ApiErrorResponse, AuthService } from '../../services/auth.service';
import { PasswordInputComponent } from '../../../../shared/components/password-input/password-input';
import { BookingOtpAuthComponent } from '../../components/booking-otp-auth/booking-otp-auth';
import { BusinessesService } from '../../../../core/services/businesses.service';
import { CreatedBusinessDto } from '../../../../core/models/business.dto';

@Component({
  imports: [RouterLink, PasswordInputComponent, ReactiveFormsModule, BookingOtpAuthComponent],
  selector: 'app-register-page',
  styleUrl: './register-page.scss',
  templateUrl: './register-page.html',
})
export class RegisterPageComponent {
  private readonly authService = inject(AuthService);
  private readonly businessesService = inject(BusinessesService);

  readonly embedded = input<boolean>(false);
  readonly business = input<boolean>(false);
  readonly submitLabel = input<string>('Dalej');
  readonly registered = output<string>();

  readonly isLoading = signal(false);
  readonly serverError = signal<string | null>(null);
  readonly isRegistered = signal(false);
  readonly isEmailConfirmed = signal(false);
  readonly isAuthenticating = signal(false);
  readonly registeredEmail = signal('');
  readonly registeredOwnerId = signal('');

  readonly isCreatingBusiness = signal(false);
  readonly businessError = signal<string | null>(null);
  readonly createdBusiness = signal<CreatedBusinessDto | null>(null);

  /** Пароль нужен после подтверждения почты, чтобы получить JWT для POST /api/Businesses. */
  private pendingPassword = '';

  readonly businessForm = new FormGroup({
    name: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, Validators.minLength(2)],
    }),
    description: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, Validators.minLength(10)],
    }),
    city: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required],
    }),
    street: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required],
    }),
  });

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
      next: (response) => {
        this.isLoading.set(false);
        this.registeredEmail.set(payload.email);
        this.pendingPassword = payload.password;
        this.registeredOwnerId.set(this.normalizeId(response));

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
    if (!this.pendingPassword) {
      this.serverError.set('Sesja wygasła. Zaloguj się ponownie, aby dokończyć konfigurację biznesu.');
      return;
    }

    this.serverError.set(null);
    this.isAuthenticating.set(true);

    this.authService
      .login({ email: this.registeredEmail(), password: this.pendingPassword })
      .subscribe({
        next: () => {
          this.isAuthenticating.set(false);
          this.isEmailConfirmed.set(true);
        },
        error: (err: HttpErrorResponse) => {
          this.isAuthenticating.set(false);
          this.serverError.set(
            this.mapError(err) || 'Nie udało się zalogować. Zaloguj się ręcznie i utwórz biznes.',
          );
        },
      });
  }

  onBusinessFormSubmit(): void {
    if (this.businessForm.invalid) {
      this.businessForm.markAllAsTouched();
      return;
    }

    if (!this.authService.isAuthenticated()) {
      this.businessError.set('Sesja wygasła. Zaloguj się ponownie, aby utworzyć biznes.');
      return;
    }

    const raw = this.businessForm.getRawValue();

    this.isCreatingBusiness.set(true);
    this.businessError.set(null);

    this.businessesService
      .createBusiness({
        name: raw.name.trim(),
        ownerId: this.registeredOwnerId() || '00000000-0000-0000-0000-000000000000',
        description: raw.description.trim(),
        location: {
          city: raw.city.trim(),
          street: raw.street.trim(),
        },
      })
      .subscribe({
        next: (business) => {
          this.isCreatingBusiness.set(false);
          this.createdBusiness.set(business);
        },
        error: (err: HttpErrorResponse) => {
          this.isCreatingBusiness.set(false);
          this.businessError.set(this.mapBusinessError(err));
        },
      });
  }

  private normalizeId(response: unknown): string {
    if (typeof response !== 'string') return '';
    return response.replace(/"/g, '').trim();
  }

  private mapBusinessError(err: HttpErrorResponse): string {
    let apiError: ApiErrorResponse | undefined;
    try {
      apiError = typeof err.error === 'string' ? JSON.parse(err.error) : err.error;
    } catch {
      apiError = undefined;
    }

    switch (apiError?.code) {
      case 'Business.AlreadyExists':
        return 'Dla tego konta biznes jest już utworzony.';
      case 'Business.Forbidden':
        return 'Nie masz uprawnień do utworzenia tego biznesu.';
      default:
        return apiError?.detail || 'Nie udało się utworzyć biznesu. Spróbuj ponownie.';
    }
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
