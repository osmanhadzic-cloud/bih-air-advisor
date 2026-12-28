import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { App } from './app';

describe('App', () => {
  let fixture: ComponentFixture<App>;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [App],
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    http = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(App);
    fixture.detectChanges();
  });

  afterEach(() => http.verify());

  const request = () => http.expectOne('/api/health');

  const text = (selector: string) => {
    fixture.detectChanges();
    return (fixture.nativeElement as HTMLElement).querySelector(selector)?.textContent?.trim();
  };

  it('shows the app name and that it is checking', () => {
    expect(text('h1')).toBe('Zrak BiH');
    expect(text('[role=status]')).toBe('Checking…');
    request();
  });

  it('shows healthy', () => {
    request().flush({ status: 'healthy', database: 'up' });
    expect(text('[role=status]')).toBe('Healthy');
  });

  it('shows that the database is unavailable', () => {
    request().flush(
      { status: 'unhealthy', database: 'down' },
      { status: 503, statusText: 'Service Unavailable' },
    );
    expect(text('[role=status]')).toBe('Database unavailable');
  });

  it('shows that the API is unavailable when it cannot be reached', () => {
    request().error(new ProgressEvent('error'));
    expect(text('[role=status]')).toBe('API unavailable');
  });

  it('shows that the API is unavailable when a proxy returns an error', () => {
    request().flush('Bad gateway', { status: 503, statusText: 'Service Unavailable' });
    expect(text('[role=status]')).toBe('API unavailable');
  });
});
