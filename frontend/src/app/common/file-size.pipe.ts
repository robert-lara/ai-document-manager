import { Pipe, PipeTransform } from '@angular/core';

const UNITS = ['B', 'KB', 'MB', 'GB'];
const UNIT_STEP = 1024;

@Pipe({ name: 'fileSize' })
export class FileSizePipe implements PipeTransform {
  transform(sizeInBytes: number): string {
    let size = sizeInBytes;
    let unitIndex = 0;

    while (size >= UNIT_STEP && unitIndex < UNITS.length - 1) {
      size /= UNIT_STEP;
      unitIndex++;
    }

    const digits = unitIndex === 0 || size >= 10 ? 0 : 1;
    return `${size.toFixed(digits)} ${UNITS[unitIndex]}`;
  }
}
