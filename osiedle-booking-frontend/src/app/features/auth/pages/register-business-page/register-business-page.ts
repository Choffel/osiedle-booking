import {Component, inject, signal} from '@angular/core';
import {AuthService} from '../../services/auth.service';
import {Router} from '@angular/router';
import {finalize} from 'rxjs';
import {FormControl, FormGroup, ReactiveFormsModule, Validators} from '@angular/forms';

@Component({
  imports: [ReactiveFormsModule],
  selector: 'app-register-business-page',
  styleUrl: './register-business-page.scss',
  templateUrl: './register-business-page.html',
})
export class RegisterBusinessPage {

  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);


  readonly loading = signal(false);
  readonly error = signal<string | null>(null);



  //optional: add  street description f.e near shop
  readonly form = new FormGroup({
    name: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required],
    }),
    description: new FormControl('',{
      nonNullable: false,
      validators: [Validators.required],
    }),
    city: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required],
    }),
    street: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required],
    }),
    houseNumber: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required],
    }),
    postalCode: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required],
    }),
  });

  submit(): void {
    if (this.loading()) return;

    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    //валидация
    const raw = this.form.getRawValue();
    const payload = {
      name: raw.name.trim(),
      description: raw.description?.trim() ?? '',
      city: raw.city.trim(),
      street: raw.street.trim(),
      houseNumber: raw.houseNumber.trim(),
      postalCode: raw.postalCode.trim(),
    };

    this.loading.set(true);
    this.error.set(null);

    this.authService
      .businessRegister(payload)
      .pipe(finalize(() => this.loading.set(false)))
      .subscribe({
        next: () => {
          void this.router.navigate(['/Authentication/confirm-email']);
        },
        error: () => {
          this.error.set('Не удалось отправить код');
        },
      });
  }


}
