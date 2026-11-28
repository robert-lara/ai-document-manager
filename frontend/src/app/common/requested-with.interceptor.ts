import { HttpInterceptorFn } from '@angular/common/http';
import { environment } from '../environment/environment';

const HEADER_NAME = 'X-Requested-With';
const HEADER_VALUE = 'ai-document-manager';

export const requestedWithInterceptor: HttpInterceptorFn = (request, next) =>
  request.url.startsWith(environment.apiBaseUrl)
    ? next(request.clone({ setHeaders: { [HEADER_NAME]: HEADER_VALUE } }))
    : next(request);
