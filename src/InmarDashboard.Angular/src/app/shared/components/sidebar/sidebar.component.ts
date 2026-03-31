import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';

@Component({
  selector: 'app-sidebar',
  standalone: true,
  imports: [CommonModule, RouterModule],
  template: `
    <aside class="sidebar" [class.collapsed]="isCollapsed">
      <!-- Logo Section -->
      <div class="sidebar-logo">
        <div class="logo-mark">
          <svg width="32" height="32" viewBox="0 0 100 100" fill="none">
            <circle cx="50" cy="50" r="45" fill="#303584"/>
            <path d="M30 65 L50 25 L70 65 L50 50 Z" fill="white" opacity="0.9"/>
            <path d="M35 60 L50 30 L65 60" stroke="white" stroke-width="3" fill="none"/>
          </svg>
        </div>
        <div class="logo-text" *ngIf="!isCollapsed">
          <span class="brand-name">INMAR</span>
          <span class="brand-sub">INTELLIGENCE</span>
        </div>
        <button class="collapse-btn" (click)="toggleCollapse()">
          <span class="material-icons">{{ isCollapsed ? 'chevron_right' : 'chevron_left' }}</span>
        </button>
      </div>

      <div class="gradient-bar"></div>

      <!-- Navigation -->
      <nav class="sidebar-nav">
        <div class="nav-section">
          <span class="nav-section-title" *ngIf="!isCollapsed">OVERVIEW</span>
          <a routerLink="/home/internal" routerLinkActive="active" class="nav-item" title="Dashboard">
            <span class="material-icons-outlined">dashboard</span>
            <span class="nav-label" *ngIf="!isCollapsed">Dashboard</span>
          </a>
        </div>

        <div class="nav-section">
          <span class="nav-section-title" *ngIf="!isCollapsed">KUBERNETES</span>
          <a routerLink="/clusters" routerLinkActive="active" class="nav-item" title="Clusters">
            <span class="material-icons-outlined">cloud</span>
            <span class="nav-label" *ngIf="!isCollapsed">Clusters</span>
          </a>
          <a routerLink="/deployments" routerLinkActive="active" class="nav-item" title="Deployments">
            <span class="material-icons-outlined">deployed_code</span>
            <span class="nav-label" *ngIf="!isCollapsed">Deployments</span>
          </a>
        </div>

        <div class="nav-section">
          <span class="nav-section-title" *ngIf="!isCollapsed">LIVE CLUSTER</span>
          <a routerLink="/live" routerLinkActive="active" class="nav-item" title="Live Data">
            <span class="material-icons-outlined">sensors</span>
            <span class="nav-label" *ngIf="!isCollapsed">Live Data</span>
          </a>
        </div>

        <div class="nav-section">
          <span class="nav-section-title" *ngIf="!isCollapsed">SERVICES</span>
          <a routerLink="/apis" routerLinkActive="active" class="nav-item" title="APIs">
            <span class="material-icons-outlined">api</span>
            <span class="nav-label" *ngIf="!isCollapsed">APIs</span>
          </a>
          <a routerLink="/cronjobs" routerLinkActive="active" class="nav-item" title="Cron Jobs">
            <span class="material-icons-outlined">schedule</span>
            <span class="nav-label" *ngIf="!isCollapsed">Cron Jobs</span>
          </a>
          <a routerLink="/webapps" routerLinkActive="active" class="nav-item" title="Web Apps">
            <span class="material-icons-outlined">web</span>
            <span class="nav-label" *ngIf="!isCollapsed">Web Apps</span>
          </a>
        </div>
      </nav>

      <!-- Footer -->
      <div class="sidebar-footer" *ngIf="!isCollapsed">
        <div class="gradient-bar"></div>
        <div class="footer-info">
          <span class="footer-text">InmarCSE-Dashboard v1.0</span>
          <span class="footer-text">© 2026 Inmar Intelligence</span>
        </div>
      </div>
    </aside>
  `,
  styleUrl: './sidebar.component.scss'
})
export class SidebarComponent {
  isCollapsed = false;

  toggleCollapse(): void {
    this.isCollapsed = !this.isCollapsed;
  }
}
