import { Injectable, computed, inject, signal } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { UsersApiService } from './users-api.service';
import {
  CreateUserRequest,
  GetUserByIdResponse,
  GetUsersItemResponse,
  GetUsersQueryParams,
  UpdateUserRequest
} from '../models/users.models';

@Injectable({ providedIn: 'root' })
export class UsersStore {
  private readonly api = inject(UsersApiService);

  readonly loading = signal(false);
  readonly message = signal<string | null>(null);
  readonly error = signal<string | null>(null);

  readonly selectedUser = signal<GetUserByIdResponse | null>(null);
  readonly items = signal<ReadonlyArray<GetUsersItemResponse>>([]);
  readonly pageNumber = signal(1);
  readonly pageSize = signal(10);
  readonly totalCount = signal(0);
  readonly totalPages = computed(() =>
    Math.ceil(this.totalCount() / Math.max(this.pageSize(), 1))
  );

  readonly filters = signal<GetUsersQueryParams>({
    pageNumber: 1,
    pageSize: 10,
    includeDeleted: false,
    sortColumn: 'CreatedAt',
    sortDirection: 'DESC'
  });

  async loadUsers(): Promise<void> {
    this.loading.set(true);
    this.error.set(null);

    try {
      const response = await firstValueFrom(this.api.getUsers(this.filters()));
      const data = response.data?.users;

      this.items.set(data?.items ?? []);
      this.pageNumber.set(data?.pageNumber ?? 1);
      this.pageSize.set(data?.pageSize ?? 10);
      this.totalCount.set(data?.totalCount ?? 0);
      this.message.set(response.message);
    } catch (error: any) {
      this.error.set(error?.message ?? 'Error loading users');
    } finally {
      this.loading.set(false);
    }
  }

  async loadUserById(id: number): Promise<void> {
    this.loading.set(true);
    this.error.set(null);

    try {
      const response = await firstValueFrom(this.api.getUserById(id));
      this.selectedUser.set(response.data);
      this.message.set(response.message);
    } catch (error: any) {
      this.error.set(error?.message ?? 'Error loading user');
    } finally {
      this.loading.set(false);
    }
  }

  async createUser(payload: CreateUserRequest): Promise<boolean> {
    this.loading.set(true);
    this.error.set(null);

    try {
      const response = await firstValueFrom(this.api.createUser(payload));
      this.message.set(response.message);
      await this.loadUsers();
      return true;
    } catch (error: any) {
      this.error.set(error?.message ?? 'Error creating user');
      return false;
    } finally {
      this.loading.set(false);
    }
  }

  async updateUser(payload: UpdateUserRequest): Promise<boolean> {
    this.loading.set(true);
    this.error.set(null);

    try {
      const response = await firstValueFrom(this.api.updateUser(payload));
      this.message.set(response.message);
      await this.loadUsers();
      return true;
    } catch (error: any) {
      this.error.set(error?.message ?? 'Error updating user');
      return false;
    } finally {
      this.loading.set(false);
    }
  }

  async deleteUser(id: number): Promise<boolean> {
    this.loading.set(true);
    this.error.set(null);

    try {
      const response = await firstValueFrom(this.api.deleteUser(id));
      this.message.set(response.message);
      await this.loadUsers();
      return true;
    } catch (error: any) {
      this.error.set(error?.message ?? 'Error deleting user');
      return false;
    } finally {
      this.loading.set(false);
    }
  }

  updateFilters(patch: Partial<GetUsersQueryParams>): void {
    this.filters.update(current => ({ ...current, ...patch }));
  }
}
