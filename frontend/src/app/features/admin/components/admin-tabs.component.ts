import { Component } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';

@Component({
  selector: 'app-admin-tabs',
  imports: [RouterLink, RouterLinkActive],
  template: `
    <nav class="tabs" aria-label="Admin sections">
      <a routerLink="/admin/users" routerLinkActive="is-active">People</a>
      <a routerLink="/admin/documents" routerLinkActive="is-active">All documents</a>
      <a routerLink="/admin/activity" routerLinkActive="is-active">Activity</a>
    </nav>
  `,
  styles: `
    .tabs {
      display: flex;
      gap: 0.4rem;
    }

    .tabs a {
      padding: 0.4rem 1rem;
      border-radius: 999px;
      color: var(--text-muted);
      font-weight: 550;
      text-decoration: none;
    }

    .tabs a:hover {
      background: var(--surface-hover);
    }

    .tabs a.is-active {
      background: var(--accent-soft);
      color: var(--accent);
    }
  `,
})
export class AdminTabsComponent {}
