import {
  expectTokens, profiles, tokens,
  AccountPage, action, disabled, enter, expectHomeUnderlay, expectInlineError, expectPending, expectSignedOut,
  field, fieldFeedback, homeContent, openAccountApp, pendingSnapshot, registration, reloadAccountApp, stage, visible,
} from '../../../core/account-fixture.spec';

const labels = {
  firstName: /^first name$/i,
  lastName: /^last name$/i,
  email: /^email( address)?$/i,
  password: /^password$/i,
  confirmPassword: /^confirm password$|^password confirmation$|^repeat password$/i,
};
const submitName = /^sign up$|^register$|^create (an )?account$|creating|registering|signing up/i;

async function fill(page: AccountPage, values = registration) {
  for (const key of Object.keys(labels) as (keyof typeof labels)[]) {
    enter(field(page.root, labels[key]), values[key]);
  }
  await page.render();
}

function expectPreservedForm(page: AccountPage, editable = false) {
  for (const key of Object.keys(labels) as (keyof typeof labels)[]) {
    const input = field(page.root, labels[key]);
    expect(input.value === registration[key]).toBeTrue();
    if (editable) expect(input.disabled || input.readOnly).toBeFalse();
  }
}

function expectUncertain(page: AccountPage) {
  expect(page.router.url).toBe('/signup');
  expect(/uncertain|may have|could not confirm|unable to confirm|check (your|whether)|unknown/i
    .test(page.root.innerText)).toBeTrue();
  const success = /^\s*(your )?account (was |has been )?(successfully )?created\b|registration successful/im;
  expect(success.test(page.root.innerText)).toBeFalse();
  expectPreservedForm(page);
  expectSignedOut();
  page.expectNoRequests();
}

function expectReloadState(page: AccountPage, phase: string) {
  const repeats = page.http.match(req => req.method === 'POST' && req.url === stage + '/register');
  expect(repeats.length).withContext(phase + ' — unexpected POST /register').toBe(0);
  page.expectNoRequests();
  expect(page.router.url).toBe('/signup');
  page.expectVisitorHeader();
  const success = /^\s*((your )?account (was |has been )?(successfully )?created|registration successful)\b/im;
  expect(success.test(page.root.innerText)).toBeFalse();
  for (const storage of [localStorage, sessionStorage]) {
    const snapshot = JSON.stringify(storage);
    for (const secret of [registration.password, registration.confirmPassword]) {
      expect(snapshot.includes(secret)).withContext(phase + ' — persisted credential').toBeFalse();
    }
  }
}

function expectUncertaintyMessage(page: AccountPage) {
  expect(field(page.root, labels.email).value === registration.email).toBeTrue();
  expect(/uncertain|may have|could not confirm|unable to confirm|check (your|whether)|unknown/i
    .test(page.root.innerText)).toBeTrue();
}

async function submit() {
  const page = await openAccountApp('/signup');
  await fill(page);
  await page.click(submitName);
  return page;
}

function expectNoStoredPassword() {
  for (const storage of [localStorage, sessionStorage]) {
    const snapshot = JSON.stringify(storage);
    for (const secret of [registration.password, registration.confirmPassword]) {
      expect(snapshot.includes(secret)).withContext('Stored password during reconciliation').toBeFalse();
    }
  }
}

async function failRegistration(page: AccountPage) {
  const request = page.request('POST', '/register', registration);
  page.expectNoRequests();
  request.flush({ error: 'Internal server error' }, { status: 500, statusText: 'Fault' });
  await page.render();
  expectUncertain(page);
  expectReloadState(page, 'after registration failure');
  expect(disabled(action(page.root, submitName))).toBeTrue();
}

async function uncertainSignup() {
  const page = await submit();
  await failRegistration(page);
  return page;
}

async function beginProfileRead(page: AccountPage, actor: 'R1A' | 'C') {
  await page.click(/^Sign In$/i, page.root.querySelector('main')!);
  expect(page.router.url).toBe('/login');
  const credentials = { email: profiles[actor].email, password: registration.password };
  await page.submitLogin(credentials.email, credentials.password);
  const signIn = page.request('POST', '/signin', credentials);
  expectSignedOut();
  page.expectNoRequests();
  signIn.flush({ message: 'Signed in', ...tokens(actor) });
  await page.render();
  expectTokens(actor);
  expect(localStorage.getItem('user') === null).toBeTrue();
  expectNoStoredPassword();
  expect(page.router.url).toBe('/login');
  const me = page.request('GET', '/me', null, 'Bearer ' + tokens(actor).idToken);
  page.expectNoRequests();
  return me;
}

