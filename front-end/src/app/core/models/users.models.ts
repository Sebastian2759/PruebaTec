import { PagedResult } from "./paged-result.model";


export interface CreateUserRequest {
  name: string;
  lastName: string;
  email: string;
  birthDate: string;
  phone?: string | null;
  countryCode: string;
  wantsInformation: boolean;
}

export interface CreateUserResponse {
  id: number;
  name: string;
  lastName: string;
  email: string;
  birthDate: string;
  phone?: string | null;
  countryCode: string;
  wantsInformation: boolean;
  createdAt: string;
}

export interface UpdateUserRequest {
  id: number;
  name: string;
  lastName: string;
  email: string;
  birthDate: string;
  phone?: string | null;
  countryCode: string;
  wantsInformation: boolean;
}

export interface UpdateUserResponse {
  id: number;
  name: string;
  lastName: string;
  email: string;
  birthDate: string;
  phone?: string | null;
  countryCode: string;
  wantsInformation: boolean;
  updatedAt?: string | null;
}

export interface DeleteUserResponse {
  id: number;
  deleted: boolean;
}

export interface GetUserByIdResponse {
  id: number;
  name: string;
  lastName: string;
  email: string;
  birthDate: string;
  phone?: string | null;
  countryCode: string;
  wantsInformation: boolean;
  isDeleted: boolean;
  createdAt: string;
  updatedAt?: string | null;
  deletedAt?: string | null;
}

export interface GetUsersItemResponse {
  id: number;
  name: string;
  lastName: string;
  email: string;
  birthDate: string;
  phone?: string | null;
  countryCode: string;
  wantsInformation: boolean;
  isDeleted: boolean;
  createdAt: string;
}

export interface GetUsersResponse {
  users: PagedResult<GetUsersItemResponse>;
}

export interface GetUsersQueryParams {
  pageNumber: number;
  pageSize: number;
  name?: string;
  lastName?: string;
  email?: string;
  countryCode?: string;
  wantsInformation?: boolean | null;
  includeDeleted: boolean;
  sortColumn: string;
  sortDirection: string;
}
