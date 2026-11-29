import { AccessLevel } from '../models/access-level.enum';

const WRITE_SCOPE = 'documents.write';

export function accessLevelOf(scopes: readonly string[]): AccessLevel {
  return scopes.includes(WRITE_SCOPE) ? AccessLevel.ReadAndChange : AccessLevel.ReadOnly;
}

export function describeAccessLevel(level: AccessLevel): string {
  return level === AccessLevel.ReadAndChange ? 'Read and change your documents' : 'Read your documents';
}
