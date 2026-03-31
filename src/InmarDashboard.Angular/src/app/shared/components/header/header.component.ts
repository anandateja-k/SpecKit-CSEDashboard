import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AuthService } from '@core/services/auth.service';

@Component({
  selector: 'app-header',
  standalone: true,
  imports: [CommonModule],
  template: `
    <header class="header">
      <div class="header-left">
        <h2 class="header-title">InmarCSE-Dashboard</h2>
        <span class="header-env-badge">DEVELOPMENT</span>
      </div>

      <div class="header-right">
        <!-- Search -->
        <div class="header-search">
          <span class="material-icons-outlined">search</span>
          <input type="text" placeholder="Search clusters, deployments, services..." />
        </div>

        <!-- Notifications -->
        <button class="header-icon-btn" title="Notifications">
          <span class="material-icons-outlined">notifications</span>
          <span class="notification-dot"></span>
        </button>

        <!-- Refresh -->
        <button class="header-icon-btn" title="Refresh Data">
          <span class="material-icons-outlined">refresh</span>
        </button>

        <!-- User Avatar -->
        <div class="header-user" (click)="toggleUserMenu()">
          <div class="user-avatar">
            {{ authService.userInitials }}
          </div>
          <div class="user-info">
            <span class="user-name">{{ authService.userName }}</span>
            <span class="user-role">Team Member</span>
          </div>
          <div class="user-menu" *ngIf="showUserMenu">
            <button class="menu-item" (click)="authService.logout()">
              <span class="material-icons-outlined">logout</span>
              Sign Out
            </button>
          </div>
        </div>
      </div>
    </header>
  `,
  styleUrl: './header.component.scss'
})
export class HeaderComponent {
  showUserMenu = false;

  constructor(public authService: AuthService) {}

  toggleUserMenu(): void {
    this.showUserMenu = !this.showUserMenu;
  }
}
