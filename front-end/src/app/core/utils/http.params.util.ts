import { HttpParams } from '@angular/common/http';

export function buildHttpParams(source: Record<string, unknown>): HttpParams {
  let params = new HttpParams();

  Object.entries(source).forEach(([key, value]) => {
    if (value !== null && value !== undefined && value !== '') {
      params = params.set(key, String(value));
    }
  });

  return params;
}
