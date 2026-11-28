import { Component, output, signal } from '@angular/core';

@Component({
  selector: 'app-new-folder-form',
  template: `
    <form class="new-folder" (submit)="submit($event)">
      <label class="visually-hidden" for="new-folder-name">New folder name</label>
      <input
        id="new-folder-name"
        class="text-input"
        type="text"
        placeholder="New folder name"
        maxlength="255"
        autocomplete="off"
        [value]="name()"
        (input)="updateName($event)"
      />
      <button type="submit" class="button" [disabled]="name().trim().length === 0">Create folder</button>
    </form>
  `,
  styles: `
    .new-folder {
      display: flex;
      gap: 0.5rem;
    }

    .new-folder .text-input {
      min-width: 0;
    }

    .new-folder .button {
      white-space: nowrap;
    }
  `,
})
export class NewFolderFormComponent {
  readonly created = output<string>();

  protected readonly name = signal('');

  protected updateName(event: Event): void {
    this.name.set((event.target as HTMLInputElement).value);
  }

  protected submit(event: Event): void {
    event.preventDefault();
    const folderName = this.name().trim();

    if (folderName.length === 0) {
      return;
    }

    this.created.emit(folderName);
    this.name.set('');
  }
}
