import { Component, model, output, signal } from '@angular/core';
import { SUPPORTED_FILE_EXTENSIONS } from '../utils/supported-file-extensions.constant';

@Component({
  selector: 'app-upload-zone',
  template: `
    <div
      class="zone"
      [class.is-dragging]="isDragging()"
      (dragover)="onDragOver($event)"
      (dragleave)="isDragging.set(false)"
      (drop)="onDrop($event)"
    >
      <p class="zone__text">
        <strong>Drop files here</strong> or
        <button type="button" class="zone__browse" (click)="picker.click()">browse</button>
      </p>
      <p class="zone__hint">PDF, DOC, DOCX, MD, TXT, JSON and CSV up to 50 MB</p>
      <label class="zone__option">
        <input type="checkbox" [checked]="autoOrganise()" (change)="onAutoOrganiseChanged($event)" />
        Let the assistant choose the folder
      </label>
      <input
        #picker
        class="visually-hidden"
        type="file"
        multiple
        tabindex="-1"
        [accept]="supportedExtensions"
        (change)="onFilesPicked($event)"
      />
    </div>
  `,
  styles: `
    .zone {
      padding: 1rem;
      border: 2px dashed var(--border);
      border-radius: var(--radius);
      text-align: center;
      transition:
        border-color 120ms,
        background 120ms;
    }

    .zone.is-dragging {
      border-color: var(--accent);
      background: var(--accent-soft);
    }

    .zone__text {
      margin: 0;
    }

    .zone__hint {
      margin: 0.15rem 0 0;
      color: var(--text-muted);
      font-size: 0.85rem;
    }

    .zone__option {
      display: inline-flex;
      align-items: center;
      gap: 0.4rem;
      margin-top: 0.5rem;
      font-size: 0.9rem;
    }

    .zone__browse {
      padding: 0;
      border: none;
      background: none;
      color: var(--accent);
      font-weight: 600;
      text-decoration: underline;
    }
  `,
})
export class UploadZoneComponent {
  readonly filesChosen = output<File[]>();
  readonly autoOrganise = model(false);

  protected readonly supportedExtensions = SUPPORTED_FILE_EXTENSIONS;
  protected readonly isDragging = signal(false);

  protected onDragOver(event: DragEvent): void {
    if (event.dataTransfer?.types.includes('Files')) {
      event.preventDefault();
      this.isDragging.set(true);
    }
  }

  protected onDrop(event: DragEvent): void {
    event.preventDefault();
    this.isDragging.set(false);
    this.emitFiles(event.dataTransfer?.files);
  }

  protected onAutoOrganiseChanged(event: Event): void {
    this.autoOrganise.set((event.target as HTMLInputElement).checked);
  }

  protected onFilesPicked(event: Event): void {
    const input = event.target as HTMLInputElement;
    this.emitFiles(input.files);
    input.value = '';
  }

  private emitFiles(files: FileList | null | undefined): void {
    const chosen = Array.from(files ?? []);

    if (chosen.length > 0) {
      this.filesChosen.emit(chosen);
    }
  }
}
