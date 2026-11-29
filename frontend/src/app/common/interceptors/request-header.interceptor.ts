import { HttpInterceptorFn } from '@angular/common/http';

export const REQUEST_HEADER_NAME = 'X-Chatter-Request';
export const REQUEST_HEADER_VALUE = '1';

export const requestHeaderInterceptor: HttpInterceptorFn = (request, next) => {
  return next(request.clone({ setHeaders: { [REQUEST_HEADER_NAME]: REQUEST_HEADER_VALUE } }));
};
