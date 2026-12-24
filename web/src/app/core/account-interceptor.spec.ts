import { HttpErrorResponse } from '@angular/common/http';
import {
  AccountPage, action, credentials, expectContext, expectSignedOut, expectStored, guestBearer, openAccountApp,
  profiles, registration, saveContext, stage, tokens,
} from './account-fixture.spec';

const owner = 'Bearer ' + tokens('C').idToken;
const group = '/guest/groups/G';
const session = '/guest/sessions/J';
const delta = { dishId: 'bowl', quantity: 1 };

function issue(page: AccountPage, method: string, path: string, body: unknown, expected: string | null,
  supplied?: string) {
  let failure: HttpErrorResponse | undefined;
  page.client.request(method, stage + path, {
    body,
    headers: supplied ? { Authorization: supplied } : {},
  }).subscribe({ error: (error: HttpErrorResponse) => { failure = error; } });
  const request = page.request(method, path, body, expected);
  page.expectNoRequests();
  return { request, failure: () => failure };
}

async function start() {
  const page = await openAccountApp('/main', 'C', saveContext);
  expectStored('C');
  return page;
}

describe('Outgoing account requests', () => {
  it('ACCT-U1-HTTP-ID sends only the account ID bearer on GET /me', async () => {
    const page = await start();
    const { request } = issue(page, 'GET', '/me', null, owner);
    const headers = request.request.headers;
    expect(headers.keys().every(key =>
      !(headers.getAll(key) ?? []).some(value => value.includes(tokens('C').accessToken)))).toBeTrue();
    request.flush({ id: 'C', firstName: 'Casey', lastName: 'Spring', email: 'c@example.com', role: 'Customer' });
    expectStored('C');
  });

  it('ACCT-U1-HTTP-OWNER authenticates the owner under the guest group prefix', async () => {
    const page = await start();
    for (const [method, path, body] of [
      ['GET', group + '/sessions', null],
      ['DELETE', group + '/sessions/J', null],
      ['POST', group + '/submit', { reservationId: 'R' }],
    ] as const) {
      issue(page, method, path, body, owner).request.flush({});
      expectContext();
      expectStored('C');
    }
  });

  it('ACCT-U1-HTTP-PUBLIC omits account credentials on anonymous requests', async () => {
    const page = await start();
    for (const [method, path, body] of [
      ['POST', '/register', registration],
      ['POST', '/signin', credentials],
      ['GET', '/guest/invites/fixture-invite', null],
      ['POST', '/guest/sessions', { groupReservationId: 'G', guestName: 'Guest' }],
      ['GET', group + '/status', null],
    ] as const) {
      const { request } = issue(page, method, path, body, null);
      const headers = request.request.headers;
      expect(headers.keys().every(key => !(headers.getAll(key) ?? []).some(value =>
        value.includes(tokens('C').accessToken) || value.includes(tokens('C').idToken)))).toBeTrue();
      request.flush({});
    }
    expectStored('C');
    expectContext();
  });

  it('ACCT-U1-HTTP-SESSION preserves each guest bearer across reads and mutations', async () => {
    const page = await start();
    for (const [id, bearer] of [['J', guestBearer], ['K', 'Bearer session-k']] as const) {
      for (const [method, suffix, body] of [
        ['GET', '', null],
        ['GET', '/menu', null],
        ['POST', '/dishes', delta],
        ['DELETE', '/dishes', delta],
        ['POST', '/submit', null],
      ] as const) {
        issue(page, method, '/guest/sessions/' + id + suffix, body, bearer, bearer).request.flush({});
      }
    }
    expectStored('C');
    expectContext();
  });

  it('ACCT-U1-HTTP-EXPIRED prompts sign-in without losing guest data', async () => {
    const page = await start();
    issue(page, 'GET', '/me', null, owner).request.flush({ error: 'Unauthorized' },
      { status: 401, statusText: 'Unauthorized' });
    await page.render();
    expect(page.router.url).toBe('/login');
    action(page.dialog, /^Sign In$/i);
    expectContext();
  });

  it('ACCT-U1-HTTP-GUEST-401 requests invitation recovery without ending the account', async () => {
    const page = await start();
    issue(page, 'GET', session, null, guestBearer, guestBearer).request.flush({ error: 'Unauthorized' },
      { status: 401, statusText: 'Unauthorized' });
    await page.render();
    expect(/(reopen|open|return to|use).{0,40}invit/i.test(document.body.innerText)).toBeTrue();
    expect(page.router.url).not.toBe('/login');
    expectStored('C');
  });

  it('ACCT-U1-HTTP-FORBIDDEN displays a permission error without sign-in', async () => {
    const page = await start();
    issue(page, 'GET', group + '/sessions', null, owner).request.flush({ error: 'Forbidden' },
      { status: 403, statusText: 'Forbidden' });
    await page.render();
    expect(/permission|forbidden|not allowed|access denied/i.test(document.body.innerText)).toBeTrue();
    expect(page.router.url).not.toBe('/login');
    expectStored('C');
  });

  for (const next of ['visitor', 'W'] as const) {
    it('ACCT-U1-HTTP-FORBIDDEN ignores a late 403 after ACCT-U1-NAV-SIGNOUT for ' + next, async () => {
      const page = await start();
      const held = issue(page, 'GET', group + '/sessions', null, owner);
      await page.click(/^Account menu$/i, page.header);
      await page.click(/^Sign Out$/i, page.header);
      expectSignedOut();
      page.expectVisitorHeader();
      expect(page.router.url).toBe('/main');
      expectContext();
      if (next === 'W') {
        await page.click(/^Sign In$/i, page.header);
        await page.submitLogin(profiles.W.email, registration.password);
        page.request('POST', '/signin', { email: profiles.W.email, password: registration.password })
          .flush({ message: 'Signed in', ...tokens('W') });
        await page.render();
        page.request('GET', '/me', null, 'Bearer ' + tokens('W').idToken).flush(profiles.W);
        await page.render();
      }
      const checkCurrent = () => {
        expect(/permission|forbidden|not allowed|access denied/i.test(document.body.innerText)).toBeFalse();
        expect(page.router.url).toBe(next === 'W' ? '/waiter-reservations' : '/main');
        if (next === 'W') { expectStored('W'); page.expectRoleHeader('W'); }
        else { expectSignedOut(); page.expectVisitorHeader(); }
        expectContext();
        page.expectNoRequests();
      };
      checkCurrent();
      held.request.flush({ error: 'Forbidden' }, { status: 403, statusText: 'Forbidden' });
      await page.render();
      checkCurrent();
    });
  }

  it('ACCT-U1-HTTP-ORDER-404 passes the missing order to its caller without a toast', async () => {
    const page = await start();
    const before = document.body.innerText;
    const { request, failure } = issue(page, 'GET', '/orders/R', null, owner);
    request.flush({ error: 'Order not found' }, { status: 404, statusText: 'Not Found' });
    await page.render();
    expect(failure()?.status).toBe(404);
    expect(failure()?.error?.error).toBe('Order not found');
    expect(document.body.innerText === before).toBeTrue();
    expectStored('C');
    expectContext();
  });
});
