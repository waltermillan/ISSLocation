import { Position } from './iss.models';
import { toLines } from './track';

const at = (seconds: number, longitude: number): Position => ({
  latitude: 10,
  longitude,
  recordedAt: new Date(seconds * 1000).toISOString(),
});

describe('toLines', () => {
  it('returns nothing for an empty track', () => {
    expect(toLines([])).toEqual([]);
  });

  it('keeps a continuous track in one line, from oldest to newest', () => {
    expect(toLines([at(0, 10), at(10, 11)])).toEqual([
      [
        [10, 10],
        [10, 11],
      ],
    ]);
  });

  it('does not jump when crossing the 180° meridian', () => {
    expect(toLines([at(0, 179), at(10, -179)], 179)).toEqual([
      [
        [10, 179],
        [10, 181],
      ],
    ]);
  });

  it('stays on the same copy of the world after several turns', () => {
    expect(toLines([at(0, 10), at(10, 11)], 730)).toEqual([
      [
        [10, 730],
        [10, 731],
      ],
    ]);
  });

  it('starts a new line after a time gap', () => {
    expect(toLines([at(0, 10), at(121, 20)])).toEqual([[[10, 10]], [[10, 20]]]);
  });
});
