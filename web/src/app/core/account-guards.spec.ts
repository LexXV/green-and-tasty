import { Location } from '@angular/common';
import { TestBed } from '@angular/core/testing';
import {
  action, actors, expectContext, expectSignedOut, expectStored, guestBearer, openAccountApp,
  profiles, reloadAccountApp, saveContext, tokens, visibleDialog,
} from './account-fixture.spec';

describe('Direct browser entry', () => {
  for (const [id, url] of [
    ['ACCT-U1-NAV-SIGNED-LOGIN', '/login'],
    ['ACCT-U1-NAV-SIGNED-SIGNUP', '/signup'],
  ] as const) {
    for (const actor of actors) {
      it(id + ' redirects ' + actor + ' without submitting', async () => {
        const page = await openAccountApp(url, actor);
        expect(page.router.url).toBe('/main');
        expect(visibleDialog()).toBeUndefined();
        expectStored(actor);
        page.expectNoRequests();
      });
    }
  }

  for (const [id, url, allowed] of [
    ['ACCT-U1-GUARD-PROFILE', '/profile', actors],
    ['ACCT-U1-GUARD-RESERVATIONS', '/reservations', ['C']],
    ['ACCT-U1-GUARD-WAITER', '/waiter-reservations', ['W']],
    ['ACCT-U1-GUARD-REPORTS', '/reports', ['A']],
  ] as const) {
    it(id + ' prompts a visitor to sign in', async () => {
      const page = await openAccountApp(url);
      expect(page.router.url).toBe('/login');
      action(page.dialog, /^Sign In$/i);
      expectSignedOut();
      page.expectNoRequests();
    });
    for (const actor of allowed) {
      it(id + ' permits ' + actor, async () => {
        const page = await openAccountApp(url, actor);
        expect(page.router.url).toBe(url);
        if (url === '/profile') {
          const user = profiles[actor];
          page.request('GET', '/me', null, 'Bearer ' + tokens(actor).idToken).flush(user);
          await page.render();
          page.request('GET', '/users/' + user.id + '/profile-image')
            .flush('Profile image is not uploaded so far.');
          await page.render();
          expect(page.router.url).toBe(url);
        }
        expectStored(actor);
        page.expectNoRequests();
      });
    }
  }

  for (const actor of ['C', 'W'] as const) {
    it('ACCT-U1-GUARD-NONADMIN denies direct reports entry to ' + actor, async () => {
      const page = await openAccountApp('/reports', actor);
      expect(page.router.url.split('?')[0]).not.toBe('/reports');
      expect(page.root.innerText).not.toMatch(/download report|generate report/i);
      expectStored(actor);
      page.expectNoRequests();
    });
  }

  for (const [id, actor, destination] of [
    ['ACCT-U1-GUARD-WAITER-REDIRECT', 'W', '/waiter-reservations'],
    ['ACCT-U1-GUARD-ADMIN-REDIRECT', 'A', '/main'],
  ] as const) {
    it(id + ' redirects customer reservations', async () => {
      const page = await openAccountApp('/reservations', actor);
      expect(page.router.url).toBe(destination);
      expectStored(actor);
    });
  }

  it('ACCT-U1-GUARD-UNGUARDED leaves waiter orders open without context', async () => {
    const page = await openAccountApp('/waiter-pre-order');
    expect(page.router.url).toBe('/waiter-pre-order');
    let node = page.router.routerState.snapshot.root;
    while (node.firstChild) {
      node = node.firstChild;
      expect(node.routeConfig?.canActivate?.length ?? 0).toBe(0);
      expect(node.routeConfig?.canMatch?.length ?? 0).toBe(0);
      expect(node.routeConfig?.canActivateChild?.length ?? 0).toBe(0);
    }
    expectSignedOut();
    page.expectNoRequests();
  });

  it('ACCT-U1-GUARD-UNGUARDED preserves navigation and tab state across reload', async () => {
    const page = await openAccountApp('/waiter-reservations', 'W', saveContext);
    await page.navigate('/waiter-pre-order', { reservationId: 'R' });
    expect(page.router.url).toBe('/waiter-pre-order');
    expect(TestBed.inject(Location).getState()).toEqual(jasmine.objectContaining({ reservationId: 'R' }));
    expectContext();
    const reloaded = await reloadAccountApp('/waiter-pre-order');
    expect(reloaded.router.url).toBe('/waiter-pre-order');
    expectContext();
    expectStored('W');
  });

  it('ACCT-U1-GUARD-INVITATION retains the anonymous link, token and guest context', async () => {
    const url = '/join/fixture-invite';
    const page = await openAccountApp(url, undefined, () => localStorage.setItem('guest:fixture-invite', guestBearer));
    expect(page.router.url === url).toBeTrue();
    expectSignedOut();
    const reloaded = await reloadAccountApp(url);
    expect(reloaded.router.url === url).toBeTrue();
    let node = reloaded.router.routerState.snapshot.root;
    while (node.firstChild) node = node.firstChild;
    expect(node.paramMap.get('token') === 'fixture-invite').toBeTrue();
    expect(localStorage.getItem('guest:fixture-invite') === guestBearer).toBeTrue();
    expectSignedOut();
    reloaded.expectNoRequests();
  });
});
