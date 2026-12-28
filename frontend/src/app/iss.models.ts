export interface Position {
  latitude: number;
  longitude: number;
  recordedAt: string;
}

export interface Status {
  isLive: boolean;
  lastPositionAt: string | null;
  lastErrorAt: string | null;
  lastError: string | null;
}

export interface MapConfig {
  geoapifyApiKey: string | null;
}
