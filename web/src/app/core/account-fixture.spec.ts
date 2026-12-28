import { HttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Router } from '@angular/router';
import { App } from '../app';
import { appConfig } from '../app.config';
import { API_BASE_URL } from './api-base-url';

export const stage = 'https://api.invalid/develop';
export const now = Date.parse('2030-01-07T10:00:00Z');
export const registration = {
  firstName: 'Jo-Anne', lastName: "O'Neil", email: 'fresh@example.com',
  password: 'Fixture1!', confirmPassword: 'Fixture1!',
};
export const credentials = { email: registration.email, password: registration.password };

export const profiles = {
  R1A: { id: 'R1A', firstName: 'Jo-Anne', lastName: "O'Neil", email: registration.email, role: 'Customer' },
  C: { id: 'C', firstName: 'Casey', lastName: 'Spring', email: 'c@example.com', role: 'Customer' },
  W: { id: 'W', firstName: 'Will', lastName: 'Lake', email: 'w@example.com', role: 'Waiter' },
  A: { id: 'A', firstName: 'Alex', lastName: 'Winter', email: 'a@example.com', role: 'Admin' },
};
export type Actor = keyof typeof profiles;
export const actors = ['C', 'W', 'A'] as const;
export const destinations = { C: '/main', W: '/waiter-reservations', A: '/reports' };

export function tokens(actor: Actor) {
  return { idToken: 'id-' + actor + '-' + now, accessToken: 'access-' + actor + '-' + now };
}

export const guestBearer = 'Bearer session-j';
export function saveContext() {
  localStorage.setItem('guest:fixture-invite', guestBearer);
  sessionStorage.setItem('waiterPreOrderData', JSON.stringify({ reservationId: 'R' }));
}

export function expectContext() {
  expect(localStorage.getItem('guest:fixture-invite') === guestBearer).toBeTrue();
  expect(JSON.parse(sessionStorage.getItem('waiterPreOrderData') ?? 'null')).toEqual({ reservationId: 'R' });
}

export function expectSignedOut() {
  expect(localStorage.getItem('auth') === null).toBeTrue();
  expect(localStorage.getItem('user') === null).toBeTrue();
}

export function expectTokens(actor: Actor) {
  const auth = JSON.parse(localStorage.getItem('auth') ?? 'null');
  expect(auth?.idToken === tokens(actor).idToken).toBeTrue();
  expect(auth?.accessToken === tokens(actor).accessToken).toBeTrue();
}

// Compare JSON without printing values on failure.
function sameData(actual: unknown, expected: unknown): boolean {
  if (actual === expected) return true;
  if (!actual || !expected || typeof actual !== 'object' || typeof expected !== 'object') return false;
  if (Array.isArray(actual) !== Array.isArray(expected)) return false;
  return Object.keys(actual).length === Object.keys(expected).length &&
    Object.entries(expected).every(([key, value]) => Object.hasOwn(actual, key) &&
      sameData((actual as Record<string, unknown>)[key], value));
}

export function expectStored(actor: Actor) {
  expectTokens(actor);
  expect(sameData(JSON.parse(localStorage.getItem('user') ?? 'null'), profiles[actor])).toBeTrue();
}

export function visible(element: HTMLElement) {
  if (!element.getClientRects().length || getComputedStyle(element).visibility !== 'visible') return false;
  for (let node: HTMLElement | null = element; node; node = node.parentElement) {
    if (getComputedStyle(node).opacity === '0') return false;
  }
  return true;
}

const dialogSelector = 'dialog, [role="dialog"], [role="alertdialog"]';

export function visibleDialog() {
  return Array.from(document.querySelectorAll<HTMLElement>(dialogSelector))
    .find(el => !el.matches('dialog:not([open])') && visible(el));
}

// Capture the rendered /main fixture independently of its component or route configuration.
export function homeContent(page: AccountPage) {
  const content: string[] = [];
  const nodes = document.createTreeWalker(page.root, NodeFilter.SHOW_TEXT);
  for (let node = nodes.nextNode(); node; node = nodes.nextNode()) {
    const element = node.parentElement;
    if (!element || !visible(element) ||
      element.closest(dialogSelector + ', header, [role="banner"], nav, [role="navigation"], footer')) continue;
    const text = node.textContent?.trim().replace(/\s+/g, ' ');
    if (text && !/^Green & Tasty Restaurants$/i.test(text)) content.push(text);
  }
  return content;
}

export function expectHomeUnderlay(underlay: string[], home: string[]) {
  expect(home.length).withContext('Expected distinct home content outside the shell').toBeGreaterThan(0);
  expect(home.every(text => underlay.includes(text))).withContext('Expected home behind Sign In').toBeTrue();
}

