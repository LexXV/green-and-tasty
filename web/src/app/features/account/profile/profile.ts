import { HttpErrorResponse } from '@angular/common/http';
import { Component, DestroyRef, ElementRef, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormBuilder, FormControl, ReactiveFormsModule, Validators } from '@angular/forms';
import { tap } from 'rxjs';
import { AccountSession, User, validationText } from '../../../core/account-session';
import { ApiClient } from '../../../core/api-client';

type ReadReason = 'initial' | 'saved' | 'uncertain';
type ImageResponse = string | { presignedUrl: string };
const nameRules = [Validators.required, Validators.pattern(/^[A-Za-z'-]{2,50}$/)];
const uncertain = (error: HttpErrorResponse) => error.status === 0 || error.status >= 500;

// The name and photo writes are independent, including their follow-up reads.
class Feedback {
  readonly pending = signal('');
  readonly error = signal('');
  readonly success = signal('');
  readonly retry = signal<ReadReason | null>(null);

  start(message: string, warning = '') {
    this.pending.set(message);
    this.error.set(warning);
    this.success.set('');
    this.retry.set(null);
  }

  fail(message: string, retry: ReadReason | null = null) {
    this.pending.set('');
    this.error.set(message);
    this.retry.set(retry);
  }

  finish(message = '') {
    this.start('');
    this.success.set(message);
  }
}

@Component({
  selector: 'app-profile',
  imports: [ReactiveFormsModule],
  templateUrl: './profile.html',
  styleUrl: './profile.scss',
})
export class Profile {
  private readonly api = inject(ApiClient);
  private readonly session = inject(AccountSession);
  private readonly destroyRef = inject(DestroyRef);
  private readonly root = inject<ElementRef<HTMLElement>>(ElementRef);
  private readonly forms = inject(FormBuilder).nonNullable;
  protected readonly user = this.session.user;
  protected readonly passwordTab = signal(false);
  protected readonly profile = new Feedback();
  protected readonly photo = new Feedback();
  protected readonly password = new Feedback();
  // Use initials while loading or if the default image fails. An empty URL selects the default.
  protected readonly avatar = signal<string | null>(null);
  protected readonly preview = signal('');
  protected readonly compare = signal(false);
  protected readonly imageLoaded = signal(false);
  protected readonly names = this.forms.group({
    firstName: ['', nameRules],
    lastName: ['', nameRules],
  });
  protected readonly nameFields = [
    { key: 'firstName', label: 'First name', autocomplete: 'given-name' },
    { key: 'lastName', label: 'Last name', autocomplete: 'family-name' },
  ] as const;
  protected readonly passwords = this.forms.group({
    oldPassword: ['', Validators.required],
    newPassword: [
      '',
      [
        Validators.required,
        Validators.pattern(/^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^A-Za-z0-9\s]).{8,16}$/),
      ],
    ],
    confirmation: ['', Validators.required],
  });
  protected readonly passwordFields = [
    { key: 'oldPassword', label: 'Current password' },
    { key: 'newPassword', label: 'New password' },
    { key: 'confirmation', label: 'Confirm new password' },
  ] as const;

  constructor() {
    this.names.patchValue(this.user()!);
    this.readProfile('initial');
  }

  protected switchTab(password: boolean) {
    if (this.password.pending()) return;
    this.passwordTab.set(password);
    if (!password) {
      this.passwords.reset();
      this.password.finish();
    }
  }

  protected tabKey(event: KeyboardEvent) {
    if (!['ArrowRight', 'ArrowLeft', 'Home', 'End'].includes(event.key)) return;
    event.preventDefault();
    this.switchTab(event.key === 'End' || (event.key !== 'Home' && !this.passwordTab()));
    this.root.nativeElement
      .querySelector<HTMLElement>(this.passwordTab() ? '#password-tab' : '#general-tab')
      ?.focus();
  }

  protected readProfile(reason: ReadReason) {
    this.profile.start(
      'Loading your profile…',
      reason === 'uncertain' ? 'We could not confirm the name change. Checking your profile…' : '',
    );
    this.api
      .get<User>('/me')
      .pipe(
        tap((user) => this.session.refresh(user)),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe({
        next: (user) => {
          if (reason === 'uncertain' && this.namesChanged()) {
            // The identity panel shows the server value. Keep the draft for an explicit retry.
            this.profile.fail(
              'Your saved names differ from your edits. Review them before saving again.',
            );
            return;
          }
          this.names.reset({ firstName: user.firstName, lastName: user.lastName });
          this.profile.finish(reason === 'initial' ? '' : 'Your profile has been updated.');
          if (reason === 'initial') this.readImage('initial');
        },
        error: () => this.profile.fail('We could not load your profile. Please retry.', reason),
      });
  }

  protected readImage(reason: ReadReason) {
    this.photo.start(
      'Loading your photo…',
      reason === 'uncertain' ? 'We could not confirm the upload. Checking your photo…' : '',
    );
    this.api
      .get<ImageResponse>('/users/' + encodeURIComponent(this.user()!.id) + '/profile-image')
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (result) => {
          const url = typeof result === 'string' ? '' : result.presignedUrl;
          this.setAvatar(url);
          if (reason === 'uncertain') {
            this.compare.set(!!url);
            if (url) this.photo.finish();
            else this.photo.fail('No photo was found. You can save the selection again.');
          } else {
            this.preview.set('');
            this.photo.finish(reason === 'saved' ? 'Your photo has been updated.' : '');
          }
        },
        error: () => this.photo.fail('We could not load your photo. Please retry.', reason),
      });
  }

  private setAvatar(url: string) {
    if (this.avatar() !== url) this.imageLoaded.set(false);
    this.avatar.set(url);
  }

  protected imageFailed() {
    this.setAvatar('');
    this.photo.fail('We could not display your photo.', this.compare() ? 'uncertain' : 'initial');
    this.compare.set(false);
  }

  protected confirmImage(matches: boolean) {
    this.compare.set(false);
    if (matches) {
      this.preview.set('');
      this.photo.finish('Photo confirmed.');
    } else {
      this.photo.fail('Your selection is still pending. Save again to retry the upload.');
    }
  }

  protected choosePhoto(input: HTMLInputElement) {
    const file = input.files?.[0];
    if (!file || this.photo.pending() || this.compare()) return;
    input.value = '';
    this.preview.set('');
    this.photo.start('Preparing a preview…');
    if (file.type !== 'image/png') {
      this.photo.fail('Choose a PNG image.');
      return;
    }
    const reader = new FileReader();
    reader.onload = () => {
      this.preview.set(String(reader.result));
      this.photo.finish();
    };
    reader.onerror = () => this.photo.fail('We could not read this photo. Choose another PNG.');
    reader.readAsDataURL(file);
  }

  private namesChanged() {
    const names = this.names.getRawValue();
    return names.firstName !== this.user()?.firstName || names.lastName !== this.user()?.lastName;
  }

  protected canSave() {
    return (
      !this.profile.pending() &&
      !this.profile.retry() &&
      !this.photo.pending() &&
      !this.compare() &&
      (!this.preview() || !this.photo.retry()) &&
      (this.namesChanged() || !!this.preview())
    );
  }

  protected nameError(key: 'firstName' | 'lastName'): string {
    const field = this.names.controls[key];
    return (
      field.getError('server') ||
      (field.invalid && field.touched ? 'Enter 2 to 50 letters (A–Z), hyphens or apostrophes.' : '')
    );
  }

  protected save() {
    if (!this.canSave()) return;
    if (this.names.invalid) {
      this.names.markAllAsTouched();
      this.focusInvalid();
      return;
    }
    if (this.namesChanged()) this.saveNames();
    const base64Image = this.preview();
    if (base64Image) this.upload(base64Image);
  }

  private saveNames() {
    this.profile.start('Saving your names…');
    this.api
      .put<{ message: string }>('/me', this.names.getRawValue())
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => this.readProfile('saved'),
        error: (error: HttpErrorResponse) => {
          if (uncertain(error)) this.readProfile('uncertain');
          else this.profile.fail(this.validation(error, this.names.controls));
        },
      });
  }

  private upload(base64Image: string) {
    this.photo.start('Uploading your photo…');
    this.api
      .put<ImageResponse>('/me/profile-image', { base64Image })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (result) => {
          if (typeof result === 'string') this.readImage('saved');
          else {
            this.setAvatar(result.presignedUrl);
            this.preview.set('');
            this.photo.finish('Your photo is up to date.');
          }
        },
        error: (error: HttpErrorResponse) => {
          if (uncertain(error)) this.readImage('uncertain');
          else this.photo.fail(this.validation(error));
        },
      });
  }

  protected passwordError(key: keyof typeof this.passwords.controls): string {
    const field = this.passwords.controls[key];
    if (field.hasError('server')) return field.getError('server');
    if (!field.touched) return '';
    if (!field.value) return 'This field is required.';
    const { oldPassword, newPassword, confirmation } = this.passwords.getRawValue();
    if (key === 'newPassword') {
      if (newPassword === oldPassword) return 'Choose a different password.';
      if (field.invalid) return 'The new password must meet all the requirements.';
    }
    if (key === 'confirmation' && confirmation !== newPassword) return 'Passwords do not match.';
    return '';
  }

  protected changePassword() {
    if (this.password.pending() || this.profile.pending() || this.photo.pending()) return;
    this.passwords.markAllAsTouched();
    if (this.passwordFields.some((field) => this.passwordError(field.key))) {
      this.focusInvalid();
      return;
    }
    const { oldPassword, newPassword } = this.passwords.getRawValue();
    this.password.start('Changing your password…');
    this.api
      .put<{ message: string }>('/me/change-password', {
        oldPassword,
        newPassword,
        accessToken: this.session.accessToken,
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => this.session.expire('Password changed. Sign in with your new password.'),
        error: (error: HttpErrorResponse) => {
          if (uncertain(error)) {
            this.session.expire(
              'We could not confirm the password change. Sign in to verify your password.',
            );
          } else {
            this.password.fail(this.validation(error, this.passwords.controls));
          }
        },
      });
  }

  private validation(error: HttpErrorResponse, fields: Record<string, FormControl<string>> = {}) {
    if (error.status === 403) return 'You do not have permission to make this change.';
    if (error.status !== 400) return 'We could not save your changes.';
    const errors = error.error?.errors;
    if (!errors) return validationText(error);
    let linked = false;
    for (const [key, messages] of Object.entries(errors)) {
      const field = Object.keys(fields).find((name) => name.toLowerCase() === key.toLowerCase());
      if (field) {
        fields[field].setErrors({
          server: Array.isArray(messages) ? messages.join(' ') : messages,
        });
        linked = true;
      }
    }
    if (linked) this.focusInvalid();
    return linked ? error.error.title || 'Check the highlighted fields.' : validationText(error);
  }

  private focusInvalid() {
    requestAnimationFrame(() =>
      this.root.nativeElement
        .querySelector<HTMLInputElement>('input[aria-invalid="true"]')
        ?.focus(),
    );
  }
}
