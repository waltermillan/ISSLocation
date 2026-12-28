import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { App } from './app';

describe('App', () => {
  let http: HttpTestingController;

  beforeEach(() => {
    vi.useFakeTimers();
    TestBed.configureTestingModule({
      imports: [App],
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => vi.useRealTimers());

  function createApp() {
    const fixture = TestBed.createComponent(App);
    vi.advanceTimersByTime(0);
    return fixture;
  }

  function textOf(fixture: ReturnType<typeof createApp>): string {
    fixture.detectChanges();
    return (fixture.nativeElement as HTMLElement).textContent ?? '';
  }

  it('shows the position when the data is live', () => {
    const fixture = createApp();
    http
      .expectOne('/api/iss/track')
      .flush([{ latitude: 41.824, longitude: -138.6803, recordedAt: '2026-01-01T12:00:00Z' }]);
    http.expectOne('/api/iss/status').flush({ isLive: true });

    const text = textOf(fixture);
    expect(text).toContain('Live');
    expect(text).toContain('41.8240°');
    expect(text).toContain('-138.6803°');
  });

  it('warns when the server fails and tries again later', () => {
    const fixture = createApp();
    http.expectOne('/api/iss/track').flush('', { status: 500, statusText: 'Error' });
    http.expectOne('/api/iss/status'); // cancelled together with the failed one
    expect(textOf(fixture)).toContain('The server is not responding');

    vi.advanceTimersByTime(10_000);
    http.expectOne('/api/iss/track').flush([]);
    http.expectOne('/api/iss/status').flush({ isLive: false });
    expect(textOf(fixture)).toContain('Waiting for data');
  });
});