export function nameOf(element: HTMLElement) {
  const labels = element.getAttribute('aria-labelledby')?.split(/\s+/)
    .map(id => document.getElementById(id)?.textContent).join(' ');
  const image = element instanceof HTMLImageElement ? element : element.querySelector('img');
  return (element.getAttribute('aria-label') || labels || element.innerText ||
    image?.alt || element.title || '').replace(/\s+/g, ' ').trim();
}

export function action(scope: ParentNode, name: RegExp): HTMLElement {
  const controls = Array.from(scope.querySelectorAll<HTMLElement>(
    'button, a[href], [role="button"], [role="link"], [role="menuitem"], input[type="submit"]',
  ));
  const control = controls.find(el => visible(el) && name.test(nameOf(el)));
  if (!control) throw new Error('Missing visible control ' + name.source);
  return control;
}

export function field(scope: ParentNode, name: RegExp) {
  const input = Array.from(scope.querySelectorAll('input')).find(el => {
    const labels = Array.from(el.labels ?? []).map(label => label.textContent).join(' ');
    return visible(el) && name.test((nameOf(el) || labels).trim().replace(/\s*\*$/, ''));
  });
  if (!input) throw new Error('Missing labelled input ' + name.source);
  return input;
}

export function enter(input: HTMLInputElement, value: string) {
  input.value = value;
  input.dispatchEvent(new Event('input', { bubbles: true }));
  input.dispatchEvent(new Event('change', { bubbles: true }));
  input.dispatchEvent(new Event('blur'));
}

export function disabled(element: HTMLElement) {
  return element.matches(':disabled, [aria-disabled="true"]');
}

export function expectEditableLogin(dialog: HTMLElement) {
  for (const label of [/^email( address)?$/i, /^password$/i]) {
    const input = field(dialog, label);
    expect(input.matches(':disabled') || input.readOnly ||
      !!input.closest('[aria-disabled="true"], [aria-readonly="true"], [inert]')).toBeFalse();
  }
}

type FeedbackMode = 'snapshot' | 'errors';

function validationMessages(input: HTMLInputElement, el: HTMLElement, mode: FeedbackMode) {
  const references = (attr: string) =>
    !!el.id && !!input.getAttribute(attr)?.split(/\s+/).includes(el.id);
  const linked = references('aria-errormessage') ||
    (input.matches('[aria-invalid="true"], :invalid') &&
      references('aria-describedby') && el.matches('[role~="alert"]'));
  // Inspect sibling messages separately so a changing counter cannot refresh a static rule.
  const ownText = Array.from(el.childNodes)
    .some(node => node.nodeType === Node.TEXT_NODE && node.textContent?.trim());
  if (mode === 'errors' && !linked && !ownText) return [];
  const parts: string[] = [];
  const nodes = document.createTreeWalker(el, NodeFilter.SHOW_TEXT);
  for (let node = nodes.nextNode(); node; node = nodes.nextNode()) {
    const parent = node.parentElement;
    if (parent && visible(parent) && !parent.closest('button, [role="button"]')) parts.push(node.textContent ?? '');
  }
  const text = parts.join(' ')
    .replace(/\b\d+\s*(?:\/|of)\s*\d+(?:\s+characters?)?\b/gi, '')
    .replace(/\b\d+\s*(?:characters?\s*)?(?:remaining|left|used)\b/gi, '')
    .replace(/\s+/g, ' ').trim();
  if (!/[a-z]/i.test(text) || /^(?:hint|tip|example)\b/i.test(text)) return [];
  // Capture visible candidates before invalidity or a new error link can change their meaning.
  if (mode === 'snapshot') return [text];
  const failure = /\b(invalid|incorrect|required|error|too (short|long|many|few)|mismatch|different|not allowed)\b/i;
  const rule = /\b(must|cannot|can't|at least|at most|no more than|minimum|maximum|only (use )?letters)\b/i;
  const correction = /\b(enter (a |an )?valid|letters only|doesn't match|does not match|do(n't| not) match|not (a |an )?valid)\b/i;
  return linked || failure.test(text) || rule.test(text) || correction.test(text) ? [text] : [];
}

export function fieldFeedback(input: HTMLInputElement, mode: FeedbackMode = 'snapshot') {
  const messages = new Set<HTMLElement>();
  for (const attr of ['aria-errormessage', 'aria-describedby']) {
    for (const id of input.getAttribute(attr)?.split(/\s+/) ?? []) {
      const target = document.getElementById(id);
      if (target) messages.add(target);
    }
  }
  // An unreferenced message must belong to this field, not a shared form or live region.
  for (let group = input.parentElement; group && !group.matches('form'); group = group.parentElement) {
    if (group.querySelectorAll('input').length !== 1) break;
    for (const el of Array.from(group.querySelectorAll('*'))) {
      if (el instanceof HTMLElement && !el.contains(input) && !el.matches('label, input') &&
        !el.closest('button, [role="button"]')) messages.add(el);
    }
  }
  return Array.from(messages).filter(visible).flatMap(el => validationMessages(input, el, mode));
}

