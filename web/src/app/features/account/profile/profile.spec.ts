import { TestRequest } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import {
  AccountPage, action, disabled, enter, expectContext, expectEditableLogin, expectInlineError,
  expectSignedOut, field, fieldFeedback, nameOf, openAccountApp, saveContext, stage, visible,
} from '../../../core/account-fixture.spec';
import { AccountSession, User } from '../../../core/account-session';

const p: User = {
  id: 'P', role: 'Customer', firstName: 'Paula', lastName: 'Reed', email: 'p@example.com',
};
const edits = { firstName: 'Mary-Jane', lastName: "O'Neil" };
const saved = { ...p, ...edits };
const corrected = { firstName: 'Marie', lastName: 'Dale' };
const auth = { idToken: 'id-P', accessToken: 'access-P' };
const fresh = { idToken: 'new-id-P', accessToken: 'new-access-P' };
const bearer = 'Bearer ' + auth.idToken;
const empty = 'Profile image is not uploaded so far.';
const uploaded = 'Photo was uploaded successfully!';
const oldPassword = 'Before1!';
const newPassword = 'After2!Z';
const imagePath = '/users/P/profile-image';

// Distinct PNG bytes and independent signed-read stand-ins. Native <img> reads stay local.
function png(color: string) {
  const canvas = document.createElement('canvas');
  canvas.width = canvas.height = 3;
  const context = canvas.getContext('2d')!;
  context.fillStyle = color;
  context.fillRect(0, 0, canvas.width, canvas.height);
  const url = canvas.toDataURL('image/png');
  const base64 = url.split(',')[1];
  const bytes = Uint8Array.from(atob(base64), char => char.charCodeAt(0));
  return { url, base64, file: new File([bytes], 'portrait.png', { type: 'image/png' }) };
}

const original = png('navy');
const selected = png('green');
const replacement = png('orange');

function matches(actual: unknown, expected: object): boolean {
  return !!actual && typeof actual === 'object' &&
    Object.keys(actual).length === Object.keys(expected).length &&
    Object.entries(expected).every(([key, value]) => (actual as Record<string, unknown>)[key] === value);
}

function expectAccount(user: User, tokens = auth) {
  const session = TestBed.inject(AccountSession);
  expect(session.idToken === tokens.idToken).toBeTrue();
  expect(matches(session.user(), user)).withContext('In-memory profile').toBeTrue();
  expect(matches(JSON.parse(localStorage.getItem('user') ?? 'null'), user)).withContext('Stored profile').toBeTrue();
  expect(matches(JSON.parse(localStorage.getItem('auth') ?? 'null'), tokens)).withContext('Stored tokens').toBeTrue();
}