async function completeProfileAndSignOut(page: AccountPage, actor: 'R1A' | 'C', profile: typeof profiles.R1A) {
  const me = await beginProfileRead(page, actor);
  me.flush(profile);
  await page.render();
  expectTokens(actor);
  const stored = JSON.parse(localStorage.getItem('user') ?? 'null');
  expect(Object.entries(profile).every(([key, value]) => stored?.[key] === value)).toBeTrue();
  expectNoStoredPassword();
  expect(page.router.url).toBe('/main');
  page.expectRoleHeader('C');
  await page.click(/^Account menu$/i, page.header);
  expect(page.header.innerText.includes(profile.email)).toBeTrue();
  await page.click(/^Sign Out$/i, page.header);
  expectSignedOut();
  expect(page.router.url).toBe('/main');
  page.expectVisitorHeader();
  page.expectNoRequests();
  await page.navigate('/signup');
}

async function checkOriginalEmail(page: AccountPage, blocked: boolean) {
  expectReloadState(page, 'before original email reentry');
  expectSignedOut();
  for (const label of [labels.password, labels.confirmPassword]) {
    expect(field(page.root, label).value === '').toBeTrue();
  }
  await fill(page);
  expectPreservedForm(page);
  expectReloadState(page, 'after original email reentry');
  expect(disabled(action(page.root, submitName))).toBe(blocked);
  if (blocked) {
    expectUncertaintyMessage(page);
    await page.click(submitName);
    expectReloadState(page, 'blocked original email');
    expectUncertain(page);
  } else {
    expect(/uncertain|may have|could not confirm|unable to confirm|check (your|whether)|unknown/i
      .test(page.root.innerText)).toBeFalse();
  }
}

async function expectOriginalBlocked(page: AccountPage) {
  await checkOriginalEmail(page, true);
  const fresh = await reloadAccountApp('/signup');
  await checkOriginalEmail(fresh, true);
  return fresh;
}

async function expectOriginalReleased(page: AccountPage) {
  await checkOriginalEmail(page, false);
  const fresh = await reloadAccountApp('/signup');
  await checkOriginalEmail(fresh, false);
  await fresh.click(submitName);
  await failRegistration(fresh);
}