export function expectInlineError(input: HTMLInputElement, before: string[]) {
  const changed = fieldFeedback(input, 'errors').filter(text => !before.includes(text));
  expect(changed.length).withContext('Expected a visible error for the invalid field').toBeGreaterThan(0);
  return changed;
}

function exposedForAnnouncement(el: Element) {
  if (el.closest('[aria-live="off"], [aria-hidden="true"], [hidden], [inert]')) return false;
  // Clipped or off-screen text can still be announced.
  for (let node: Element | null = el; node; node = node.parentElement) {
    const style = getComputedStyle(node);
    if (style.display === 'none' || style.visibility !== 'visible' || style.contentVisibility === 'hidden') return false;
  }
  return true;
}

function accessibleSubmissionContent(region: HTMLElement) {
  const content: string[] = [];
  function read(node: Node, followLabels: boolean): string {
    if (node.nodeType === Node.TEXT_NODE) return node.textContent ?? '';
    if (!(node instanceof Element) || !exposedForAnnouncement(node)) return '';
    if (followLabels) {
      const labels = node.getAttribute('aria-labelledby')?.split(/\s+/).map(id => {
        const label = document.getElementById(id);
        return label ? read(label, false) : '';
      }).join(' ').trim();
      const name = labels || node.getAttribute('aria-label') || node.getAttribute('alt');
      if (name) content.push(name);
    }
    return Array.from(node.childNodes, child => read(child, followLabels)).join(' ');
  }
  // Keep names separate so an unrelated text change cannot refresh a static progress label.
  content.push(read(region, true));
  return content.map(text => text.replace(/\s+/g, ' ').trim()).filter(Boolean);
}

