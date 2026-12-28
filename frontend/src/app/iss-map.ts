import {
  afterNextRender,
  Component,
  DestroyRef,
  effect,
  ElementRef,
  inject,
  input,
  signal,
  viewChild,
} from '@angular/core';
import * as L from 'leaflet';
import { MapConfig, Position } from './iss.models';
import { toLines } from './track';

const OSM_CREDIT =
  '© <a href="https://www.openstreetmap.org/copyright" target="_blank" rel="noopener">OpenStreetMap</a> contributors';
const GEOAPIFY_CREDIT =
  'Powered by <a href="https://www.geoapify.com/" target="_blank" rel="noopener">Geoapify</a> | ' +
  '© <a href="https://openmaptiles.org/" target="_blank" rel="noopener">OpenMapTiles</a> ' +
  OSM_CREDIT;

const ISS_ICON = `
  <svg viewBox="0 0 48 32" aria-hidden="true">
    <path d="M9 16h30" stroke="#fff" stroke-width="3"/>
    <path d="M3 3h5v26H3zM11 3h5v26h-5zM32 3h5v26h-5zM40 3h5v26h-5z" fill="#f5a524" stroke="#fff"/>
    <rect x="19" y="10" width="10" height="12" rx="2" fill="#fff"/>
  </svg>`;

@Component({
  selector: 'app-iss-map',
  template:
    '<div #container class="map" role="application" aria-label="Map with the ISS position"></div>',
  styles: ':host, .map { display: block; height: 100%; }',
})
export class IssMap {
  readonly track = input.required<Position[]>();
  readonly config = input.required<MapConfig>();
  readonly follow = input(true);
  readonly showPath = input(true);

  private readonly container = viewChild.required<ElementRef<HTMLElement>>('container');
  private readonly map = signal<L.Map | null>(null);

  private readonly path = L.polyline([], { color: '#d6336c', weight: 3 });
  private readonly marker = L.marker([0, 0], {
    icon: L.divIcon({ className: 'iss-icon', html: ISS_ICON, iconSize: [48, 32] }),
    alt: 'ISS',
    keyboard: false,
  });

  constructor() {
    afterNextRender(() => {
      const map = L.map(this.container().nativeElement, { minZoom: 2 }).setView([0, 0], 3);
      this.createTiles(this.config().geoapifyApiKey).addTo(map);
      this.map.set(map);
    });

    effect(() => {
      const map = this.map();
      const lines = toLines(this.track(), this.marker.getLatLng().lng);
      const current = lines.at(-1)?.at(-1);
      if (!map || !current) return;

      this.marker.setLatLng(current).addTo(map);
      this.path.setLatLngs(this.showPath() ? lines : []).addTo(map);
      if (this.follow()) map.panTo(this.marker.getLatLng());
    });

    inject(DestroyRef).onDestroy(() => this.map()?.remove());
  }

  /** Without a Geoapify key, OpenStreetMap is used so that the project still works. */
  private createTiles(apiKey: string | null): L.TileLayer {
    return apiKey
      ? L.tileLayer(
          'https://maps.geoapify.com/v1/tile/osm-bright/{z}/{x}/{y}{r}.png?apiKey={apiKey}',
          {
            apiKey,
            maxZoom: 20,
            attribution: GEOAPIFY_CREDIT,
          } as L.TileLayerOptions,
        )
      : L.tileLayer('https://tile.openstreetmap.org/{z}/{x}/{y}.png', {
          maxZoom: 19,
          attribution: OSM_CREDIT,
        });
  }
}
