import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AccountSession } from './account-session';

export const visitorOnly: CanActivateFn = () =>
  !inject(AccountSession).user() || inject(Router).parseUrl('/main');

export const signedIn: CanActivateFn = () =>
  !!inject(AccountSession).user() || inject(Router).parseUrl('/login');

export const customerReservations: CanActivateFn = () => {
  const role = inject(AccountSession).user()?.role;
  if (role === 'Customer') return true;
  return inject(Router).parseUrl(role === 'Waiter' ? '/waiter-reservations' : '/main');
};

export const adminOnly: CanActivateFn = () =>
  inject(AccountSession).user()?.role === 'Admin' || inject(Router).parseUrl('/main');
