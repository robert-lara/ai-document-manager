export interface PagedList<T> {
  items: T[];
  totalCount: number;
  nextCursor: string | null;
  previousCursor: string | null;
}
