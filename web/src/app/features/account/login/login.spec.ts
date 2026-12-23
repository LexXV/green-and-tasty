import { reflectComponentType, Type } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import {
  action, credentials, enter, expectEditableLogin, expectHomeUnderlay, expectPending, expectSignedOut,
  field, homeContent, now, openAccountApp, pendingSnapshot, visibleDialog,
} from '../../../core/account-fixture.spec';

describe('Sign In', () => {
  it('ACCT-U1-LOGIN-OPEN opens over home directly and from the header', async () => {
    const page = await openAccountApp('');
    try {
      await page.router.navigateByUrl('/login');
    } catch (error) {
      // Only a missing route may proceed to the initial overlay assertion.
      if (!(error instanceof Error) || !/\bNG04002\b/.test(error.message)) throw error;
    }
    await page.render();
    const shown = !!visibleDialog();
    expect(shown).withContext('Expected the Sign In overlay on direct /login').toBeTrue();
    if (!shown) return;

    expect(page.router.url).toBe('/login');
    action(page.header, /^Main page$/i);
    action(page.header, /^Book a Table$/i);
    field(page.dialog, /^email( address)?$/i);
    expect(field(page.dialog, /^password$/i).type).toBe('password');
    action(page.dialog, /Create an Account/i);
    page.expectNoRequests();
    const directUnderlay = homeContent(page);

    const home = await openAccountApp('/main');
    const content = homeContent(home);
    expectHomeUnderlay(directUnderlay, content);
    await home.click(/^Sign In$/i, home.header);
    expect(home.router.url).toBe('/login');
    expectHomeUnderlay(homeContent(home), content);
    field(home.dialog, /^email( address)?$/i);
    field(home.dialog, /^password$/i);
    action(home.dialog, /Create an Account/i);
    home.expectNoRequests();
  });

  it('ACCT-U1-LOGIN-CLOSE returns to the home trigger without creating a session', async () => {
    const page = await openAccountApp('/main');
    const trigger = action(page.header, /^Sign In$/i);
    trigger.focus();
    await page.click(/^Sign In$/i, page.header);
    const dialog = page.dialog;
    await page.click(/close|dismiss/i, dialog);
    expect(visibleDialog()).toBeUndefined();
    expect(page.router.url).toBe('/main');
    expect(document.activeElement === action(page.header, /^Sign In$/i)).toBeTrue();
    expectSignedOut();
  });

  it('ACCT-U1-LOGIN-VISIBILITY reveals and masks the same password', async () => {
    const page = await openAccountApp('/login');
    const password = () => field(page.dialog, /^password$/i);
    enter(password(), credentials.password);
    await page.render();
    for (const type of ['text', 'password']) {
      await page.click(/show password|hide password|toggle password|password visibility/i, page.dialog);
      expect(password().type).toBe(type);
      expect(password().value === credentials.password).toBeTrue();
    }
    page.expectNoRequests();
  });

  it('ACCT-U1-LOGIN-PENDING announces work and sends one anonymous request', async () => {
    const page = await openAccountApp('/login');
    enter(field(page.dialog, /^email( address)?$/i), credentials.email);
    enter(field(page.dialog, /^password$/i), credentials.password);
    await page.render();
    const beforeSubmit = pendingSnapshot(page.dialog, action(page.dialog, /^Sign In$/i));
    await page.click(/^Sign In$/i, page.dialog);
    const submit = action(page.dialog, /^Sign In$|signing in/i);
    expectPending(page.dialog, submit, beforeSubmit);
    submit.click();
    await page.render();
    const request = page.request('POST', '/signin', credentials);
    page.expectNoRequests();
    expectSignedOut();
    request.flush({ error: 'Check the fields' }, { status: 400, statusText: 'Bad Request' });
    await page.render();
  });

  for (const [id, status, message] of [
    ['ACCT-U1-LOGIN-400', 400, 'Check the supplied email'],
    ['ACCT-U1-LOGIN-INVALID', 401, 'Invalid credentials'],
  ] as const) {
    it(id + ' keeps the dialog editable', async () => {
      const page = await openAccountApp('/login');
      await page.submitLogin();
      page.request('POST', '/signin', credentials).flush({ error: message }, { status, statusText: 'Rejected' });
      await page.render();
      expect(page.router.url).toBe('/login');
      if (status === 400) expect(page.dialog.innerText.includes(message)).toBeTrue();
      else expect(/incorrect|invalid|wrong|credentials/i.test(page.dialog.innerText)).toBeTrue();
      const email = field(page.dialog, /^email( address)?$/i);
      expect(email.value === credentials.email).toBeTrue();
      expectEditableLogin(page.dialog);
      expectSignedOut();
      page.expectNoRequests();
      const corrected = status === 400 ? { ...credentials, email: 'corrected@example.com' } :
        { ...credentials, password: 'Correct2!' };
      await page.submitLogin(corrected.email, corrected.password);
      page.request('POST', '/signin', corrected).flush({ error: message }, { status, statusText: 'Rejected' });
      await page.render();
      expectSignedOut();
    });
  }

  it('ACCT-U1-LOGIN-LOCKOUT displays the five-minute retry time from a component input', async () => {
    const page = await openAccountApp('/login');
    // No HTTP response identifies a live lockout yet. Use a public presentation input only.
    const host = page.fixture.debugElement.query(node => {
      const type = node.componentInstance?.constructor as Type<unknown> | undefined;
      return !!type && !!reflectComponentType(type)?.inputs.some(input => input.templateName === 'retryAt');
    });
    if (!host) throw new Error('The login retryAt input is required for the lockout fixture');
    const fixture = TestBed.createComponent(host.componentInstance.constructor as Type<unknown>);
    fixture.componentRef.setInput('retryAt', now + 5 * 60_000);
    fixture.detectChanges();
    await fixture.whenStable();
    const text = (fixture.nativeElement as HTMLElement).innerText;
    const time = new Date(now + 5 * 60_000).toLocaleTimeString([], {
      hour: '2-digit', minute: '2-digit', hour12: false,
    });
    expect(/(?:\b5\s*min(?:utes?)?\b|\b0?5:00\b)/i.test(text) || text.includes(time)).toBeTrue();
    page.expectNoRequests();
    expectSignedOut();
  });

  for (const fault of ['500', 'transport']) {
    it('ACCT-U1-LOGIN-RETRY waits for a deliberate retry after ' + fault, async () => {
      const page = await openAccountApp('/login');
      await page.submitLogin();
      const request = page.request('POST', '/signin', credentials);
      if (fault === '500') request.flush({ error: 'Internal server error' }, { status: 500, statusText: 'Fault' });
      else request.error(new ProgressEvent('error'));
      await page.render();
      expect(/try again|retry|server|network/i.test(page.dialog.innerText)).toBeTrue();
      expectEditableLogin(page.dialog);
      expectSignedOut();
      page.expectNoRequests();
      await page.click(/^Retry$|^Try again$|^Sign In$/i, page.dialog);
      page.request('POST', '/signin', credentials).flush({ error: 'Invalid credentials' },
        { status: 401, statusText: 'Unauthorized' });
      await page.render();
      expectSignedOut();
    });
  }
});
