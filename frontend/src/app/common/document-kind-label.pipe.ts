import { Pipe, PipeTransform } from '@angular/core';
import { DOCUMENT_KIND_LABELS } from './document-kind-labels.constant';
import { DocumentKind } from './document-kind.enum';

@Pipe({ name: 'documentKindLabel' })
export class DocumentKindLabelPipe implements PipeTransform {
  transform(kind: DocumentKind): string {
    return DOCUMENT_KIND_LABELS[kind];
  }
}
