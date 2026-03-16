import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivitiesStore } from '../../data-access/activities.store';
import { PaginatorComponent } from '../../../../shared/components/paginator/paginator.component';

@Component({
  selector: 'app-activities-page',
  standalone: true,
  imports: [CommonModule, PaginatorComponent],
  templateUrl: './activities-page.component.html',
  styleUrl: './activities-page.component.scss'
})
export class ActivitiesPageComponent implements OnInit {
  readonly store = inject(ActivitiesStore);

  ngOnInit(): void {
    this.store.loadActivities();
  }

  async search(): Promise<void> {
    this.store.updateFilters({ pageNumber: 1 });
    await this.store.loadActivities();
  }

  async changePage(page: number): Promise<void> {
    this.store.updateFilters({ pageNumber: page });
    await this.store.loadActivities();
  }
}
