import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'countryCode',
  standalone: true
})
export class CountryCodePipe implements PipeTransform {
  transform(value: string | null | undefined): string {
    return (value ?? '').toUpperCase();
  }
}
