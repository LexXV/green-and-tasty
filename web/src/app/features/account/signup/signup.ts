import { HttpErrorResponse } from '@angular/common/http';
import { Component, DestroyRef, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AccountClient, emailPattern, validationText } from '../../../core/account-session';

const nameRules = [Validators.required, Validators.pattern(/^[A-Za-z'-]{2,50}$/)];

@Component({
  selector: 'app-signup',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './signup.html',
  styleUrl: './signup.scss',
})
export class Signup {
  private readonly client = inject(AccountClient);
  private readonly router = inject(Router);
  private readonly destroyRef = inject(DestroyRef);
  protected readonly pending = signal(false);
  protected uncertain() {
    return (
      !this.pending() && this.client.registrationUnresolved(this.form.controls.email.value) === true
    );
  }
  protected readonly error = signal('');
  protected readonly form = inject(FormBuilder).nonNullable.group(
    {
      firstName: ['', nameRules],
      lastName: ['', nameRules],
      email: [
        '',
        [Validators.required, Validators.maxLength(254), Validators.pattern(emailPattern)],
      ],
      password: [
        '',
        [
          Validators.required,
          Validators.minLength(8),
          Validators.maxLength(16),
          Validators.pattern(/[A-Z]/),
          Validators.pattern(/[a-z]/),
          Validators.pattern(/[0-9]/),
          Validators.pattern(/[^A-Za-z0-9\s]/),
        ],
      ],
      confirmPassword: ['', Validators.required],
    },
    {
      validators: (group) =>
        group.get('password')?.value === group.get('confirmPassword')?.value
          ? null
          : { mismatch: true },
    },
  );

  protected readonly fields = [
    { key: 'firstName', label: 'First name', type: 'text', autocomplete: 'given-name' },
    { key: 'lastName', label: 'Last name', type: 'text', autocomplete: 'family-name' },
    { key: 'email', label: 'Email', type: 'email', autocomplete: 'email' },
    { key: 'password', label: 'Password', type: 'password', autocomplete: 'new-password' },
    {
      key: 'confirmPassword',
      label: 'Confirm password',
      type: 'password',
      autocomplete: 'new-password',
    },
  ] as const;

  protected fieldError(key: keyof typeof this.form.controls): string {
    const control = this.form.controls[key];
    if (!control.touched) return '';
    if (key === 'confirmPassword' && this.form.hasError('mismatch')) return 'Passwords must match.';
    if (control.valid) return '';
    if (control.hasError('required')) return 'This field is required.';
    if (key === 'email') return 'Enter a valid email address up to 254 characters.';
    if (key === 'password') return 'Your password must meet all the requirements above.';
    return 'Use 2–50 letters (A–Z or a–z), hyphens or apostrophes.';
  }

  protected submit() {
    if (this.pending() || this.uncertain()) return;
    this.error.set('');
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const request = this.client.register(this.form.getRawValue());
    if (!request) {
      this.error.set(
        'Registration was not sent. Check that browser storage is available and try again.',
      );
      return;
    }
    this.pending.set(true);
    request.pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: () => void this.router.navigateByUrl('/login'),
      error: (response: HttpErrorResponse) => {
        this.pending.set(false);
        if (response.status === 400 || response.status === 422) {
          this.error.set(validationText(response));
        }
      },
    });
  }
}
