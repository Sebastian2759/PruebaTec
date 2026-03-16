import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'fullName',
  standalone: true
})
export class FullNamePipe implements PipeTransform {
  transform(value: { name?: string; lastName?: string } | null): string {
    if (!value) return '';
    return `${value.name ?? ''} ${value.lastName ?? ''}`.trim();
  }
}
