import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { API_BASE_URL } from './api-base-url';
import { ApiClient } from './api-client';

describe('ApiClient', () => {
  it('gets locations under the configured stage and delivers the response', () => {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        { provide: API_BASE_URL, useValue: 'https://api.invalid/develop' },
      ],
    });
    const client: ApiClient = TestBed.inject(ApiClient);
    const httpMock = TestBed.inject(HttpTestingController);
    const locations = ['Test location'];
    let received: string[] = [];

    client.get<string[]>('/locations').subscribe((body: string[]) => {
      received = body;
    });

    const request = httpMock.expectOne('https://api.invalid/develop/locations');
    expect(request.request.method).toBe('GET');
    request.flush(locations);
    expect(received).toEqual(locations);
    httpMock.verify();
  });
});
