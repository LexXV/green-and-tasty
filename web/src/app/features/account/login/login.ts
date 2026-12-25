import { HttpErrorResponse } from '@angular/common/http';
import { Component, computed, DestroyRef, inject, input, OnDestroy, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import {
  AccountClient,
  AccountSession,
  emailPattern,
  validationText,
} from '../../../core/account-session';
import { Dialog } from '../../../shared/dialog/dialog';

@Component({
  selector: 'app-login',
  imports: [Dialog, ReactiveFormsModule, RouterLink],
  templateUrl: './login.html',
  styleUrl: './login.scss',
})
export class Login implements OnDestroy {
  private readonly client = inject(AccountClient);
  private readonly session = inject(AccountSession);
  private readonly router = inject(Router);
  private readonly destroyRef = inject(DestroyRef);
  readonly retryAt = input<number>();
  protected readonly retryTime = computed(() => {
    const instant = this.retryAt();
    return instant
      ? new Date(instant).toLocaleTimeString([], {
          hour: '2-digit',
          minute: '2-digit',
          hour12: false,
        })
      : '';
  });
  protected readonly visible = signal(false);
  protected readonly pending = signal(false);
  protected readonly retryProfile = signal(false);
  protected readonly error = signal('');
  protected readonly signInNotice = signal(this.session.takeSignInNotice());
  protected readonly form = inject(FormBuilder).nonNullable.group({
    email: ['', [Validators.required, Validators.maxLength(254), Validators.pattern(emailPattern)]],
    password: ['', [Validators.required, Validators.pattern(/\S/)]],
  });

  protected submit() {
    if (this.pending() || this.retryProfile() || this.retryAt()) return;
    this.signInNotice.set('');
    this.error.set('');
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    this.pending.set(true);
    this.client
      .signIn(this.form.getRawValue())
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => this.loadProfile(),
        error: (response: HttpErrorResponse) => {
          this.pending.set(false);
          if (response.status === 400) this.error.set(validationText(response));
          else if (response.status === 401) this.error.set('Incorrect email or password.');
          else this.error.set('Unable to sign in. Please try again.');
        },
      });
  }

  protected loadProfile() {
    this.pending.set(true);
    this.error.set('');
    this.client
      .loadProfile()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        error: (response: HttpErrorResponse) => {
          this.pending.set(false);
          const expired = response.status === 401;
          this.retryProfile.set(!expired);
          this.error.set(
            expired
              ? 'Your session expired. Please sign in again.'
              : 'Unable to load your profile. Please try again.',
          );
        },
      });
  }

  protected close() {
    void this.router.navigateByUrl('/main');
  }

  ngOnDestroy() {
    if (!this.session.user() && this.session.idToken) this.session.clear();
  }
}
