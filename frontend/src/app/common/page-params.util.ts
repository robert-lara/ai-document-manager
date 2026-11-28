import { HttpParams } from '@angular/common/http';
import { PagePosition } from './page-position.model';

export function pageParams(position: PagePosition, params = new HttpParams()): HttpParams {
  if (position.after) {
    return params.set('after', position.after);
  }

  return position.before ? params.set('before', position.before) : params;
}
