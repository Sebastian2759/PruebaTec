import { PagedResult } from "./paged-result.model";

export interface GetActivitiesItemResponse {
  id: number;
  activityDate: string;
  userId: number;
  fullName: string;
  activityDetail: string;
}

export interface GetActivitiesResponse {
  activities: PagedResult<GetActivitiesItemResponse>;
}

export interface GetActivitiesQueryParams {
  pageNumber: number;
  pageSize: number;
  userId?: number | null;
  fullName?: string;
  activity?: string;
  dateFrom?: string | null;
  dateTo?: string | null;
  sortColumn: string;
  sortDirection: string;
}
