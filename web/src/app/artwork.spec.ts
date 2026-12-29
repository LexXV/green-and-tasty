import {
  AccountPage, action, expectStored, field, nameOf, openAccountApp, profiles, tokens, visible,
} from './core/account-fixture.spec';

// Inject errors synchronously, before native image events. Production Chrome checks
// the actual bytes, request counts, font faces, layout and document reload.
const source = 'data:image/svg+xml,<svg xmlns="http://www.w3.org/2000/svg" width="1" height="1"/>';
const failures = ['MISSING', 'FAILED', 'STOP'] as const;

function image(scope: HTMLElement, path: string) {
  const found = Array.from(scope.querySelectorAll('img')).find(img => img.getAttribute('src') === path);
  if (!found || !visible(found)) throw new Error('Missing visible image ' + path);
  return found;
}

function fail(page: AccountPage, photo: HTMLImageElement) {
  photo.dispatchEvent(new Event('error'));
  page.fixture.detectChanges();
}

describe('M3g artwork', () => {
  for (const [id, route, cover] of [
    ['VISUAL-U0-HOME-ASSETS', '/main', 'main-page-cover.webp'],
    ['VISUAL-U0-DEEP-ASSETS', '/menu?category=MainCourse&sort=PriceAscending', 'main-page-cover.jpg'],
  ] as const) {
    it(id, async () => {
      const page = await openAccountApp(route);
      if (route !== '/main') {
        page.request('GET', '/dishes?dishType=MainCourse&sortBy=PriceAscending').flush([]);
        page.fixture.detectChanges();
      }
      const brand = action(page.header, /green & tasty/i);
      expect(brand.getAttribute('href')).toBe('/main');
      const mark = image(brand, '/assets/svg/logo_vegeterian.svg').getBoundingClientRect();
      expect([mark.width, mark.height]).toEqual([112, 38]);
      expect(image(page.root, '/assets/img/' + cover).getAttribute('alt')).toBe('');
      expect(page.router.url).toBe(route);
    });
  }

  it('VISUAL-M3G-SIGNUP', async () => {
    const page = await openAccountApp('/signup');
    expect(image(page.root, '/assets/img/vegetarian.jpg').getAttribute('alt')).toBe('');
    field(page.root, /^email( address)?$/i);
    action(page.root, /^Sign Up$/i);
  });

  for (const scenario of failures) {
    for (const [role, file, label] of [
      ['DISH', 'dish.png', /Spring Salad/],
      ['LOCATION', 'restaurant.png', /Test Hall/],
    ] as const) {
      it(`VISUAL-M3G-${role}-${scenario}`, async () => {
        const page = await openAccountApp('');
        page.controlDiscovery = true;
        await page.navigate('/main');
        const imageUrl = scenario === 'MISSING' ? null : source;
        page.request('GET', '/dishes/popular').flush(role === 'DISH' ? [{
          id: 'salad', name: 'Spring Salad', description: 'Spring Salad', dishType: 'Appetizer',
          price: 12, weight: '100 g', calories: '100', proteins: '0', Fats: '0',
          carbohydrates: '0', vitamins: '0', state: 'Available', imageUrl,
        }] : []);
        page.request('GET', '/locations').flush(role === 'LOCATION' ? [{
          id: 'L', address: 'Test Hall', description: 'Test Hall', totalCapacity: 3,
          averageOccupancy: '0%', rating: 0, imageUrl,
        }] : []);
        page.fixture.detectChanges();

        const card = () => action(page.root, label);
        if (imageUrl) fail(page, image(card(), imageUrl));
        const fallback = image(card(), '/assets/img/' + file);
        expect(fallback.getAttribute('alt')).toBe('');
        if (scenario === 'STOP') {
          fail(page, fallback);
          expect(card().querySelector('img[src]')).toBeNull();
        }
        expect(nameOf(card())).toMatch(label);
        if (role === 'DISH') expect(card().innerText).toContain('$12.00');
        expect(page.router.url).toBe('/main');
      });
    }

    it(`VISUAL-M3G-AVATAR-${scenario}`, async () => {
      const page = await openAccountApp('/profile', 'C');
      page.request('GET', '/me', null, 'Bearer ' + tokens('C').idToken).flush(profiles.C);
      page.request('GET', '/users/C/profile-image').flush(
        scenario === 'MISSING' ? 'Profile image is not uploaded so far.' : { presignedUrl: source },
      );
      page.fixture.detectChanges();

      const main = page.root.querySelector('main')!;
      if (scenario !== 'MISSING') fail(page, image(main, source));
      const fallback = image(main, '/assets/img/avatar.png');
      expect(nameOf(fallback)).toMatch(/default avatar/i);
      if (scenario === 'STOP') {
        fail(page, fallback);
        expect(main.querySelector('img[src]')).toBeNull();
        const initials = main.querySelector<HTMLElement>('[role="img"]')!;
        expect(visible(initials)).toBeTrue();
        expect(nameOf(initials)).toMatch(/default avatar/i);
        expect(initials.innerText.trim()).toBe('CS');
      }
      expect(page.router.url).toBe('/profile');
      expectStored('C');
    });
  }
});
