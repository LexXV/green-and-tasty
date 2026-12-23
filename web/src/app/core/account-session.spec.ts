import {
  AccountPage, action, actors, destinations, expectContext, expectSignedOut, expectStored, expectTokens,
  nameOf, openAccountApp, profiles, registration, reloadAccountApp, saveContext, tokens, visible,
} from './account-fixture.spec';

const landingIds = { C: 'ACCT-U1-NAV-C', W: 'ACCT-U1-NAV-W', A: 'ACCT-U1-NAV-A' };
type Member = typeof actors[number];

function expectNoAuthenticatedHeader(header: HTMLElement, stale: typeof profiles.A) {
  const controls = header.querySelectorAll<HTMLElement>(
    'a, button, [role], [aria-label], [aria-labelledby], [title], img[alt]',
  );
  const names = Array.from(controls).filter(visible).map(nameOf);
  const presentation = [header.innerText, ...names].join(' ');
  const authenticated = /my profile|sign out|reports|reservations|cart|notifications?|bell|user menu|account menu|my account/i;
  expect(authenticated.test(presentation)).toBeFalse();
  expect(names.some(name => /^(open |view )?(account|profile|user)( menu)?$/i.test(name))).toBeFalse();
  for (const value of [stale.firstName, stale.lastName, stale.email, stale.role]) {
    expect(presentation.toLowerCase().includes(value.toLowerCase())).toBeFalse();
  }
}

async function menu(page: AccountPage, actor: Member) {
  const profile = profiles[actor];
  await page.click(new RegExp(profile.firstName + '|account|profile|user menu', 'i'), page.header);
  const text = document.body.innerText;
  for (const value of [profile.firstName, profile.lastName, profile.email, profile.role]) {
    expect(text.includes(value)).toBeTrue();
  }
  action(document, /^My Profile$/i);
  action(document, /^Sign Out$/i);
}

async function signOut(actor: Member) {
  const page = await openAccountApp(destinations[actor], actor, saveContext);
  await menu(page, actor);
  await page.click(/^Sign Out$/i, document);
  expectSignedOut();
  expectContext();
  expect(page.router.url).toBe('/main');
  page.expectVisitorHeader();
}

describe('Account session', () => {
  for (const actor of actors) {
    it(landingIds[actor] + ' stores a profile before landing', async () => {
      const page = await openAccountApp('/login');
      const profile = profiles[actor];
      const credentials = { email: profile.email, password: registration.password };
      await page.submitLogin(credentials.email, credentials.password);
      const signIn = page.request('POST', '/signin', credentials);
      expectSignedOut();
      page.expectNoRequests();
      signIn.flush({ message: 'Signed in', ...tokens(actor) });
      await page.render();
      expectTokens(actor);
      expect(localStorage.getItem('user') === null).toBeTrue();
      expect(page.router.url).toBe('/login');
      const me = page.request('GET', '/me', null, 'Bearer ' + tokens(actor).idToken);
      page.expectNoRequests();
      me.flush(profile);
      await page.render();
      expectStored(actor);
      expect(page.router.url).toBe(destinations[actor]);
      page.expectRoleHeader(actor);
      await menu(page, actor);
    });

    it('ACCT-U1-NAV-RESTORE restores ' + actor + ' in a fresh injector', async () => {
      await openAccountApp(destinations[actor], actor, saveContext);
      const page = await reloadAccountApp(destinations[actor]);
      expectStored(actor);
      expectContext();
      page.expectRoleHeader(actor);
      await menu(page, actor);
    });

    it('ACCT-U1-NAV-SIGNOUT clears only the account for ' + actor, async () => {
      await signOut(actor);
    });

    it('ACCT-U1-NAV-RELOAD requires sign-in after ' + actor + ' signs out', async () => {
      await signOut(actor);
      const page = await reloadAccountApp(actor === 'C' ? '/reservations' : destinations[actor]);
      expect(page.router.url).toBe('/login');
      action(page.dialog, /^Sign In$/i);
      expectSignedOut();
      expectContext();
      page.expectNoRequests();
    });
  }

  it('ACCT-U1-LOGIN-PROFILE-FAIL retries only the profile read and never presents a stale user', async () => {
    const page = await openAccountApp('/login', undefined, () =>
      localStorage.setItem('user', JSON.stringify(profiles.A)));
    await page.submitLogin();
    page.request('POST', '/signin', { email: profiles.R1A.email, password: registration.password })
      .flush({ message: 'Signed in', ...tokens('R1A') });
    await page.render();
    const id = 'Bearer ' + tokens('R1A').idToken;
    page.request('GET', '/me', null, id).flush({ error: 'Internal server error' },
      { status: 500, statusText: 'Fault' });
    await page.render();
    expect(page.router.url).toBe('/login');
    page.expectVisitorHeader();
    expectNoAuthenticatedHeader(page.header, profiles.A);
    expect(/retry|try again|failed|unable/i.test(document.body.innerText)).toBeTrue();
    page.expectNoRequests();
    await page.click(/retry|try again/i, document);
    const retry = page.request('GET', '/me', null, id);
    page.expectNoRequests();
    retry.flush(profiles.R1A);
    await page.render();
    expectStored('R1A');
    expect(page.router.url).toBe('/main');
    page.expectRoleHeader('C');
  });
});