describe('Create an Account', () => {
  it('ACCT-U1-SIGNUP-INVALID labels the fields and rejects invalid input locally', async () => {
    const page = await openAccountApp('/login');
    await page.click(/create an account/i, page.dialog);
    expect(page.router.url).toBe('/signup');
    const text = page.root.innerText;
    expect(/green\s*(&|and)\s*tasty/i.test(text) ||
      !!page.root.querySelector('img[alt*="Green" i]')).toBeTrue();
    const panel = page.root.querySelector<HTMLElement>(
      'aside, [aria-label*="food" i], img[src*="vegetarian"], [class*="panel"], [class*="food"]',
    );
    expect(!!panel && visible(panel)).toBeTrue();
    for (const rule of [/8\D+16/, /upper.?case|capital/i, /lower.?case/i, /digit|number/i, /symbol|special/i]) {
      expect(rule.test(text)).toBeTrue();
    }

    for (const [key, value] of [
      ['firstName', 'A'], ['firstName', 'Änne'], ['lastName', 'A B'], ['lastName', 'A'.repeat(51)],
      ['email', 'bad'], ['email', 'a'.repeat(243) + '@example.com'],
      ['password', 'Aa1!bbb'], ['password', 'Aa1!' + 'b'.repeat(13)], ['confirmPassword', 'Fixture2!'],
    ] as const) {
      await fill(page);
      const before = fieldFeedback(field(page.root, labels[key]));
      const values = { ...registration, [key]: value };
      if (key === 'password') values.confirmPassword = value;
      await fill(page, values);
      await page.click(submitName);
      const input = field(page.root, labels[key]);
      const errors = expectInlineError(input, before);
      if (key === 'confirmPassword') expect(errors.some(text => /match|different/i.test(text))).toBeTrue();
      page.expectNoRequests();
      expectSignedOut();
    }
  });

  it('ACCT-U1-SIGNUP-PENDING announces a single anonymous submission', async () => {
    const page = await openAccountApp('/signup');
    await fill(page);
    const beforeSubmit = pendingSnapshot(page.root, action(page.root, submitName));
    await page.click(submitName);
    const button = action(page.root, submitName);
    expectPending(page.root, button, beforeSubmit);
    button.click();
    await page.render();
    const request = page.request('POST', '/register', registration);
    page.expectNoRequests();
    expectSignedOut();
    request.flush({ message: 'Created' });
    await page.render();
  });

  it('ACCT-U1-SIGNUP-OK opens sign-in without starting a session', async () => {
    const home = homeContent(await openAccountApp('/main'));
    const page = await submit();
    page.request('POST', '/register', registration).flush({ message: 'Created' });
    await page.render();
    expect(page.router.url).toBe('/login');
    expectHomeUnderlay(homeContent(page), home);
    field(page.dialog, /^email( address)?$/i);
    field(page.dialog, /^password$/i);
    expectSignedOut();
    page.expectNoRequests();
  });

  it('ACCT-U1-SIGNUP-400 preserves editable fields and shows server feedback', async () => {
    const page = await submit();
    page.request('POST', '/register', registration).flush({ error: 'Check the chosen surname' },
      { status: 400, statusText: 'Bad Request' });
    await page.render();
    expect(page.router.url).toBe('/signup');
    expect(page.root.innerText.includes('Check the chosen surname')).toBeTrue();
    expectPreservedForm(page, true);
    const corrected = { ...registration, lastName: 'Jones' };
    await fill(page, corrected);
    expect(disabled(action(page.root, submitName))).toBeFalse();
    await page.click(submitName);
    page.request('POST', '/register', corrected).flush({ message: 'Created' });
    await page.render();
    expectSignedOut();
  });

  it('ACCT-U1-SIGNUP-UNCERTAIN releases only after an exact matching profile', async () => {
    const page = await uncertainSignup();
    await completeProfileAndSignOut(page, 'R1A', profiles.R1A);
    await expectOriginalReleased(page);
  });

  it('ACCT-U1-SIGNUP-UNCERTAIN keeps the original blocked after a different Customer profile', async () => {
    const page = await uncertainSignup();
    await completeProfileAndSignOut(page, 'C', profiles.C);
    await expectOriginalBlocked(page);
  });

  it('ACCT-U1-SIGNUP-UNCERTAIN keeps the original blocked after a case variant', async () => {
    const page = await uncertainSignup();
    await completeProfileAndSignOut(page, 'R1A', { ...profiles.R1A, email: 'Fresh@example.com' });
    await expectOriginalBlocked(page);
  });

  it('ACCT-U1-SIGNUP-UNCERTAIN stays blocked after profile failure until a matching profile succeeds', async () => {
    const page = await uncertainSignup();
    const me = await beginProfileRead(page, 'R1A');
    me.flush({ error: 'Internal server error' }, { status: 500, statusText: 'Fault' });
    await page.render();
    expect(page.router.url).toBe('/login');
    page.expectVisitorHeader();
    expect(localStorage.getItem('user') === null).toBeTrue();
    expectNoStoredPassword();
    expect(/failed|unable|could not/i.test(page.dialog.innerText)).toBeTrue();
    expect(disabled(action(page.dialog, /retry|try again/i))).toBeFalse();
    page.expectNoRequests();
    await page.click(/^Create an Account$/i, page.dialog);
    const fresh = await expectOriginalBlocked(page);
    await completeProfileAndSignOut(fresh, 'R1A', profiles.R1A);
    await expectOriginalReleased(fresh);
  });

  for (const fault of ['500', 'lost response']) {
    it('ACCT-U1-SIGNUP-UNCERTAIN blocks replay across full-page reload after ' + fault, async () => {
      const original = await submit();
      const request = original.request('POST', '/register', registration);
      if (fault === '500') request.flush({ error: 'Internal server error' }, { status: 500, statusText: 'Fault' });
      else request.error(new ProgressEvent('error'));
      await original.render();
      expectReloadState(original, 'after fault');
      expectPreservedForm(original);
      expectUncertaintyMessage(original);

      const fresh = await reloadAccountApp('/signup');
      expectReloadState(fresh, 'on reload');
      for (const label of [labels.password, labels.confirmPassword]) {
        expect(field(fresh.root, label).value === '').toBeTrue();
      }
      await fill(fresh);
      expectPreservedForm(fresh);
      expectReloadState(fresh, 'after reentry');
      await fresh.click(submitName);
      expectReloadState(fresh, 'after attempted resubmission');
      expectUncertaintyMessage(fresh);
    });

    it('ACCT-U1-SIGNUP-UNCERTAIN blocks replay across navigation after ' + fault, async () => {
      const page = await submit();
      const request = page.request('POST', '/register', registration);
      if (fault === '500') request.flush({ error: 'Internal server error' }, { status: 500, statusText: 'Fault' });
      else request.error(new ProgressEvent('error'));
      await page.render();
      expectUncertain(page);
      await page.click(/^Sign In$/i, page.root.querySelector('main')!);
      expect(page.router.url).toBe('/login');
      await page.click(/^Create an Account$/i, page.dialog);
      expect(page.router.url).toBe('/signup');
      for (const label of [labels.password, labels.confirmPassword]) {
        expect(field(page.root, label).value === '').toBeTrue();
      }
      page.expectNoRequests();
      await fill(page);
      await page.click(submitName);
      page.expectNoRequests();
      expectSignedOut();
      expect(page.router.url).toBe('/signup');
      const success = /^\s*((your )?account (was |has been )?(successfully )?created|registration successful)\b/im;
      expect(success.test(page.root.innerText)).toBeFalse();
    });

    it('ACCT-U1-SIGNUP-UNCERTAIN preserves the form without replay after ' + fault, async () => {
      const page = await submit();
      const request = page.request('POST', '/register', registration);
      if (fault === '500') request.flush({ error: 'Internal server error' }, { status: 500, statusText: 'Fault' });
      else request.error(new ProgressEvent('error'));
      await page.render();
      expectUncertain(page);
      await page.click(submitName);
      expectUncertain(page);
    });
  }
});
