import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { BusinessesService } from '../../../../core/services/businesses.service';
import { BusinessContextService } from '../../services/business-context.service';

const EMPTY_GUID = '00000000-0000-0000-0000-000000000000';

@Component({
  imports: [ReactiveFormsModule],
  selector: 'app-business-onboarding-page',
  styleUrl: './business-onboarding-page.scss',
  templateUrl: './business-onboarding-page.html',
})
export class BusinessOnboardingPageComponent {
  private readonly businessesService = inject(BusinessesService);
  private readonly businessContextService = inject(BusinessContextService);
  private readonly router = inject(Router);

  readonly isSubmitting = signal(false);
  readonly serverError = signal<string | null>(null);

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

  onSubmit(): void {
    if (this.businessForm.invalid) {
      this.businessForm.markAllAsTouched();
      return;
    }

    const raw = this.businessForm.getRawValue();

    this.isSubmitting.set(true);
    this.serverError.set(null);

    this.businessesService
      .createBusiness({
        name: raw.name.trim(),
        // Бекенд берёт OwnerId из JWT и перезаписывает это значение.
        ownerId: EMPTY_GUID,
        description: raw.description.trim(),
        location: {
          city: raw.city.trim(),
          street: raw.street.trim(),
        },
      })
      .subscribe({
        next: () => {
          this.businessContextService.loadMyBusinesses(true).subscribe({
            next: () => this.finishOnboarding(),
            error: () => this.finishOnboarding(),
          });
        },
        error: (error: HttpErrorResponse) => {
          this.isSubmitting.set(false);
          this.serverError.set(this.mapError(error));
        },
      });
  }

  private finishOnboarding(): void {
    this.isSubmitting.set(false);
    void this.router.navigate(['/business/dashboard']);
  }

  private mapError(error: HttpErrorResponse): string {
    if (error.status === 401) {
      return 'Sesja wygasła. Zaloguj się ponownie.';
    }

    if (error.status === 409) {
      return 'Dla tego konta biznes jest już utworzony.';
    }

    return 'Nie udało się utworzyć salonu. Spróbuj ponownie.';
  }
}
