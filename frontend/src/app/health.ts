import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable, catchError, map, of } from 'rxjs';

export type HealthState = 'checking' | 'healthy' | 'database-unavailable' | 'api-unavailable';

interface HealthResponse {
  status: string;
  database: string;
}

@Injectable({ providedIn: 'root' })
export class Health {
  private readonly http = inject(HttpClient);

  check(): Observable<HealthState> {
    return this.http.get<HealthResponse>('/api/health').pipe(
      map((): HealthState => 'healthy'),
      catchError((error: HttpErrorResponse) => of(stateFromError(error))),
    );
  }
}

function stateFromError(error: HttpErrorResponse): HealthState {
  // A 503 without this body comes from something other than our API.
  return error.status === 503 && error.error?.database === 'down'
    ? 'database-unavailable'
    : 'api-unavailable';
}
