import { Component, DestroyRef, OnInit, computed, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { finalize } from 'rxjs';
import { AuthService } from '../../services/auth.service';

type ConfirmState = 'idle' | 'submitting' | 'success' | 'error';

const ALLOWED_RETURN_PREFIXES = ['/register-business', '/login', '/Authentication/login'] as const;

function sanitizeReturnUrl(rawUrl: string | null | undefined, fallback = '/login'): string {
  if (!rawUrl) return fallback;

  const trimmed = rawUrl.trim();
  if (!trimmed.startsWith('/') || trimmed.startsWith('//') || trimmed.startsWith('/\\')) {
    return fallback;
  }

  if (/[\u0000-\u001F\u007F\\]/.test(trimmed)) {
    return fallback;
  }

  try {
    const parsed = new URL(trimmed, 'http://localhost');
    if (parsed.origin !== 'http://localhost') return fallback;

    const isAllowed = ALLOWED_RETURN_PREFIXES.some(
      (prefix) => parsed.pathname === prefix || parsed.pathname.startsWith(`${prefix}/`),
    );

    return isAllowed ? `${parsed.pathname}${parsed.search}${parsed.hash}` : fallback;
  } catch {
    return fallback;
  }
}

@Component({
  imports: [ReactiveFormsModule, RouterLink],
  selector: 'app-confirm-email-page-component',
  styleUrl: './confirm-email-page-component.scss',
  templateUrl: './confirm-email-page-component.html',
})
export class ConfirmEmailPageComponent implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly authService = inject(AuthService);
  private readonly destroyRef = inject(DestroyRef);
  private readonly fb = inject(FormBuilder);

  readonly state = signal<ConfirmState>('idle');
  readonly errorMessage = signal<string | null>(null);
  readonly isSubmitting = computed(() => this.state() === 'submitting');

  private returnUrl = '/login';

  readonly form = this.fb.nonNullable.group({
    email: ['', [Validators.required, Validators.email]],
    code: ['', [Validators.required, Validators.minLength(6)]],
  });

  ngOnInit(): void {
    const query = this.route.snapshot.queryParamMap;
    const email = query.get('email')?.trim() ?? '';
    const token = query.get('token')?.trim() ?? '';

    this.returnUrl = sanitizeReturnUrl(query.get('returnUrl'), '/login');
    this.form.patchValue({ email, code: token });

    // Если пришли по ссылке с обоими параметрами — можно сразу подтвердить
    if (email && token) {
      this.submit();
    }
  }

  submit(): void {
    this.errorMessage.set(null);

    if (this.form.invalid) {
      this.form.markAllAsTouched();
      this.errorMessage.set('Wpisz adres e-mail oraz kod potwierdzający.');
      return;
    }

    const email = this.form.controls.email.value.trim();
    const code = this.form.controls.code.value.trim();

    this.state.set('submitting');

    this.authService
      .confirmEmail(email, code)
      .pipe(
        finalize(() => {
          if (this.state() === 'submitting') {
            this.state.set('idle');
          }
        }),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe({
        next: () => {
          this.state.set('success');

          const timerId = setTimeout(() => {
            void this.router.navigateByUrl(this.returnUrl);
          }, 2000);

          this.destroyRef.onDestroy(() => clearTimeout(timerId));
        },
        error: (err) => {
          this.state.set('error');
          this.errorMessage.set(this.mapError(err));
        },
      });
  }

  private mapError(err: unknown): string {
    if (typeof err === 'object' && err !== null && 'status' in err) {
      const status = Number((err as { status?: unknown }).status);
      if (status === 400) return 'Kod lub token jest nieprawidłowy albo wygasł.';
      if (status === 404) return 'Nie znaleziono konta dla tego adresu e-mail.';
      if (status >= 500) return 'Błąd serwera podczas potwierdzania. Spróbuj ponownie.';
    }
    return 'Nie udało się potwierdzić adresu e-mail.';
  }
}
