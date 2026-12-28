import { DatePipe, DecimalPipe } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { IssMap } from './iss-map';
import { IssService } from './iss.service';

@Component({
  selector: 'app-root',
  imports: [DatePipe, DecimalPipe, IssMap],
  templateUrl: './app.html',
  styleUrl: './app.css',
})
export class App {
  private readonly issService = inject(IssService);

  /** undefined: loading. null: our API is not reachable. */
  protected readonly snapshot = toSignal(this.issService.watch());
  protected readonly mapConfig = toSignal(this.issService.mapConfig());
  protected readonly follow = signal(true);
  protected readonly showPath = signal(true);

  protected readonly track = computed(() => this.snapshot()?.track ?? []);
  protected readonly position = computed(() => this.track().at(-1));

  protected readonly state = computed(() => {
    const snapshot = this.snapshot();
    if (snapshot === undefined) return { live: false, text: 'Loading…' };
    if (snapshot === null) return { live: false, text: 'The server is not responding. Retrying…' };
    if (snapshot.status.isLive) return { live: true, text: 'Live' };
    if (!this.position()) return { live: false, text: 'No recent position yet. Waiting for data…' };
    return { live: false, text: 'Showing the last known position' };
  });
}
