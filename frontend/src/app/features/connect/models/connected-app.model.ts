export interface ConnectedApp {
  readonly id: string;
  readonly appName: string;
  readonly scopes: readonly string[];
  readonly connectedAtUtc: string | null;
}
