import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { catchError, exhaustMap, forkJoin, Observable, of, timer } from 'rxjs';
import { MapConfig, Position, Status } from './iss.models';

const REFRESH_MS = 10_000;

export interface Snapshot {
  track: Position[];
  status: Status;
}

@Injectable({ providedIn: 'root' })
export class IssService {
  private readonly http = inject(HttpClient);

  /** Emits the latest data every few seconds, or null when our API cannot be reached. */
  watch(): Observable<Snapshot | null> {
    return timer(0, REFRESH_MS).pipe(
      // exhaustMap: if one request is slow, do not start another one on top of it.
      exhaustMap(() =>
        forkJoin({
          track: this.http.get<Position[]>('/api/iss/track'),
          status: this.http.get<Status>('/api/iss/status'),
        }).pipe(catchError(() => of(null))),
      ),
    );
  }

  mapConfig(): Observable<MapConfig> {
    return this.http
      .get<MapConfig>('/api/map/config')
      .pipe(catchError(() => of({ geoapifyApiKey: null })));
  }
}
