import { TestRequest } from '@angular/common/http/testing';
import {
  AccountPage, action, disabled, expectContext, expectStored, nameOf, openAccountApp,
  saveContext, stage, visible, visibleDialog,
} from '../../core/account-fixture.spec';

// Public HTTP fixtures. The list spells Fats differently from the detail object.
const green = 'data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAIAAACQd1PeAAAAD0lEQVR4AQEEAPv/AAD/AAICAQBBFd1CAAAAAElFTkSuQmCC';
function dish(id: string, name: string, dishType: string, price: number, state = 'Available') {
  return {
    id, name, description: name, dishType, price, weight: '100 g', calories: '100',
    proteins: '0', Fats: '0', carbohydrates: '0', vitamins: '0', imageUrl: green + '#' + id, state,
  };
}
const salad = dish('salad', 'Spring Salad', 'Appetizer', 12);
const bowl = dish('bowl', 'Grain Bowl', 'Main course', 15);
const platter = dish('platter', 'Roast Platter', 'Main course', 25);
const ice = dish('ice', 'Fruit Ice', 'Dessert', 5, 'Out of stock');
const menu = [salad, bowl, platter, ice];
const { Fats, ...card } = salad;
const detail = {
  ...card, description: 'Tender greens', calories: '321', proteins: '14', fats: '7',
  carbohydrates: '22', vitamins: 'B12',
};
const hall = {
  id: 'L', address: 'Test Hall', description: 'Test Hall', averageOccupancy: '0%',
  totalCapacity: 3, rating: 0, imageUrl: green + '#L',
};
const annex = { ...hall, id: 'M', address: 'Test Annex', description: 'Test Annex', totalCapacity: 1, imageUrl: green + '#M' };
const locations = [hall, annex];
const filtered = '/menu?category=MainCourse&sort=PriceAscending';
const popular = '/dishes/popular';
const none = /no\b.{0,30}(?:dishes|locations|specialties|results|matches)|nothing|empty|no matching/i;
const failed = /error|failed|unable|could(?:n['’]t| not)|went wrong|try again|cannot load/i;
const missing = /not found|does(?:n['’]t| not) exist|could(?:n['’]t| not) find|no longer|missing/i;
const retry = /retry|try again/i;
const ascending = /low.*high|price.*asc|cheapest|lowest price/i;
const descending = /high.*low|price.*desc|expensive|highest price/i;
const most = /most popular|popular.*desc|popular.*high.*low/i;
const least = /least popular|popular.*asc|popular.*low.*high/i;

describe('Public discovery', () => {
  let page: AccountPage;
  const main = () => page.root.querySelector<HTMLElement>('main, [role="main"]')!;
  const text = (scope = main()) => scope.innerText.replace(/\s+/g, ' ').trim();

  async function open(path: string, account = false, reload = false) {
    page = await openAccountApp('', account ? 'C' : undefined, account ? saveContext : undefined, reload);
    page.controlDiscovery = true;
    await page.navigate(path);
  }

  // Match exact fields without imposing an order on the query string.
  function get(path: string, params: Record<string, string> = {}) {
    const read = page.http.expectOne(req => {
      const url = new URL(req.urlWithParams, document.baseURI);
      return req.method === 'GET' && url.origin + url.pathname === stage + path &&
        url.searchParams.size === Object.keys(params).length &&
        Object.entries(params).every(([key, value]) => url.searchParams.get(key) === value);
    }, 'anonymous GET ' + path + ' ' + JSON.stringify(params));
    expect(read.request.headers.has('Authorization')).toBeFalse();
    expect(read.request.body).toBeNull();
    return read;
  }

  function browse(dishType?: string, sortBy = 'PopularityDescending') {
    return get('/dishes', dishType ? { dishType, sortBy } : { sortBy });
  }

  async function failRead(read: TestRequest, status = 500) {
    read.flush({ error: 'Fixture response' }, { status, statusText: 'Fixture response' });
    await page.render();
  }

  function link(label: RegExp, target: string) {
    const item = action(main(), label);
    expect(item.getAttribute('href')).toBe(target);
  }

  function ordered(rows: typeof menu) {
    const content = text();
    let last = -1;
    for (const { name, price, weight, imageUrl } of rows) {
      const current = content.indexOf(name);
      expect(current).withContext(name).toBeGreaterThan(last);
      last = current;
      const item = action(main(), new RegExp(name, 'i'));
      const label = text(item);
      expect(label).toContain('$' + price.toFixed(2));
      expect(label).toContain(weight);
      expect(item.querySelector('img')?.getAttribute('src')).toBe(imageUrl);
    }
  }

  function locationCards(rows: typeof locations) {
    for (const row of rows) {
      const item = action(main(), new RegExp(row.address, 'i'));
      expect(text(item)).toContain(row.averageOccupancy);
      expect(text(item)).toMatch(new RegExp('\\b' + row.totalCapacity + '\\b'));
      expect(item.querySelector('img')?.getAttribute('src')).toBe(row.imageUrl);
    }
  }

  async function home() {
    await open('/main');
    get(popular).flush(menu);
    get('/locations').flush(locations);
    await page.render();
  }

  it('CATALOG-M3E-U2-HOME', async () => {
    await home();
    expect(text()).toContain('Green by nature, Georgian by heart.');
    expect(text()).toContain('SEASONAL BOWLS • VEGAN FRIENDLY • TBILISI');
    link(/^Book a Table$/i, '/tables');
    link(/^View Menu$/i, '/menu');
  });

  it('CATALOG-M3E-U2-POPULAR', async () => {
    await open('/main');
    const order = [platter, ice, salad, bowl];
    get(popular).flush([...order, dish('extra', 'Extra dish', 'Appetizer', 10)]);
    get('/locations').flush(locations);
    await page.render();
    ordered(order);
    expect(text()).not.toContain('Extra dish');
  });

  it('CATALOG-M3E-U2-LOCATIONS', async () => {
    await open('/main');
    const third = { ...hall, id: 'N', address: 'North Hall', averageOccupancy: '65%' };
    get('/locations').flush([...locations, third, { ...hall, id: 'Q', address: 'South Hall' }]);
    get(popular).flush(menu);
    await page.render();
    locationCards([...locations, third]);
    expect(text()).not.toContain('South Hall');
  });

  it('CATALOG-M3E-U2-VISUAL', async () => {
    await open('/main');
    const dishes = [
      ['Spring Salad', 'spring-salad', 12, 430],
      ['Avocado Pine Nut Bowl', 'avocado-pine-nut-bowl', 14.5, 380],
      ['Fresh Strawberry Mint Salad', 'fresh-strawberry-mint-salad', 11, 350],
      ['Roasted Sweet Potato & Lentil Salad', 'roasted-sweet-potato-and-lentil-salad', 13, 400],
    ] as const;
    const plates = dishes.map(([name, id, price, grams]) => ({
      ...dish(id, name, 'Appetizer', price), imageUrl: '/assets/img/dishes/' + id + '.jpg', weight: grams + ' g',
    }));
    const places = ['Rustaveli Avenue 48', 'Abashidze Street 9', 'Baratashvili Street 14'].map(address => ({
      ...hall, id: address, address, imageUrl: '/assets/img/locations/' + address.toLowerCase().replaceAll(' ', '-') + '.jpg',
    }));
    get(popular).flush(plates);
    get('/locations').flush(places);
    // Inspect the bindings before the browser can fall back on missing M3g files.
    page.fixture.detectChanges();
    ordered(plates);
    locationCards(places);
  });

  function loadingLists() {
    return Array.from(main().querySelectorAll<HTMLElement>('[role="status"], [aria-live], [role="progressbar"]'))
      .filter(el => visible(el) && !el.closest('[aria-hidden="true"], [aria-live="off"]'))
      .map(el => el.getAttribute('aria-label') || el.textContent || '')
      .filter(label => /loading/i.test(label)).join(' ');
  }

  for (const pending of [popular, '/locations']) {
    async function partial() {
      await open('/main');
      expect(loadingLists()).toMatch(/dish/i);
      expect(loadingLists()).toMatch(/location/i);
      const dishes = pending === popular;
      if (dishes) get('/locations').flush(locations);
      else get(popular).flush(menu);
      await page.render();
      expect(disabled(action(main(), dishes ? /Test Hall/ : /Spring Salad/))).toBeFalse();
      return dishes ? menu : locations;
    }

    it('VISUAL-U0-LOADING holds ' + pending, async () => {
      const rows = await partial();
      const dishes = pending === popular;
      expect(loadingLists()).toMatch(dishes ? /dish/i : /location/i);
      expect(loadingLists()).not.toMatch(dishes ? /location/i : /dish/i);
      expect(text()).not.toContain(dishes ? 'Spring Salad' : 'Test Hall');
      get(pending).flush(rows);
      await page.render();
      expect(loadingLists()).toBe('');
      ordered(menu);
      locationCards(locations);
    });

    it('CATALOG-M3E-U2-HOME-EMPTY ' + pending, async () => {
      await partial();
      get(pending).flush([]);
      await page.render();
      expect(text()).toMatch(none);
      expect(text()).not.toMatch(failed);
      action(main(), pending === popular ? /Test Hall/ : /Spring Salad/);
    });

    it('CATALOG-M3E-U2-HOME-RETRY ' + pending, async () => {
      const rows = await partial();
      await failRead(get(pending), 503);
      expect(text()).toMatch(failed);
      action(main(), pending === popular ? /Test Hall/ : /Spring Salad/);
      await page.click(retry, main());
      get(pending).flush(rows);
      await page.render();
      expect(text()).not.toMatch(failed);
      ordered(menu);
      locationCards(locations);
    });
  }

  function option(label: RegExp) {
    return Array.from(main().querySelectorAll('option')).find(item => label.test(item.label));
  }

  function selected(label: RegExp) {
    const choice = option(label);
    if (choice) expect(choice.selected).withContext(label.source).toBeTrue();
    else {
      const current = main().querySelectorAll<HTMLElement>(
        '[aria-pressed="true"], [aria-selected="true"], [aria-checked="true"], [aria-current]:not([aria-current="false"])',
      );
      expect(Array.from(current).some(el => label.test(nameOf(el)))).withContext(label.source).toBeTrue();
    }
  }

  async function choose(label: RegExp) {
    const choice = option(label);
    if (!choice) {
      await page.click(label, main());
      return;
    }
    const select = choice.closest('select')!;
    expect(visible(select)).toBeTrue();
    expect(select.disabled || choice.disabled).toBeFalse();
    select.value = choice.value;
    select.dispatchEvent(new Event('change', { bubbles: true }));
    await page.render();
  }

  function expectFiltered() {
    selected(/^Main Courses$/i);
    selected(ascending);
    expect(page.router.parseUrl(page.router.url).queryParams)
      .toEqual({ category: 'MainCourse', sort: 'PriceAscending' });
  }

  async function filteredResult() {
    browse('MainCourse', 'PriceAscending').flush([bowl, platter]);
    await page.render();
    ordered([bowl, platter]);
    expectFiltered();
  }

  it('CATALOG-M3E-U2-DIRECT', async () => {
    await open(filtered);
    await filteredResult();
  });

  it('CATALOG-M3E-U2-RELOAD reboots the router at the current URL', async () => {
    await open(filtered);
    await filteredResult();
    await open(page.router.url, false, true);
    await filteredResult();
  });

  for (const [id, path] of [
    ['CATALOG-M3E-U2-DEFAULT', '/menu'],
    ['CATALOG-M3E-U2-UNKNOWN', '/menu?category=Lunch&sort=Unknown'],
  ]) {
    it(id, async () => {
      await open(path);
      browse().flush(menu);
      await page.render();
      selected(/^All dishes$/i);
      selected(most);
      ordered(menu);
    });
  }

  it('CATALOG-M3E-U2-CATEGORY', async () => {
    await open(filtered);
    await filteredResult();
    for (const [label, category, rows] of [
      [/^Appetizers$/i, 'Appetizer', [salad]],
      [/^Desserts$/i, 'Dessert', [ice]],
      [/^All dishes$/i, undefined, [ice, salad, bowl, platter]],
      [/^Main Courses$/i, 'MainCourse', [bowl, platter]],
    ] as const) {
      await choose(label);
      browse(category, 'PriceAscending').flush([...rows]);
      await page.render();
      selected(label);
      const params = page.router.parseUrl(page.router.url).queryParamMap;
      expect(params.get('category')).toBe(category ?? null);
      expect(params.get('sort')).toBe('PriceAscending');
      ordered([...rows]);
    }
  });

  it('CATALOG-M3E-U2-SORT', async () => {
    await open(filtered);
    await filteredResult();
    for (const [label, sort, first, second] of [
      [descending, 'PriceDescending', platter, bowl],
      [most, 'PopularityDescending', bowl, platter],
      [least, 'PopularityAscending', platter, bowl],
      [ascending, 'PriceAscending', bowl, platter],
    ] as const) {
      await choose(label);
      browse('MainCourse', sort).flush([first, second]);
      await page.render();
      selected(label);
      expect(page.router.parseUrl(page.router.url).queryParams).toEqual({ category: 'MainCourse', sort });
      ordered([first, second]);
    }
  });

  it('CATALOG-M3E-U2-CONTEXT', async () => {
    const reservationLabel = 'Test Hall & Annex / T4 • 17:00';
    await open(filtered + '&preOrder=true&reservationId=R&reservationLabel=' + encodeURIComponent(reservationLabel), true);
    browse('MainCourse', 'PriceAscending').flush([bowl, platter]);
    await page.render();
    await choose(descending);
    browse('MainCourse', 'PriceDescending').flush([platter, bowl]);
    await page.render();
    expect(page.router.parseUrl(page.router.url).queryParams).toEqual({
      preOrder: 'true', reservationId: 'R', reservationLabel, category: 'MainCourse', sort: 'PriceDescending',
    });
  });

  it('VISUAL-U0-EMPTY', async () => {
    await open(filtered);
    browse('MainCourse', 'PriceAscending').flush([]);
    await page.render();
    expectFiltered();
    expect(text()).toMatch(none);
    expect(text()).not.toMatch(failed);
  });

  it('VISUAL-U0-RETRY', async () => {
    await open(filtered);
    await failRead(browse('MainCourse', 'PriceAscending'));
    expectFiltered();
    expect(text()).toMatch(failed);
    expect(text()).not.toMatch(none);
    await page.click(retry, main());
    await filteredResult();
    expect(text()).not.toMatch(failed);
  });

  it('CATALOG-M3E-U2-STATES', async () => {
    await open('/menu');
    browse().flush([salad, bowl, ice, dish('soup', 'Soup', 'Appetizer', 8, 'On stop')]);
    await page.render();
    expect(text(action(main(), /Fruit Ice/))).toContain('Out Of Stock');
    expect(text(action(main(), /Soup/))).toContain('On Stop');
    expect(text()).not.toMatch(/pre-?order|add to cart/i);
  });

  async function openSalad() {
    const trigger = action(main(), /Spring Salad/);
    trigger.focus();
    await page.click(/Spring Salad/, main());
    return trigger;
  }

  async function saladDetail() {
    get('/dishes/salad').flush(detail);
    await page.render();
    const info = text(page.dialog);
    for (const value of ['Spring Salad', 'Tender greens', '$12.00', '100 g']) expect(info).toContain(value);
    for (const [label, amount] of [
      ['Calories', '321'], ['Proteins?', '14'], ['Fats?', '7'], ['Carbohydrates', '22'], ['Vitamins', 'B12'],
    ]) expect(info).toMatch(new RegExp('\\b' + label + '\\b\\W*' + amount + '(?!\\d)', 'i'));
  }

  for (const path of ['/main', '/menu']) {
    it('CATALOG-M3E-U2-DISH from ' + path, async () => {
      if (path === '/main') await home();
      else {
        await open(path);
        browse().flush(menu);
        await page.render();
      }
      const trigger = await openSalad();
      await saladDetail();
      expect(page.dialog.contains(document.activeElement)).toBeTrue();
      await page.click(/close/i, page.dialog);
      expect(visibleDialog()).toBeUndefined();
      expect(document.activeElement).toBe(trigger);
      ordered(menu);
    });
  }

  it('CATALOG-M3E-U2-DISH-MISSING', async () => {
    await home();
    await openSalad();
    await failRead(get('/dishes/salad'), 404);
    expect(text(page.dialog)).toMatch(missing);
    await page.click(/close/i, page.dialog);
    expect(visibleDialog()).toBeUndefined();
    ordered(menu);
  });

  it('CATALOG-M3E-U2-DISH-RETRY', async () => {
    await home();
    await openSalad();
    await failRead(get('/dishes/salad'));
    expect(text(page.dialog)).toMatch(failed);
    expect(text(page.dialog)).not.toMatch(missing);
    await page.click(retry, page.dialog);
    await saladDetail();
    expect(text(page.dialog)).not.toMatch(failed);
  });

  const venue = { ...hall, description: 'Quiet garden', rating: 4.25 };
  const service = {
    reservationId: 'RF', locationId: 'L', userId: null, username: 'Anonymous User',
    comment: 'Attentive service', rating: 4, type: 0, createdAt: '2030-01-07T10:00:00Z',
  };
  const cuisine = { ...service, comment: 'Seasonal menu', rating: 5, type: 1 };
  const reviews = (items = [service], currentPage = 1, totalPages = 1) => ({ items, currentPage, totalPages });
  const next = /next/i;
  const previous = /prev|back.*page/i;

  function feedback(type = 'Service', sort = 'NewestFirst', number = 1, locationId = 'L') {
    return get('/feedback', { locationId, type, sort, page: String(number) });
  }

  async function locationDetails() {
    get('/locations/L').flush(venue);
    await page.render();
  }

  async function arrive() {
    await open('/locations/L');
    await locationDetails();
    get('/locations/L/dishes').flush(menu);
    await page.render();
  }

  async function enterHall() {
    await page.click(/Test Hall/i, main());
    expect(page.router.url).toBe('/locations/L');
    await locationDetails();
    get('/locations/L/dishes').flush(menu);
    feedback().flush(reviews());
    await page.render();
  }

  it('CATALOG-M3E-U2-PUBLIC', async () => {
    await open('/main', true);
    get(popular).flush(menu);
    get('/locations').flush(locations);
    await page.render();
    await enterHall();
    await openSalad();
    await saladDetail();
    await page.click(/close/i, page.dialog);
    await page.navigate('/menu');
    browse().flush(menu);
    await page.render();
    expectStored('C');
    expectContext();
  });

  it('CATALOG-M3E-U2-LOCATION', async () => {
    await home();
    await enterHall();
    expect(text()).toContain('Test Hall');
    expect(text()).toContain('Quiet garden');
    expect(text()).toMatch(/4\.25\s*(?:\/|out of)\s*5/i);
    expect(Array.from(main().querySelectorAll('img')).some(img => img.getAttribute('src') === hall.imageUrl)).toBeTrue();
    link(/Book a Table/i, '/tables?locationId=L');
    link(/menu/i, '/menu');
  });

  it('CATALOG-M3E-U2-LOCATION-MISSING', async () => {
    await open('/locations/missing');
    await failRead(get('/locations/missing'), 404);
    expect(text()).toMatch(missing);
    action(main(), /back|return|home|main page|locations/i);
    // Parallel sections may already have started when the missing detail arrives.
    const extra = page.http.match(req => req.method === 'GET' &&
      [stage + '/locations/missing/dishes', stage + '/feedback?locationId=missing&type=Service&sort=NewestFirst&page=1']
        .includes(req.urlWithParams));
    for (const read of extra) {
      expect(read.request.headers.has('Authorization')).toBeFalse();
      if (!read.cancelled) read.flush(read.request.url.includes('/feedback') ? reviews([], 1, 0) : []);
    }
  });

  it('CATALOG-M3E-U2-LOCATION-RETRY', async () => {
    await open('/locations/L');
    await failRead(get('/locations/L'));
    expect(text()).toMatch(failed);
    expect(text()).not.toMatch(missing);
    await page.click(retry, main());
    await locationDetails();
    get('/locations/L/dishes').flush(menu);
    feedback().flush(reviews());
    await page.render();
    expect(text()).toContain('Quiet garden');
    expect(text()).not.toMatch(failed);
  });

  it('CATALOG-M3E-U2-SPECIALTIES', async () => {
    await arrive();
    feedback().flush(reviews());
    await page.render();
    ordered(menu);
    expect(text(action(main(), /Fruit Ice/))).toContain('Out Of Stock');
    await openSalad();
    await saladDetail();
  });

  it('CATALOG-M3E-U2-SPECIALTIES-EMPTY', async () => {
    await open('/locations/M');
    get('/locations/M').flush(annex);
    await page.render();
    get('/locations/M/dishes').flush([]);
    feedback('Service', 'NewestFirst', 1, 'M').flush(reviews([], 1, 0));
    await page.render();
    expect(text()).toContain('Test Annex');
    expect(text()).toMatch(/no\b.{0,30}(?:dishes|specialties)|empty menu/i);
    expect(text()).not.toMatch(/Spring Salad|Grain Bowl|Roast Platter|Fruit Ice/);
  });

  it('CATALOG-M3E-U2-SPECIALTIES-RETRY', async () => {
    await open('/locations/L');
    await locationDetails();
    feedback().flush(reviews());
    await failRead(get('/locations/L/dishes'));
    expect(text()).toMatch(failed);
    expect(text()).toContain('Quiet garden');
    await page.click(retry, main());
    get('/locations/L/dishes').flush(menu);
    await page.render();
    ordered(menu);
    expect(text()).not.toMatch(failed);
  });

  function expectReview(review: typeof service) {
    // Exclude the venue's 4.25 / 5 and the $5.00 ice, either of which could mask a missing rating.
    const region = Array.from(main().querySelectorAll<HTMLElement>('*')).find(el =>
      visible(el) && text(el).includes(review.comment) && text(el).includes(review.username) &&
      !text(el).includes(venue.description) && !text(el).includes(ice.name));
    if (!region) throw new Error('Missing review by ' + review.username);
    const labels = Array.from(region.querySelectorAll<HTMLElement>('[aria-label], img[alt]'))
      .filter(visible).map(nameOf).join(' ');
    const score = (text(region) + ' ' + labels).replace(/(?:\/|out of)\s*5\b/gi, '');
    expect(score).toMatch(new RegExp('\\b' + review.rating + '\\b'));
    expect(text(region)).toMatch(/\b2030\b/);
  }

  it('CATALOG-M3E-U2-REVIEWS', async () => {
    await arrive();
    feedback().flush(reviews());
    await page.render();
    expectReview(service);
  });

  it('CATALOG-M3E-U2-REVIEWS-TYPE', async () => {
    await arrive();
    feedback().flush(reviews());
    await page.render();
    await choose(/cuisine/i);
    feedback('CuisineExperience').flush(reviews([cuisine]));
    await page.render();
    expectReview(cuisine);
    expect(text()).not.toContain('Attentive service');
  });

  const other = { ...cuisine, username: 'Guest', comment: 'Fresh herbs', reservationId: 'RF2' };

  async function firstOfTwo() {
    await arrive();
    feedback().flush(reviews());
    await page.render();
    await choose(/cuisine/i);
    feedback('CuisineExperience').flush(reviews([cuisine], 1, 2));
    await page.render();
    await page.click(next, main());
  }

  it('CATALOG-M3E-U2-REVIEWS-SORT', async () => {
    await firstOfTwo();
    feedback('CuisineExperience', 'NewestFirst', 2).flush(reviews([other], 2, 2));
    await page.render();
    for (const [label, sort] of [
      [/top rated|highest|rating.*(desc|high.*low)/i, 'TopRatedFirst'],
      [/low(est)? rated|lowest|rating.*(asc|low.*high)/i, 'LowRatedFirst'],
      [/oldest|date.*asc/i, 'OldestFirst'],
      [/newest|most recent|date.*desc/i, 'NewestFirst'],
    ] as const) {
      await choose(label);
      feedback('CuisineExperience', sort).flush(reviews([cuisine], 1, 2));
      await page.render();
      expect(text()).toContain('Seasonal menu');
      expect(text()).not.toContain('Fresh herbs');
    }
  });

  function expectBlocked(label: RegExp) {
    const buttons = Array.from(main().querySelectorAll<HTMLElement>('button, a[href], [role="button"]'));
    expect(buttons.some(el => visible(el) && label.test(nameOf(el)) && !disabled(el))).toBeFalse();
  }

  it('CATALOG-M3E-U2-REVIEWS-PAGE', async () => {
    await firstOfTwo();
    feedback('CuisineExperience', 'NewestFirst', 2).flush(reviews([other], 2, 2));
    await page.render();
    expect(text()).toContain('Fresh herbs');
    expect(text()).not.toContain('Seasonal menu');
    expectBlocked(next);
    await page.click(previous, main());
    feedback('CuisineExperience').flush(reviews([cuisine], 1, 2));
    await page.render();
    expect(text()).toContain('Seasonal menu');
    expect(text()).not.toContain('Fresh herbs');
    expectBlocked(previous);
  });

  it('CATALOG-M3E-U2-REVIEWS-EMPTY', async () => {
    await arrive();
    feedback().flush(reviews([], 1, 0));
    await page.render();
    expect(text()).toMatch(/no\b.{0,30}(?:reviews|feedback)|no one has reviewed/i);
    expectBlocked(next);
  });

  it('CATALOG-M3E-U2-REVIEWS-RETRY', async () => {
    await firstOfTwo();
    await failRead(feedback('CuisineExperience', 'NewestFirst', 2));
    expect(text()).toMatch(failed);
    await page.click(retry, main());
    feedback('CuisineExperience', 'NewestFirst', 2).flush(reviews([other], 2, 2));
    await page.render();
    expect(text()).toContain('Fresh herbs');
    expect(text()).not.toMatch(failed);
  });
});

// CATALOG-M3E-U2-KEYBOARD and CATALOG-M3E-U2-LAYOUT use the production browser procedure
// in docs/design/U2-plan.md, including the native reload for CATALOG-M3E-U2-RELOAD.
