import { Injectable, computed, inject, signal } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { ActivitiesApiService } from './activities-api.service';
import { GetActivitiesItemResponse, GetActivitiesQueryParams } from '../models/activities.models';

@Injectable({ providedIn: 'root' })
export class ActivitiesStore {
  private readonly api = inject(ActivitiesApiService);

  readonly loading = signal(false);
  readonly message = signal<string | null>(null);
  readonly error = signal<string | null>(null);

  readonly items = signal<ReadonlyArray<GetActivitiesItemResponse>>([]);
  readonly pageNumber = signal(1);
  readonly pageSize = signal(10);
  readonly totalCount = signal(0);
  readonly totalPages = computed(() =>
    Math.ceil(this.totalCount() / Math.max(this.pageSize(), 1))
  );

  readonly filters = signal<GetActivitiesQueryParams>({
    pageNumber: 1,
    pageSize: 10,
    sortColumn: 'CreateDate',
    sortDirection: 'DESC'
  });

  async loadActivities(): Promise<void> {
    this.loading.set(true);
    this.error.set(null);

    try {
      const response = await firstValueFrom(this.api.getActivities(this.filters()));
      const data = response.data?.activities;

      this.items.set(data?.items ?? []);
      this.pageNumber.set(data?.pageNumber ?? 1);
      this.pageSize.set(data?.pageSize ?? 10);
      this.totalCount.set(data?.totalCount ?? 0);
      this.message.set(response.message);
    } catch (error: any) {
      this.error.set(error?.message ?? 'Error loading activities');
    } finally {
      this.loading.set(false);
    }
  }

  updateFilters(patch: Partial<GetActivitiesQueryParams>): void {
    this.filters.update(current => ({ ...current, ...patch }));
  }
}
