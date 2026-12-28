import { Position } from './iss.models';

export type Point = [latitude: number, longitude: number];

const MAX_GAP_MS = 2 * 60_000;

/**
 * Converts the track into the lines to draw. A new line starts after a time gap,
 * for example because the API was stopped.
 *
 * Longitudes jump from 180 to -180 in the Pacific. Here they keep growing instead (181, 182...),
 * so that neither the line nor the map jumps to the other side of the world. The last point is
 * placed on the copy of the world closest to `nearLongitude`.
 */
export function toLines(track: Position[], nearLongitude = 0): Point[][] {
  const lines: Point[][] = [];
  let next: Position | undefined;
  let longitude = nearLongitude;

  // From the newest to the oldest, because the newest point decides where the line goes.
  for (const position of [...track].reverse()) {
    longitude = closestTo(longitude, position.longitude);
    const gap = next ? Date.parse(next.recordedAt) - Date.parse(position.recordedAt) : Infinity;

    if (gap > MAX_GAP_MS) lines.unshift([]);
    lines[0].unshift([position.latitude, longitude]);
    next = position;
  }

  return lines;
}

/** The same longitude, moved by full turns until it is as close as possible to the reference. */
function closestTo(reference: number, longitude: number): number {
  return longitude + 360 * Math.round((reference - longitude) / 360);
}
