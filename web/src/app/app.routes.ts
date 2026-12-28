import { Location } from '@angular/common';
import { Component, inject } from '@angular/core';
import { ActivatedRoute, Routes } from '@angular/router';
import { adminOnly, customerReservations, signedIn, visitorOnly } from './core/account-guards';
import { Login } from './features/account/login/login';
import { Profile } from './features/account/profile/profile';
import { Signup } from './features/account/signup/signup';
import { Home } from './features/discovery/home';
import { LocationPage } from './features/discovery/location';
import { Menu } from './features/discovery/menu';

// Keep later feature destinations navigable without fetching their data.
@Component({
  template: `
    <main>
      <h2>{{ route.snapshot.title }}</h2>
      @if (missingReservation) {
        <p>Open a reservation to view its order.</p>
      }
    </main>
  `,
  styles: 'main { padding: clamp(1rem, 5vw, 52px); }',
})
class Destination {
  protected readonly route = inject(ActivatedRoute);
  protected readonly missingReservation =
    this.route.snapshot.routeConfig?.path === 'waiter-pre-order' && !this.reservationId();

  private reservationId(): string | undefined {
    const state = inject(Location).getState() as { reservationId?: string } | null;
    if (state?.reservationId) return state.reservationId;
    try {
      return JSON.parse(sessionStorage.getItem('waiterPreOrderData') ?? 'null')?.reservationId;
    } catch {
      return undefined;
    }
  }
}

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'main' },
  { path: 'main', component: Home },
  {
    path: 'login',
    component: Home,
    canActivate: [visitorOnly],
    children: [{ path: '', component: Login }],
  },
  { path: 'signup', component: Signup, canActivate: [visitorOnly] },
  { path: 'tables', component: Destination, title: 'Book a Table' },
  { path: 'menu', component: Menu, title: 'Menu' },
  { path: 'locations/:id', component: LocationPage, title: 'Location' },
  { path: 'profile', component: Profile, title: 'My Profile', canActivate: [signedIn] },
  {
    path: 'reservations',
    component: Destination,
    title: 'Reservations',
    canActivate: [signedIn, customerReservations],
  },
  {
    path: 'waiter-reservations',
    component: Destination,
    title: 'Reservations',
    canActivate: [signedIn],
  },
  { path: 'reports', component: Destination, title: 'Reports', canActivate: [signedIn, adminOnly] },
  { path: 'join/:token', component: Destination, title: 'Invitation' },
  { path: 'waiter-pre-order', component: Destination, title: 'Pre-order' },
  { path: '**', redirectTo: 'main' },
];
