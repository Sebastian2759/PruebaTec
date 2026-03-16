import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { throwError } from 'rxjs';

export const apiErrorInterceptor: HttpInterceptorFn = (req, next) => {
  return next(req).pipe({
    error: (error: HttpErrorResponse) => {
      console.error('HTTP Error:', error);
      return throwError(() => error);
    }
  } as any);
};
