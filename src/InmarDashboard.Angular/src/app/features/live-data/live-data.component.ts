import { Component, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { DashboardService } from '@core/services/dashboard.service';
import { LiveCronJob, LiveService } from '@core/models/dashboard.models';
import { Subject, forkJoin } from 'rxjs';
import { takeUntil } from 'rxjs/operators';

@Component({
  selector: 'app-live-data',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="live-page animate-in">
      <div class="page-header">
        <div class="header-content">
          <h1>
            <span class="material-icons-outlined header-icon">sensors</span>
            Live Kubernetes Data
          </h1>
          <p class="page-subtitle">Real-time CronJobs and Services from your AKS clusters</p>
        </div>
        <div class="header-actions">
          <span class="last-refresh" *ngIf="lastRefresh">
            <span class="material-icons-outlined" style="font-size: 16px">update</span>
            {{ lastRefresh | date:'HH:mm:ss' }}
          </span>
          <button class="refresh-btn" (click)="loadData()" [disabled]="loading">
            <span class="material-icons-outlined" [class.spinning]="loading">refresh</span>
            Refresh
          </button>
        </div>
      </div>

      <!-- Filters -->
      <div class="filters-bar">
        <div class="filter-group">
          <select [(ngModel)]="selectedContext" (change)="loadData()" class="filter-select">
            <option value="">All Nonprod Clusters</option>
            <option *ngFor="let ctx of contexts" [value]="ctx">{{ ctx }}</option>
          </select>
          <input type="text" placeholder="Filter by namespace..." [(ngModel)]="nsFilter"
                 (input)="applyFilters()" class="filter-input">
          <input type="text" placeholder="Search by name..." [(ngModel)]="searchTerm"
                 (input)="applyFilters()" class="filter-input">
        </div>
      </div>

      <!-- Tab Navigation -->
      <div class="tab-nav">
        <button class="tab-btn" [class.active]="activeTab === 'cronjobs'" (click)="setTab('cronjobs')">
          <span class="material-icons-outlined">schedule</span> CronJobs
          <span class="tab-count">{{ filteredCronJobs.length }}</span>
        </button>
        <button class="tab-btn" [class.active]="activeTab === 'services'" (click)="setTab('services')">
          <span class="material-icons-outlined">dns</span> Services / APIs
          <span class="tab-count">{{ filteredServices.length }}</span>
        </button>
      </div>

      <!-- CronJobs Table -->
      <div class="table-container" *ngIf="activeTab === 'cronjobs' && !loading">
        <table class="data-table" *ngIf="filteredCronJobs.length > 0">
          <thead>
            <tr>
              <th>Name</th>
              <th>Namespace</th>
              <th>Cluster</th>
              <th>Schedule</th>
              <th>Suspended</th>
              <th>Active</th>
              <th>Last Scheduled</th>
              <th>Age</th>
              <th>Images</th>
            </tr>
          </thead>
          <tbody>
            <tr *ngFor="let cj of filteredCronJobs; trackBy: trackByName">
              <td class="name-cell">
                <span class="resource-icon cronjob-icon">
                  <span class="material-icons-outlined">schedule</span>
                </span>
                {{ cj.name }}
              </td>
              <td><span class="ns-badge">{{ cj.namespace }}</span></td>
              <td class="cluster-cell">{{ cj.cluster }}</td>
              <td><code class="schedule-code">{{ cj.schedule }}</code></td>
              <td>
                <span class="status-badge" [class.suspended]="cj.isSuspended" [class.active]="!cj.isSuspended">
                  {{ cj.isSuspended ? 'Yes' : 'No' }}
                </span>
              </td>
              <td>
                <span class="active-count" [class.has-active]="cj.activeJobs > 0">{{ cj.activeJobs }}</span>
              </td>
              <td>{{ cj.lastScheduleTime ? (cj.lastScheduleTime | date:'MM/dd/yyyy HH:mm') : 'Never' }}</td>
              <td>{{ getAge(cj.createdAt) }}</td>
              <td class="image-cell">
                <span class="image-tag" *ngFor="let img of cj.images">{{ getImageShort(img) }}</span>
              </td>
            </tr>
          </tbody>
        </table>
        <div class="no-results" *ngIf="filteredCronJobs.length === 0">
          <span class="material-icons-outlined">search_off</span>
          <h3>No CronJobs found</h3>
          <p>Adjust your filters or check cluster connectivity</p>
        </div>
      </div>

      <!-- Services Table -->
      <div class="table-container" *ngIf="activeTab === 'services' && !loading">
        <table class="data-table" *ngIf="filteredServices.length > 0">
          <thead>
            <tr>
              <th>Name</th>
              <th>Namespace</th>
              <th>Cluster</th>
              <th>Type</th>
              <th>Cluster IP</th>
              <th>External IP</th>
              <th>Ports</th>
              <th>Age</th>
            </tr>
          </thead>
          <tbody>
            <tr *ngFor="let svc of filteredServices; trackBy: trackByName">
              <td class="name-cell">
                <span class="resource-icon service-icon">
                  <span class="material-icons-outlined">dns</span>
                </span>
                {{ svc.name }}
              </td>
              <td><span class="ns-badge">{{ svc.namespace }}</span></td>
              <td class="cluster-cell">{{ svc.cluster }}</td>
              <td>
                <span class="type-badge" [class]="'svc-type--' + svc.type.toLowerCase()">{{ svc.type }}</span>
              </td>
              <td><code>{{ svc.clusterIP }}</code></td>
              <td><code>{{ svc.externalIP }}</code></td>
              <td class="ports-cell">
                <span class="port-tag" *ngFor="let port of svc.ports">{{ port }}</span>
              </td>
              <td>{{ getAge(svc.createdAt) }}</td>
            </tr>
          </tbody>
        </table>
        <div class="no-results" *ngIf="filteredServices.length === 0">
          <span class="material-icons-outlined">search_off</span>
          <h3>No Services found</h3>
          <p>Adjust your filters or check cluster connectivity</p>
        </div>
      </div>

      <!-- Loading Skeleton -->
      <div *ngIf="loading" class="loading-container">
        <div class="loading-spinner">
          <span class="material-icons-outlined spinning">sync</span>
          <p>Fetching live data from clusters...</p>
        </div>
      </div>

      <!-- Error State -->
      <div *ngIf="error" class="error-banner">
        <span class="material-icons-outlined">error_outline</span>
        <span>{{ error }}</span>
      </div>
    </div>
  `,
  styleUrl: './live-data.component.scss'
})
export class LiveDataComponent implements OnInit, OnDestroy {
  contexts: string[] = [];
  cronJobs: LiveCronJob[] = [];
  services: LiveService[] = [];
  filteredCronJobs: LiveCronJob[] = [];
  filteredServices: LiveService[] = [];

  activeTab = 'cronjobs';
  selectedContext = '';
  nsFilter = '';
  searchTerm = '';
  loading = true;
  error = '';
  lastRefresh: Date | null = null;

  private destroy$ = new Subject<void>();
  private refreshInterval: ReturnType<typeof setInterval> | null = null;

  constructor(private dashboardService: DashboardService) {}

  ngOnInit(): void {
    this.dashboardService.getK8sContexts()
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (ctx) => this.contexts = ctx,
        error: () => {}
      });
    this.loadData();

    // Auto-refresh every 30 seconds
    this.refreshInterval = setInterval(() => this.loadData(), 30000);
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
    if (this.refreshInterval) clearInterval(this.refreshInterval);
  }

  loadData(): void {
    this.loading = true;
    this.error = '';
    const ctx = this.selectedContext || undefined;

    forkJoin({
      cronJobs: this.dashboardService.getLiveCronJobs(ctx),
      services: this.dashboardService.getLiveServices(ctx)
    }).pipe(takeUntil(this.destroy$))
      .subscribe({
        next: ({ cronJobs, services }) => {
          this.cronJobs = cronJobs;
          this.services = services;
          this.lastRefresh = new Date();
          this.applyFilters();
          this.loading = false;
        },
        error: (err) => {
          this.error = 'Failed to fetch live data from clusters. Check connectivity.';
          this.loading = false;
        }
      });
  }

  setTab(tab: string): void {
    this.activeTab = tab;
  }

  applyFilters(): void {
    const ns = this.nsFilter.toLowerCase();
    const search = this.searchTerm.toLowerCase();

    this.filteredCronJobs = this.cronJobs.filter(cj => {
      const matchNs = !ns || cj.namespace.toLowerCase().includes(ns);
      const matchSearch = !search || cj.name.toLowerCase().includes(search);
      return matchNs && matchSearch;
    });

    this.filteredServices = this.services.filter(svc => {
      const matchNs = !ns || svc.namespace.toLowerCase().includes(ns);
      const matchSearch = !search || svc.name.toLowerCase().includes(search);
      return matchNs && matchSearch;
    });
  }

  getAge(dateStr: string): string {
    const created = new Date(dateStr);
    const now = new Date();
    const diffMs = now.getTime() - created.getTime();
    const days = Math.floor(diffMs / (1000 * 60 * 60 * 24));
    if (days > 365) return `${Math.floor(days / 365)}y${days % 365}d`;
    if (days > 0) return `${days}d`;
    const hours = Math.floor(diffMs / (1000 * 60 * 60));
    if (hours > 0) return `${hours}h`;
    const mins = Math.floor(diffMs / (1000 * 60));
    return `${mins}m`;
  }

  getImageShort(image: string): string {
    const parts = image.split('/');
    return parts[parts.length - 1];
  }

  trackByName(index: number, item: { name: string }): string {
    return item.name;
  }
}
