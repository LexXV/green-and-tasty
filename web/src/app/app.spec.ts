import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { App } from './app';
import { openAccountApp } from './core/account-fixture.spec';

describe('App', () => {
  for (const [id, url] of [
    ['ACCT-U1-NAV-ROOT', '/'],
    ['ACCT-U1-NAV-UNKNOWN', '/unknown-account-fixture'],
  ] as const) {
    it(id, async () => {
      const page = await openAccountApp(url);
      expect(page.router.url).toBe('/main');
      page.expectVisitorHeader();
    });
  }

  it('renders the restaurant heading and router outlet', async () => {
    await TestBed.configureTestingModule({
      imports: [App],
      providers: [provideRouter([])],
    }).compileComponents();

    const fixture = TestBed.createComponent(App);
    fixture.detectChanges();

    const root = fixture.nativeElement as HTMLElement;
    expect(root.querySelector('h1')?.textContent?.trim()).toBe('Green & Tasty Restaurants');
    expect(root.querySelector('router-outlet')).not.toBeNull();
  });
});
