import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { ResponseBase } from '../../../core/models/response-base.model';
import { API_CONFIG } from '../../../core/config/api.config';
import {
  CreateUserRequest,
  CreateUserResponse,
  DeleteUserResponse,
  GetUserByIdResponse,
  GetUsersQueryParams,
  GetUsersResponse,
  UpdateUserRequest,
  UpdateUserResponse
} from '../models/users.models';
import { buildHttpParams } from '../../../core/utils/http-params.util';

@Injectable({ providedIn: 'root' })
export class UsersApiService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${API_CONFIG.baseUrl}/Users`;

  getUsers(params: GetUsersQueryParams) {
    return this.http.get<ResponseBase<GetUsersResponse>>(this.baseUrl, {
      params: buildHttpParams(params as Record<string, unknown>)
    });
  }

  getUserById(id: number) {
    return this.http.get<ResponseBase<GetUserByIdResponse>>(`${this.baseUrl}/${id}`);
  }

  createUser(payload: CreateUserRequest) {
    return this.http.post<ResponseBase<CreateUserResponse>>(this.baseUrl, payload);
  }

  updateUser(payload: UpdateUserRequest) {
    return this.http.put<ResponseBase<UpdateUserResponse>>(`${this.baseUrl}/${payload.id}`, payload);
  }

  deleteUser(id: number) {
    return this.http.delete<ResponseBase<DeleteUserResponse>>(`${this.baseUrl}/${id}`);
  }
}
