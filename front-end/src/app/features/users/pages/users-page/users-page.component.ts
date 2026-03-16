import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { UsersStore } from '../../data-access/users.store';
import { PaginatorComponent } from '../../../../shared/components/paginator/paginator.component';
import { ModalComponent } from '../../../../shared/components/modal/modal.component';
import { YesNoPipe } from '../../../../shared/pipes/yes-no.pipe';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';

@Component({
  selector: 'app-users-page',
  standalone: true,
  imports: [CommonModule, PaginatorComponent, ModalComponent, YesNoPipe, ReactiveFormsModule],
  templateUrl: './users-page.component.html',
  styleUrl: './users-page.component.scss'
})
export class UsersPageComponent implements OnInit {
  readonly store = inject(UsersStore);
  private readonly fb = inject(FormBuilder);

  readonly detailModalOpen = signal(false);
  readonly editModalOpen = signal(false);
  readonly deleteModalOpen = signal(false);
  readonly currentUserId = signal<number | null>(null);

  readonly createForm = this.fb.group({
    name: ['', [Validators.required, Validators.maxLength(100)]],
    lastName: ['', [Validators.required, Validators.maxLength(100)]],
    email: ['', [Validators.required, Validators.email, Validators.maxLength(255)]],
    birthDate: ['', [Validators.required]],
    phone: [''],
    countryCode: ['', [Validators.required, Validators.minLength(3), Validators.maxLength(3)]],
    wantsInformation: [false, [Validators.required]]
  });

  ngOnInit(): void {
    this.store.loadUsers();
  }

  async search(): Promise<void> {
    this.store.updateFilters({ pageNumber: 1 });
    await this.store.loadUsers();
  }

  async changePage(page: number): Promise<void> {
    this.store.updateFilters({ pageNumber: page });
    await this.store.loadUsers();
  }

  async openDetail(id: number): Promise<void> {
    this.currentUserId.set(id);
    await this.store.loadUserById(id);
    this.detailModalOpen.set(true);
  }

  async openEdit(id: number): Promise<void> {
    this.currentUserId.set(id);
    await this.store.loadUserById(id);
    const user = this.store.selectedUser();
    if (user) {
      this.createForm.patchValue({
        name: user.name,
        lastName: user.lastName,
        email: user.email,
        birthDate: user.birthDate,
        phone: user.phone ?? '',
        countryCode: user.countryCode,
        wantsInformation: user.wantsInformation
      });
      this.editModalOpen.set(true);
    }
  }

  openDelete(id: number): void {
    this.currentUserId.set(id);
    this.deleteModalOpen.set(true);
  }

  async create(): Promise<void> {
    if (this.createForm.invalid) {
      this.createForm.markAllAsTouched();
      return;
    }

    const value = this.createForm.getRawValue();
    await this.store.createUser({
      name: value.name ?? '',
      lastName: value.lastName ?? '',
      email: value.email ?? '',
      birthDate: value.birthDate ?? '',
      phone: value.phone ?? null,
      countryCode: value.countryCode ?? '',
      wantsInformation: !!value.wantsInformation
    });

    this.createForm.reset({
      name: '',
      lastName: '',
      email: '',
      birthDate: '',
      phone: '',
      countryCode: '',
      wantsInformation: false
    });
  }

  async saveEdit(): Promise<void> {
    const id = this.currentUserId();
    if (!id || this.createForm.invalid) return;

    const value = this.createForm.getRawValue();
    const ok = await this.store.updateUser({
      id,
      name: value.name ?? '',
      lastName: value.lastName ?? '',
      email: value.email ?? '',
      birthDate: value.birthDate ?? '',
      phone: value.phone ?? null,
      countryCode: value.countryCode ?? '',
      wantsInformation: !!value.wantsInformation
    });

    if (ok) this.editModalOpen.set(false);
  }

  async confirmDelete(): Promise<void> {
    const id = this.currentUserId();
    if (!id) return;

    const ok = await this.store.deleteUser(id);
    if (ok) this.deleteModalOpen.set(false);
  }
}
