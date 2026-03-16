import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { API_CONFIG } from '../../../core/config/api.config';
import { ResponseBase } from '../../../core/models/response-base.model';
import { buildHttpParams } from '../../../core/utils/http-params.util';
import { GetActivitiesQueryParams, GetActivitiesResponse } from '../models/activities.models';

@Injectable({ providedIn: 'root' })
export class ActivitiesApiService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${API_CONFIG.baseUrl}/Activities`;

  getActivities(params: GetActivitiesQueryParams) {
    return this.http.get<ResponseBase<GetActivitiesResponse>>(this.baseUrl, {
      params: buildHttpParams(params as Record<string, unknown>)
    });
  }
}
