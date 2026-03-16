export interface PagedResult<T> {
  items: ReadonlyArray<T>;
  pageNumber: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
}
