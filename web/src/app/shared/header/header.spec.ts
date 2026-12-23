import { action, destinations, openAccountApp, visible } from '../../core/account-fixture.spec';

function brand(header: HTMLElement) {
  const link = header.querySelector<HTMLElement>('a[href$="/main"], a[href="/"]');
  if (!link || !visible(link)) throw new Error('Missing linked brand');
  expect(/green\s*(&|and)\s*tasty/i.test(link.innerText + ' ' + (link.getAttribute('aria-label') ?? '')) ||
    !!link.querySelector('img, svg')).toBeTrue();
  return link;
}

function active(header: HTMLElement, name: RegExp) {
  const link = action(header, name);
  expect(!!link.closest('[aria-current="page"], [aria-current="true"], .active, .router-link-active')).toBeTrue();
  return link;
}

describe('Header', () => {
  it('ACCT-U1-NAV-BRAND returns from registration to active home navigation', async () => {
    const page = await openAccountApp('/signup');
    brand(page.header).click();
    await page.render();
    expect(page.router.url).toBe('/main');
    active(page.header, /^Main page$/i);
    page.expectVisitorHeader();
  });

  for (const actor of [undefined, 'C', 'W', 'A'] as const) {
    it('VISUAL-U0-HEADER shows active links and account controls for ' + (actor ?? 'visitor'), async () => {
      const page = await openAccountApp(actor ? destinations[actor] : '/main', actor);
      const logo = brand(page.header);
      if (window.innerWidth <= 768) {
        await page.click(/menu|navigation/i, page.header);
        const navigation = document.querySelector<HTMLElement>('nav, [role="navigation"]');
        if (!navigation) throw new Error('Missing mobile navigation');
        const rect = navigation.getBoundingClientRect();
        expect(rect.width).toBeGreaterThanOrEqual(document.documentElement.clientWidth - 1);
        expect(rect.height).toBeGreaterThanOrEqual(window.innerHeight - 1);
      }
      if (actor) page.expectRoleHeader(actor);
      else page.expectVisitorHeader();
      const nav = active(page.header, actor === 'W' ? /^Reservations$/i :
        actor === 'A' ? /^Reports$/i : /^Main page$/i);
      if (window.innerWidth > 768) {
        const controls = action(page.header, actor ? /account|profile|casey|will|alex|user menu/i : /^Sign In$/i);
        expect(logo.getBoundingClientRect().right).toBeLessThanOrEqual(nav.getBoundingClientRect().left);
        expect(nav.getBoundingClientRect().right).toBeLessThanOrEqual(controls.getBoundingClientRect().left);
      }
    });
  }
});
