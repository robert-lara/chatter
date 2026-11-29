import { Component, inject } from '@angular/core';
import { Router, RouterLink, RouterLinkActive } from '@angular/router';
import { AuthService } from '../services/auth.service';

@Component({
  selector: 'app-main-nav',
  imports: [RouterLink, RouterLinkActive],
  template: `
    <header class="bar">
      <div class="inner">
        <a class="brand" routerLink="/chats">Chatter</a>
        @if (authService.user(); as user) {
          <nav aria-label="Main">
            <a routerLink="/chats" routerLinkActive="active">Chats</a>
            @if (authService.isAdmin()) {
              <a routerLink="/users" routerLinkActive="active">Users</a>
            }
          </nav>
          <span class="spacer"></span>
          <a class="email" routerLink="/account" routerLinkActive="active">{{ user.email }}</a>
          <button type="button" class="sign-out" (click)="signOut()">Sign out</button>
        }
      </div>
    </header>
  `,
  styles: `
    .bar {
      position: sticky;
      top: 0;
      z-index: 10;
      background: var(--surface);
      border-bottom: 1px solid var(--border);
    }

    .inner {
      display: flex;
      align-items: center;
      gap: 2rem;
      max-width: 72rem;
      margin: 0 auto;
      padding: 0 1.25rem;
      height: 3.5rem;
    }

    .brand {
      font-size: 1.1rem;
      font-weight: 750;
      letter-spacing: -0.01em;
      color: var(--text);
    }

    .brand:hover {
      text-decoration: none;
    }

    .spacer {
      flex: 1;
    }

    .email {
      color: var(--text-muted);
      font-size: 0.9rem;
    }

    .sign-out {
      padding: 0.35rem 0.8rem;
    }

    nav {
      display: flex;
      gap: 0.25rem;
    }

    nav a {
      padding: 0.4rem 0.8rem;
      border-radius: 8px;
      color: var(--text-muted);
      font-weight: 550;
    }

    nav a:hover {
      background: #f2f4f7;
      color: var(--text);
      text-decoration: none;
    }

    nav a.active {
      background: var(--primary-soft);
      color: var(--primary);
    }
  `,
})
export class MainNavComponent {
  protected readonly authService = inject(AuthService);
  private readonly router = inject(Router);

  protected signOut(): void {
    this.authService.logout().subscribe(() => void this.router.navigate(['/login']));
  }
}