function describesSubmission(text: string, inForm: boolean) {
  const action = /\b(signing (you )?(in|up)|logging (you )?in|creating (an |your )?account|registering|submitting|authenticating)\b/i;
  const account = /\b(credentials|login|account|registration|sign[ -]?(in|up)|password)\b/i;
  const checking = /\b(verifying|checking|validating|processing|confirming|pending|in progress|please wait)\b/i;
  const progress = /^(please wait|loading|processing|pending|in progress|working|one moment)\b/i;
  const submissionProgress = /\bsubmission (?:is )?(?:in progress|pending|underway|being processed)\b/i;
  const failure = /\b(errors?|failed|failure|unable|unsuccessful|invalid|incorrect|rejected|denied|cancelled|canceled|timed out|problem|trouble)\b/i;
  const negated = /\b(no|not|never|cannot|\w+n['’]t)\b/i;
  const retryContext = failure.test(text) || /\b(?:retry(?:ing)?|try(?:ing)? again)\b/i.test(text);
  const evidence = retryContext ? text.replace(/\bplease wait\b/gi, ' ') : text;
  return evidence.split(/[.!?;]+|,\s*(?=(?:please\s+)?(?:do not|don['’]t)\b)/i).some(part => {
    const message = part.trim();
    if (failure.test(message) || negated.test(message)) return false;
    return action.test(message) || (account.test(message) && checking.test(message)) ||
      (inForm && (progress.test(message) || submissionProgress.test(message)));
  });
}

export function pendingSnapshot(scope: HTMLElement, button: HTMLElement) {
  const regions = scope.querySelectorAll<HTMLElement>(
    'progress, [role="status"], [role="alert"], [role="progressbar"], [aria-live="polite"], [aria-live="assertive"]',
  );
  const form = button.closest('form, [role="form"]') ?? scope;
  return Array.from(regions)
    .flatMap(el => accessibleSubmissionContent(el).filter(text => describesSubmission(text, form.contains(el))));
}

export function expectPending(scope: HTMLElement, button: HTMLElement, before: string[]) {
  expect(disabled(button)).toBeTrue();
  expect(pendingSnapshot(scope, button).some(text => !before.includes(text)))
    .withContext('Expected a new accessible submission announcement').toBeTrue();
}

export class AccountPage {
  // Discovery tests own each response. Account tests use an empty home behind sign-in.
  controlDiscovery = false;
  readonly router = TestBed.inject(Router);
  readonly http = TestBed.inject(HttpTestingController);
  readonly client = TestBed.inject(HttpClient);
  readonly root: HTMLElement;
  constructor(readonly fixture: ComponentFixture<App>) {
    this.root = fixture.nativeElement;
  }

  get header() {
    const header = this.root.querySelector<HTMLElement>('header, [role="banner"]');
    if (!header || !visible(header)) throw new Error('Missing visible header');
    return header;
  }

  get dialog() {
    const dialog = visibleDialog();
    if (!dialog) throw new Error('Sign In overlay is absent');
    return dialog;
  }

  async render() {
    this.fixture.detectChanges();
    await this.fixture.whenStable();
    this.fixture.detectChanges();
    if (!this.controlDiscovery && /^\/(main|login)(?:$|[?#])/.test(this.router.url)) {
      for (const resource of ['/locations', '/dishes/popular']) {
        const reads = this.http.match(req => req.method === 'GET' && req.urlWithParams === stage + resource);
        expect(reads.length).toBeLessThanOrEqual(1);
        for (const read of reads) {
          expect(read.request.headers.has('Authorization')).toBeFalse();
          expect(read.request.body).toBeNull();
          if (!read.cancelled) read.flush([]);
        }
      }
      this.fixture.detectChanges();
    }
  }

  async navigate(url: string, state?: Record<string, unknown>) {
    await this.router.navigateByUrl(url, { state });
    await this.render();
  }

  async click(name: RegExp, scope: ParentNode = this.root) {
    action(scope, name).click();
    await this.render();
  }

  expectVisitorHeader() {
    action(this.header, /^Main page$/i);
    action(this.header, /^Book a Table$/i);
    action(this.header, /^Sign In$/i);
    expect(this.header.innerText).not.toMatch(/Sign Out|My Profile|Reports|Reservations/i);
  }

  expectRoleHeader(actor: 'C' | 'W' | 'A') {
    const header = this.header;
    expect(header.innerText).not.toMatch(/\bSign In\b/i);
    if (actor === 'A') {
      action(header, /^Reports$/i);
      expect(header.innerText).not.toMatch(/Reservations/i);
    } else {
      action(header, /^Reservations$/i);
      expect(header.innerText).not.toMatch(/Reports/i);
      if (actor === 'W') {
        action(header, /^Menu$/i);
        action(header, /notification|bell/i);
      } else {
        action(header, /cart/i);
      }
    }
  }

  async submitLogin(email = credentials.email, password = credentials.password) {
    const dialog = this.dialog;
    enter(field(dialog, /^email( address)?$/i), email);
    enter(field(dialog, /^password$/i), password);
    await this.render();
    await this.click(/^Sign In$/i, dialog);
  }

  request(method: string, path: string, body: unknown = null, authorization: string | null = null) {
    const requests = this.http.match(req => req.method === method && req.urlWithParams === stage + path);
    if (requests.length !== 1) throw new Error('Expected exactly one ' + method + ' on the specified stage route');
    const [request] = requests;
    const headers = request.request.headers.getAll('Authorization') ?? [];
    expect(headers.length).toBe(authorization === null ? 0 : 1);
    expect((headers[0] ?? null) === authorization).toBeTrue();
    expect(sameData(request.request.body, body)).toBeTrue();
    return request;
  }

  expectNoRequests() {
    // Match without rendering bodies, credentials or provider messages in a failed assertion.
    expect(this.http.match(() => true).length).toBe(0);
  }
}

let page: AccountPage | undefined;
let initialLocal: Record<string, string>;
let initialSession: Record<string, string>;

function restore(storage: Storage, snapshot: Record<string, string>) {
  storage.clear();
  for (const [key, value] of Object.entries(snapshot)) storage.setItem(key, value);
}

afterEach(() => {
  if (!page) return;
  try {
    page.expectNoRequests();
    page.http.verify();
  } finally {
    TestBed.resetTestingModule();
    restore(localStorage, initialLocal);
    restore(sessionStorage, initialSession);
    page = undefined;
  }
});

export async function openAccountApp(url: string, actor?: Actor, setup?: () => void, reload = false) {
  if (!page) {
    initialLocal = JSON.parse(JSON.stringify(localStorage));
    initialSession = JSON.parse(JSON.stringify(sessionStorage));
    spyOn(Date, 'now').and.returnValue(now);
  } else {
    page.expectNoRequests();
    page.http.verify();
    TestBed.resetTestingModule();
  }
  if (!reload) {
    localStorage.clear();
    sessionStorage.clear();
    if (actor) {
      localStorage.setItem('auth', JSON.stringify(tokens(actor)));
      localStorage.setItem('user', JSON.stringify(profiles[actor]));
    }
  }
  setup?.();
  await TestBed.configureTestingModule({
    imports: [App],
    providers: [...appConfig.providers, { provide: API_BASE_URL, useValue: stage }, provideHttpClientTesting()],
  }).compileComponents();
  page = new AccountPage(TestBed.createComponent(App));
  page.fixture.detectChanges();
  if (url) await page.navigate(url);
  return page;
}

export function reloadAccountApp(url: string) {
  return openAccountApp(url, undefined, undefined, true);
}