describe('Profile', () => {
  let page: AccountPage;
  let previous: string;
  let current: string;
  let refreshed: string;
  let destination: string;
  let confirmed: User | null;
  let sessionTokens: typeof auth;

  beforeEach(() => {
    previous = URL.createObjectURL(original.file);
    current = URL.createObjectURL(selected.file);
    refreshed = URL.createObjectURL(selected.file);
    destination = '/profile';
    confirmed = p;
    sessionTokens = auth;
  });

  afterEach(() => {
    URL.revokeObjectURL(previous);
    URL.revokeObjectURL(current);
    URL.revokeObjectURL(refreshed);
    expect(page.router.url === destination).withContext('Exit URL').toBeTrue();
    if (confirmed) expectAccount(confirmed, sessionTokens);
    else expectLogin();
    expectContext();
    page.expectNoRequests();
  });

  async function open(path = '/profile') {
    page = await openAccountApp(path, undefined, () => {
      saveContext();
      localStorage.setItem('auth', JSON.stringify(auth));
      localStorage.setItem('user', JSON.stringify(p));
    });
    expect(page.router.url === path).withContext('Guarded entry').toBeTrue();
  }

  function main() {
    const content = page.root.querySelector<HTMLElement>('main, [role="main"]');
    if (!content || !visible(content)) throw new Error('Missing profile content');
    return content;
  }

  function controls(pattern: RegExp) {
    return Array.from(main().querySelectorAll<HTMLElement>('button, [role="tab"], a[href]'))
      .filter(el => visible(el) && pattern.test(nameOf(el)));
  }

  async function press(pattern: RegExp) {
    const buttons = controls(pattern);
    if (buttons.length !== 1 || disabled(buttons[0])) throw new Error('Expected enabled control ' + pattern.source);
    buttons[0].click();
    await page.render();
  }

  function announced(pattern: RegExp) {
    const live = page.root.querySelectorAll<HTMLElement>(
      '[role="status"], [role="alert"], [aria-live="polite"], [aria-live="assertive"]',
    );
    return Array.from(live).some(el => visible(el) &&
      !el.closest('[hidden], [inert], [aria-hidden="true"], [aria-live="off"]') && pattern.test(el.innerText));
  }

  function expectFailure() {
    expect(announced(/could not|couldn.t|unable|failed|uncertain|unknown|not sure|cannot|error/i))
      .withContext('Expected an announced failure').toBeTrue();
  }

  function expectRecovered() {
    expect(announced(/could not|couldn.t|unable|failed|uncertain|unknown|not sure|cannot|error/i)).toBeFalse();
    expect(controls(/retry|try again/i).length).toBe(0);
  }

  async function reply(request: TestRequest, body: object | string) {
    request.flush(body);
    await page.render();
  }

  async function failRequest(request: TestRequest, status: number, body: object = { error: 'Request failed.' }) {
    if (status === 0) request.error(new ProgressEvent('error'));
    else request.flush(body, { status, statusText: 'Request failed' });
    await page.render();
  }

  function readProfile() {
    return page.request('GET', '/me', null, bearer);
  }

  function readImage() {
    return page.request('GET', imagePath);
  }

  async function load(user = p, url = previous) {
    const profile = readProfile();
    page.expectNoRequests();
    await reply(profile, user);
    confirmed = user;
    await reply(readImage(), url ? { presignedUrl: url } : empty);
    page.expectNoRequests();
  }

  async function ready() {
    await open();
    await load();
  }

  function names() {
    return [field(main(), /^first name$/i), field(main(), /^last name$/i)];
  }

  function expectIdentity(user: User) {
    const inputs = names();
    [user.firstName, user.lastName].forEach((value, index) => {
      expect(inputs[index].value === value).withContext('Profile name').toBeTrue();
      expect(disabled(inputs[index]) || inputs[index].readOnly).toBeFalse();
    });
    const email = field(main(), /^email( address)?$/i);
    expect(email.value === user.email && (email.readOnly || disabled(email))).toBeTrue();
    expectAccount(user);
  }

  async function expectMenu(user: User) {
    await page.click(/^Account menu$/i, page.header);
    const text = page.header.innerText.replace(/\s+/g, ' ');
    for (const value of [user.firstName + ' ' + user.lastName, user.email, user.role]) {
      expect(text.includes(value)).withContext('Account menu identity').toBeTrue();
    }
    action(page.header, /^My Profile$/i);
    await page.click(/^Account menu$/i, page.header);
  }

  async function fromMenu() {
    await page.click(/^Account menu$/i, page.header);
    await page.click(/^My Profile$/i, page.header);
    expect(page.router.url === '/profile').toBeTrue();
  }

  function pictures() {
    return Array.from(main().querySelectorAll('img')).filter(visible);
  }

  async function expectAvatar(url: string) {
    const image = pictures().find(img => img.src === url && !/preview/i.test(nameOf(img)));
    if (!image) throw new Error('Missing confirmed avatar');
    await image.decode();
    expect(image.naturalWidth).toBeGreaterThan(0);
    page.expectNoRequests();
  }

  function expectFallback() {
    const fallback = Array.from(main().querySelectorAll<HTMLElement>('[role="img"], img'))
      .some(el => visible(el) && /default|fallback|placeholder|no (photo|image|avatar)/i.test(nameOf(el)));
    expect(fallback).withContext('Expected an accessible fallback avatar').toBeTrue();
    expect(Array.from(main().querySelectorAll('img')).some(img =>
      (img.getAttribute('src') ?? '').includes(empty) || img.src.includes(encodeURI(empty)))).toBeFalse();
  }

  const general = /^general information$/i;
  const password = /^change password$/i;
  const save = /^save( changes)?$/i;
  const retryProfile = /retry (profile|names?)|try again/i;
  const retryImage = /retry (image|photo|avatar)|try again/i;

  it('ACCT-M3B-U1-TABS switches both panels at the guarded URL', async () => {
    await open();
    const available = [general, password].map(pattern => controls(pattern).length === 1);
    expect(available).withContext('General information and Change Password tabs').toEqual([true, true]);
    if (available.includes(false)) return;
    await load();
    expectIdentity(p);
    await press(password);
    passwordFields();
    expect(page.router.url === '/profile').toBeTrue();
    await press(general);
    expectIdentity(p);
  });

  it('ACCT-M3B-U1-MENU opens the profile from the account menu', async () => {
    await open('/main');
    await fromMenu();
    await load();
    expectIdentity(p);
    expect(controls(password).length).toBe(1);
  });

  it('ACCT-M3B-U1-LOADING announces the pending profile and prevents early saves', async () => {
    await open();
    const request = readProfile();
    expect(announced(/loading|retrieving/i)).toBeTrue();
    expect(controls(save).every(disabled)).toBeTrue();
    const other = ['Casey', 'Spring', 'Alex', 'Winter', 'Will', 'Lake'];
    const displayed = main().innerText + Array.from(main().querySelectorAll('input'), el => el.value).join(' ');
    expect(other.some(name => displayed.includes(name))).toBeFalse();
    page.expectNoRequests();
    await reply(request, p);
    await reply(readImage(), empty);
  });

  it('ACCT-M3B-U1-IDENTITY renders the freshly read identity, email and avatar', async () => {
    await open();
    await load(saved);
    expectIdentity(saved);
    await expectAvatar(previous);
  });

  async function failedLoad() {
    await open();
    await failRequest(readProfile(), 503);
    expectFailure();
    expectAccount(p);
    await expectMenu(p);
    page.expectNoRequests();
  }

  it('ACCT-M3B-U1-PROFILE-FAIL keeps the confirmed account and offers retry', async () => {
    await failedLoad();
    expect(controls(retryProfile).some(button => !disabled(button))).toBeTrue();
  });

  it('ACCT-M3B-U1-PROFILE-RETRY reads the current identity without a mutation', async () => {
    await failedLoad();
    await press(retryProfile);
    await load(saved);
    expectIdentity(saved);
    expectRecovered();
  });

  it('ACCT-M3B-U1-AVATAR displays the anonymous lookup result as a native image', async () => {
    await ready();
    await expectAvatar(previous);
  });

  it('ACCT-M3B-U1-AVATAR-EMPTY uses a fallback for the JSON message', async () => {
    await open();
    await load(p, '');
    expectFallback();
  });

  it('ACCT-M3B-U1-AVATAR-BROKEN falls back when a signed image cannot render', async () => {
    await ready();
    await expectAvatar(previous);
    pictures().find(img => img.src === previous)!.dispatchEvent(new Event('error'));
    await page.render();
    expectFallback();
    expect(pictures().some(img => img.src === previous)).toBeFalse();
    expectIdentity(p);
  });

  async function editNames(values = edits) {
    const [first, last] = names();
    enter(first, values.firstName);
    enter(last, values.lastName);
    await page.render();
  }

  function nameWrite(values = edits) {
    return page.request('PUT', '/me', values, bearer);
  }

  async function submitNames() {
    await editNames();
    await press(save);
    return nameWrite();
  }

  async function refreshNames(user = saved) {
    const request = readProfile();
    expectAccount(p);
    await expectMenu(p);
    page.expectNoRequests();
    await reply(request, user);
    confirmed = user;
    expectIdentity(user);
    await expectMenu(user);
    page.expectNoRequests();
  }

  async function saveNames() {
    await reply(await submitNames(), { message: 'Names saved' });
    await refreshNames();
    expect(page.router.url === '/profile').toBeTrue();
  }

  async function attemptRepeat(button: HTMLElement, pending: RegExp) {
    expect(disabled(button)).withContext('Repeated submission disabled').toBeTrue();
    expect(announced(pending)).withContext('Pending work announced').toBeTrue();
    button.click();
    button.closest('form')?.dispatchEvent(new Event('submit', { bubbles: true, cancelable: true }));
    await page.render();
  }

  for (const [index, id] of ['ACCT-M3B-U1-NAME-FIRST', 'ACCT-M3B-U1-NAME-LAST'].entries()) {
    for (const [kind, invalid] of [
      ['short', 'A'], ['overlong', 'A'.repeat(51)], ['digit', 'Ann2'], ['non-ASCII', 'Joë'],
    ]) {
      it(id + ' rejects a ' + kind + ' value inline', async () => {
        await ready();
        const input = names()[index];
        const before = fieldFeedback(input);
        enter(input, invalid);
        await page.render();
        if (controls(save).some(button => !disabled(button))) await press(save);
        expectInlineError(input, before);
        page.expectNoRequests();
      });
    }
  }

  it('ACCT-M3B-U1-NAME-PENDING prevents a second save and retains the confirmed header', async () => {
    await ready();
    await editNames();
    const [button] = controls(save);
    await press(save);
    await attemptRepeat(button, /saving|updating|submitting/i);
    const request = nameWrite();
    await expectMenu(p);
    expectAccount(p);
    page.expectNoRequests();
    await reply(request, { message: 'Saved' });
    await refreshNames();
  });

  it('ACCT-M3B-U1-NAME-SAVE refreshes profile and header without landing navigation', async () => {
    await ready();
    await saveNames();
  });

  it('ACCT-M3B-U1-NAME-REOPEN returns through My Profile with the updated name', async () => {
    await ready();
    await saveNames();
    await page.navigate('/main');
    await fromMenu();
    await load(saved);
    expectIdentity(saved);
    await expectMenu(saved);
  });

  function preview() {
    return pictures().find(img => /preview/i.test(nameOf(img)));
  }

  async function choose(image = selected) {
    const input = main().querySelector<HTMLInputElement>('input[type=file]');
    if (!input) throw new Error('Missing image chooser');
    const files = new DataTransfer();
    files.items.add(image.file);
    input.files = files.files;
    input.dispatchEvent(new Event('change', { bubbles: true }));
    await page.render();
    // FileReader completion can arrive after Angular first settles.
    for (let i = 0; i < 30 && !preview(); i++) {
      await new Promise(resolve => setTimeout(resolve, 10));
      await page.render();
    }
    const shown = preview();
    if (!shown) throw new Error('Missing selected image preview');
    await shown.decode();
    expect(shown.src === image.url || shown.src.startsWith('blob:')).toBeTrue();
    const canvas = document.createElement('canvas');
    canvas.width = shown.naturalWidth;
    canvas.height = shown.naturalHeight;
    canvas.getContext('2d')!.drawImage(shown, 0, 0);
    expect(canvas.toDataURL('image/png') === image.url).withContext('Selected PNG preview').toBeTrue();
    page.expectNoRequests();
  }

  function imageWrite(image = selected) {
    const calls = page.http.match(req => req.method === 'PUT' && req.urlWithParams === stage + '/me/profile-image');
    if (calls.length !== 1) throw new Error('Expected one image upload');
    const { headers, body } = calls[0].request;
    const values = headers.getAll('Authorization') ?? [];
    expect(values.length === 1 && values[0] === bearer).toBeTrue();
    expect(matches(body, { base64Image: image.base64 }) || matches(body, { base64Image: image.url }))
      .withContext('Only base64Image containing the selected PNG').toBeTrue();
    return calls[0];
  }

  async function submitImage() {
    await choose();
    await press(save);
    return imageWrite();
  }

  async function confirmUpload(request: TestRequest, url = current) {
    await reply(request, uploaded);
    await reply(readImage(), { presignedUrl: url });
    await expectAvatar(url);
    expect(!!preview()).toBeFalse();
  }

  it('ACCT-M3B-U1-PREVIEW keeps the confirmed photo beside the local selection', async () => {
    await ready();
    await choose();
    await expectAvatar(previous);
  });

  it('ACCT-M3B-U1-IMAGE-PENDING sends the selected PNG only once', async () => {
    await ready();
    await choose();
    const [button] = controls(save);
    await press(save);
    await attemptRepeat(button, /uploading|saving|updating/i);
    await confirmUpload(imageWrite());
  });

  it('ACCT-M3B-U1-IMAGE-SAVE reads back the new image after an upload message', async () => {
    await ready();
    await confirmUpload(await submitImage());
  });

  it('ACCT-M3B-U1-IMAGE-SAME renders the identical-upload result directly', async () => {
    await ready();
    await confirmUpload(await submitImage());
    await reply(await submitImage(), { presignedUrl: refreshed });
    await expectAvatar(refreshed);
    expect(!!preview()).toBeFalse();
  });

  async function failedImageRead() {
    await ready();
    await expectAvatar(previous);
    await reply(await submitImage(), uploaded);
    await failRequest(readImage(), 503);
    expectFailure();
    expectIdentity(p);
    await expectAvatar(previous);
  }

  it('ACCT-M3B-U1-AVATAR-FAIL keeps the confirmed avatar through a failed lookup', async () => {
    await failedImageRead();
    expect(controls(retryImage).some(button => !disabled(button))).toBeTrue();
  });

  it('ACCT-M3B-U1-AVATAR-RETRY retries only the anonymous lookup', async () => {
    await failedImageRead();
    await press(retryImage);
    await reply(readImage(), { presignedUrl: current });
    await expectAvatar(current);
    expectRecovered();
  });

  async function submitBoth() {
    await ready();
    await editNames();
    await choose();
    await press(save);
    const names = nameWrite();
    const image = imageWrite();
    page.expectNoRequests();
    return { names, image };
  }

  it('ACCT-M3B-U1-PARTIAL-NAME retries only the corrected PNG after names succeed', async () => {
    const calls = await submitBoth();
    await failRequest(calls.image, 400, { error: 'Choose a different image.' });
    await reply(calls.names, { message: 'Saved' });
    await refreshNames();
    expect(main().innerText.includes('Choose a different image.')).toBeTrue();
    await expectAvatar(previous);
    await choose(replacement);
    await press(save);
    const url = URL.createObjectURL(replacement.file);
    try {
      await confirmUpload(imageWrite(replacement), url);
    } finally {
      URL.revokeObjectURL(url);
    }
    expectIdentity(saved);
  });

  it('ACCT-M3B-U1-PARTIAL-IMAGE retries only corrected names after a successful upload', async () => {
    const calls = await submitBoth();
    await failRequest(calls.names, 400, { error: 'Correct the submitted name.' });
    await confirmUpload(calls.image);
    expect(main().innerText.includes('Correct the submitted name.')).toBeTrue();
    expectAccount(p);
    await expectMenu(p);
    await editNames(corrected);
    await press(save);
    await reply(nameWrite(corrected), { message: 'Saved' });
    await refreshNames({ ...p, ...corrected });
    await expectAvatar(current);
  });

  function passwordFields() {
    return [
      field(main(), /^(old|current) password$/i),
      field(main(), /^new password$/i),
      field(main(), /^confirm( new)? password$|^password confirmation$/i),
    ];
  }

  async function fillPasswords(values = [oldPassword, newPassword, newPassword]) {
    await press(password);
    passwordFields().forEach((input, index) => enter(input, values[index]));
    await page.render();
  }

  function passwordButton() {
    const form = passwordFields()[0].form;
    if (!form) throw new Error('Missing change password form');
    return action(form, /^(change password|save( changes| password)?|update password)$/i);
  }

  async function sendPassword() {
    passwordButton().click();
    await page.render();
    return page.request('PUT', '/me/change-password', {
      oldPassword, newPassword, accessToken: auth.accessToken,
    }, bearer);
  }

  function expectPrivate() {
    const surfaces = [
      JSON.stringify(localStorage), JSON.stringify(sessionStorage), page.router.url,
      page.root.innerText, JSON.stringify(TestBed.inject(AccountSession).user()),
    ];
    for (const secret of [oldPassword, newPassword]) {
      expect(surfaces.every(text => !text.includes(secret) && !text.includes(encodeURIComponent(secret))))
        .withContext('Password must stay transient').toBeTrue();
    }
  }

  function expectLogin() {
    expectSignedOut();
    const session = TestBed.inject(AccountSession);
    expect(!session.user() && !session.idToken).toBeTrue();
    expect(page.router.url === '/login').toBeTrue();
    expectEditableLogin(page.dialog);
    action(page.dialog, /^Sign In$/i);
    expectPrivate();
    expectContext();
    page.expectNoRequests();
  }

  async function finishPassword(request: TestRequest, failure?: number) {
    destination = '/login';
    confirmed = null;
    if (failure === undefined) await reply(request, { message: 'Password changed' });
    else await failRequest(request, failure);
    expectLogin();
    if (failure !== undefined) {
      const dialog = page.dialog.innerText;
      expect(/could not confirm|unable to confirm|uncertain|unknown|may have|cannot confirm/i.test(dialog))
        .withContext('Explain the uncertain password outcome in the sign-in dialog').toBeTrue();
      expect(/verify|check|try (your|the)|sign in (to|with)/i.test(dialog)).toBeTrue();
    }
  }

  it('ACCT-M3B-U1-PASSWORD-RULES explains all requirements beside the masked fields', async () => {
    await ready();
    await press(password);
    for (const input of passwordFields()) expect(input.type).toBe('password');
    for (const rule of [/\b8\b.*\b16\b/, /upper.?case|capital/i, /lower.?case/i, /digit|number/i, /symbol|special/i]) {
      expect(rule.test(main().innerText.replace(/\s+/g, ' '))).withContext(rule.source).toBeTrue();
    }
  });

  for (const [id, values, index, message] of [
    ['ACCT-M3B-U1-PASSWORD-OLD', ['', newPassword, newPassword], 0, /required|enter|provide/i],
    ['ACCT-M3B-U1-PASSWORD-NEW', [oldPassword, '', newPassword], 1, /required|enter|provide/i],
    ['ACCT-M3B-U1-PASSWORD-CONFIRM', [oldPassword, newPassword, ''], 2, /required|enter|provide|confirm/i],
    ['ACCT-M3B-U1-PASSWORD-MISMATCH', [oldPassword, newPassword, 'Else3!UV'], 2, /match|same/i],
    ['ACCT-M3B-U1-PASSWORD-REUSE', [oldPassword, oldPassword, oldPassword], 1, /different|same|reuse|must differ/i],
  ] as const) {
    it(id + ' rejects the invalid change inline', async () => {
      await ready();
      await press(password);
      const inputs = passwordFields();
      const before = fieldFeedback(inputs[index]);
      inputs.forEach((input, i) => enter(input, values[i]));
      await page.render();
      passwordButton().click();
      await page.render();
      const errors = expectInlineError(inputs[index], before);
      expect(errors.some(text => message.test(text))).toBeTrue();
      page.expectNoRequests();
    });
  }

  it('ACCT-M3B-U1-PASSWORD-PENDING prevents replay with distinct account tokens', async () => {
    await ready();
    await fillPasswords();
    const button = passwordButton();
    const request = await sendPassword();
    await attemptRepeat(button, /saving|changing|updating|submitting/i);
    page.expectNoRequests();
    await finishPassword(request);
  });

  it('ACCT-M3B-U1-PASSWORD-PRIVACY keeps credentials out of stored and displayed state', async () => {
    await ready();
    const writes = spyOn(Storage.prototype, 'setItem').and.callThrough();
    await fillPasswords();
    expectPrivate();
    const request = await sendPassword();
    expectPrivate();
    await finishPassword(request);
    const persisted = JSON.stringify(writes.calls.allArgs());
    expect(!persisted.includes(oldPassword) && !persisted.includes(newPassword)).toBeTrue();
  });

  it('ACCT-M3B-U1-PASSWORD-SAVE clears the account and opens sign-in', async () => {
    await ready();
    await fillPasswords();
    await finishPassword(await sendPassword());
  });

  async function signInAgain() {
    await page.submitLogin(p.email, newPassword);
    const request = page.request('POST', '/signin', { email: p.email, password: newPassword });
    expectSignedOut();
    page.expectNoRequests();
    return request;
  }

  it('ACCT-M3B-U1-PASSWORD-SIGNIN signs in again and restores the edited Customer', async () => {
    await ready();
    await saveNames();
    await fillPasswords();
    await finishPassword(await sendPassword());
    await reply(await signInAgain(), { message: 'Signed in', ...fresh });
    const read = page.request('GET', '/me', null, 'Bearer ' + fresh.idToken);
    expect(page.router.url === '/login').toBeTrue();
    expect(localStorage.getItem('user') === null).toBeTrue();
    await reply(read, saved);
    destination = '/main';
    sessionTokens = fresh;
    confirmed = saved;
    expectAccount(saved, fresh);
    page.expectRoleHeader('C');
    await expectMenu(saved);
    expectPrivate();
  });

  it('ACCT-M3B-U1-ERROR-TEXT displays the server response and permits correction', async () => {
    await ready();
    await failRequest(await submitNames(), 400, { error: 'Please correct the chosen family name.' });
    expect(main().innerText.includes('Please correct the chosen family name.')).toBeTrue();
    expectAccount(p);
    await expectMenu(p);
    await editNames(corrected);
    await press(save);
    await reply(nameWrite(corrected), { message: 'Saved' });
    await refreshNames({ ...p, ...corrected });
  });

  it('ACCT-M3B-U1-ERROR-FIELDS associates each server error only with its field', async () => {
    await ready();
    const first = 'Revise the given name.';
    const last = 'Revise the family name.';
    await failRequest(await submitNames(), 400, {
      title: 'Validation failed', errors: { firstName: [first], lastName: [last] },
    });
    const feedback = names().map(input => fieldFeedback(input).join(' '));
    expect(feedback[0].includes(first) && !feedback[0].includes(last)).toBeTrue();
    expect(feedback[1].includes(last) && !feedback[1].includes(first)).toBeTrue();
    expect(announced(/success|saved|updated/i)).toBeFalse();
  });

  it('ACCT-M3B-U1-EXPIRED clears only the expired account', async () => {
    await ready();
    await failRequest(await submitNames(), 401);
    confirmed = null;
    destination = '/login';
    expectLogin();
  });

  it('ACCT-M3B-U1-FORBIDDEN explains the denial without expiring P', async () => {
    await ready();
    await failRequest(await submitNames(), 403);
    expect(announced(/permission|forbidden|not allowed|access denied/i)).toBeTrue();
    await expectMenu(p);
  });

  it('ACCT-M3B-U1-NAME-REFRESH-FAIL retries only the read after a successful save', async () => {
    await ready();
    await reply(await submitNames(), { message: 'Saved' });
    await failRequest(readProfile(), 503);
    expectFailure();
    expectAccount(p);
    await expectMenu(p);
    page.expectNoRequests();
    await press(retryProfile);
    await refreshNames();
    expectRecovered();
  });

  it('ACCT-M3B-U1-IMAGE-REFRESH-FAIL retries only the lookup after an accepted upload', async () => {
    await failedImageRead();
    await press(retryImage);
    await reply(readImage(), { presignedUrl: current });
    await expectAvatar(current);
    expectRecovered();
    expect(!!preview()).toBeFalse();
  });

  async function blockReplay() {
    const [button] = controls(save);
    if (button) {
      expect(disabled(button)).withContext('Do not offer another write before reconciliation').toBeTrue();
      button.click();
      await page.render();
    }
    page.expectNoRequests();
  }

  async function uncertain(kind: 'name' | 'image', status: number) {
    await ready();
    const write = kind === 'name' ? await submitNames() : await submitImage();
    page.expectNoRequests();
    await failRequest(write, status);
    expectFailure();
    if (status === 0) {
      expect(announced(/could not confirm|unable to confirm|uncertain|unknown|may have|cannot confirm/i)).toBeTrue();
    }
    const check = kind === 'name' ? readProfile() : readImage();
    expectAccount(p);
    await expectMenu(p);
    await expectAvatar(previous);
    await blockReplay();
    return check;
  }

  for (const [status, nameId, imageId, passwordId] of [
    [500, 'ACCT-M3B-U1-NAME-500', 'ACCT-M3B-U1-IMAGE-500', 'ACCT-M3B-U1-PASSWORD-500'],
    [503, 'ACCT-M3B-U1-NAME-503', 'ACCT-M3B-U1-IMAGE-503', 'ACCT-M3B-U1-PASSWORD-503'],
    [0, 'ACCT-M3B-U1-NAME-LOST', 'ACCT-M3B-U1-IMAGE-LOST', 'ACCT-M3B-U1-PASSWORD-LOST'],
  ] as const) {
    it(nameId + ' reads the account before allowing another save', async () => {
      await reply(await uncertain('name', status), p);
      await expectMenu(p);
    });

    it(imageId + ' reads the image anonymously before allowing another upload', async () => {
      await reply(await uncertain('image', status), { presignedUrl: previous });
      await expectAvatar(previous);
    });

    it(passwordId + ' explains the uncertain change and returns to sign-in', async () => {
      await ready();
      await fillPasswords();
      await finishPassword(await sendPassword(), status);
    });
  }

  it('ACCT-M3B-U1-NAME-CONFIRMED adopts the confirmed change without resubmitting', async () => {
    await reply(await uncertain('name', 0), saved);
    confirmed = saved;
    expectIdentity(saved);
    await expectMenu(saved);
    await blockReplay();
  });

  it('ACCT-M3B-U1-NAME-UNCHANGED shows the old names and allows explicit retry', async () => {
    await reply(await uncertain('name', 503), p);
    await expectMenu(p);
    const displayed = main().innerText + ' ' + names().map(input => input.value).join(' ');
    expect(displayed.includes(p.firstName) && displayed.includes(p.lastName)).toBeTrue();
    page.expectNoRequests();
    await press(/^retry (name|names|name save)$|^save( changes)?$/i);
    await reply(nameWrite(), { message: 'Saved' });
    await refreshNames();
  });

  it('ACCT-M3B-U1-NAME-READ-FAIL locks out writes until the read retry resolves', async () => {
    await failRequest(await uncertain('name', 500), 503);
    expectFailure();
    await expectMenu(p);
    await blockReplay();
    await press(retryProfile);
    await refreshNames();
  });

  async function compareImage(url: string) {
    await reply(await uncertain('image', 0), { presignedUrl: url });
    await expectAvatar(url);
    expect(!!preview()).withContext('Retain a separate preview for comparison').toBeTrue();
    await blockReplay();
  }

  it('ACCT-M3B-U1-IMAGE-CONFIRMED lets P confirm a match without re-uploading', async () => {
    await compareImage(current);
    await press(/^(yes|confirm|keep|it matches|image matches|this matches)/i);
    await expectAvatar(current);
    expect(!!preview()).toBeFalse();
    await blockReplay();
  });

  it('ACCT-M3B-U1-IMAGE-UNCHANGED lets P reject the previous image and retry', async () => {
    await compareImage(previous);
    await press(/^(no\b|not (the|my)|different|does not match|doesn.t match|it doesn.t match)/i);
    page.expectNoRequests();
    await press(/^retry upload$|^save( changes)?$/i);
    await confirmUpload(imageWrite());
  });

  it('ACCT-M3B-U1-IMAGE-ABSENT permits an explicit retry after an empty lookup', async () => {
    await reply(await uncertain('image', 500), empty);
    expectFallback();
    expect(pictures().some(image => image.src === previous)).toBeFalse();
    page.expectNoRequests();
    await press(/^retry upload$|^save( changes)?$/i);
    await confirmUpload(imageWrite());
  });

  it('ACCT-M3B-U1-IMAGE-READ-FAIL retries the anonymous read before another upload', async () => {
    await failRequest(await uncertain('image', 503), 500);
    expectFailure();
    await expectAvatar(previous);
    await blockReplay();
    await press(retryImage);
    await reply(readImage(), { presignedUrl: current });
    await expectAvatar(current);
    expect(!!preview()).toBeTrue();
    await blockReplay();
  });

  it('ACCT-M3B-U1-PASSWORD-REJECTED keeps sign-in editable after invalid credentials', async () => {
    await ready();
    await fillPasswords();
    await finishPassword(await sendPassword(), 0);
    await failRequest(await signInAgain(), 401, { error: 'Invalid credentials.' });
    expectLogin();
    expect(/incorrect|invalid/i.test(page.dialog.innerText)).toBeTrue();
    expect(announced(/success|password (changed|updated)/i)).toBeFalse();
  });
});
