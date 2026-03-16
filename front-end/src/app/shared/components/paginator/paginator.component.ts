import { Component, EventEmitter, Input, Output, computed } from '@angular/core';

@Component({
  selector: 'app-paginator',
  standalone: true,
  templateUrl: './paginator.component.html',
  styleUrl: './paginator.component.scss'
})
export class PaginatorComponent {
  @Input() pageNumber = 1;
  @Input() pageSize = 10;
  @Input() totalCount = 0;

  @Output() pageChange = new EventEmitter<number>();

  totalPages = computed(() => Math.ceil(this.totalCount / Math.max(this.pageSize, 1)));

  previous(): void {
    if (this.pageNumber > 1) this.pageChange.emit(this.pageNumber - 1);
  }

  next(): void {
    if (this.pageNumber < this.totalPages()) this.pageChange.emit(this.pageNumber + 1);
  }
}
