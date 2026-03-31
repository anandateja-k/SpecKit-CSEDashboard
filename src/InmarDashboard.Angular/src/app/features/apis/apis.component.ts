import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { DashboardService } from '@core/services/dashboard.service';
import { ServiceInfo, PodLogsResult } from '@core/models/dashboard.models';

@Component({
  selector: 'app-apis',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="list-page animate-in">
      <div class="page-header">
        <div class="header-left">
          <h1><span class="material-icons-outlined header-icon">api</span> APIs</h1>
          <span class="record-count">{{ filtered.length }} of {{ items.length }}</span>
        </div>
      </div>

      <!-- Filters -->
      <div class="filters-bar">
        <div class="search-box">
          <span class="material-icons-outlined">search</span>
          <input type="text" placeholder="Search by name..." [(ngModel)]="searchTerm" (input)="applyFilters()">
        </div>
        <select [(ngModel)]="clusterFilter" (change)="applyFilters()" class="filter-select">
          <option value="">All Clusters</option>
          <option *ngFor="let c of clusters" [value]="c">{{ c }}</option>
        </select>
        <select [(ngModel)]="nsFilter" (change)="applyFilters()" class="filter-select">
          <option value="">All Namespaces</option>
          <option *ngFor="let n of namespaces" [value]="n">{{ n }}</option>
        </select>
        <select [(ngModel)]="envFilter" (change)="applyFilters()" class="filter-select">
          <option value="">All Environments</option>
          <option *ngFor="let e of environments" [value]="e">{{ e }}</option>
        </select>
        <select [(ngModel)]="statusFilter" (change)="applyFilters()" class="filter-select">
          <option value="">All Status</option>
          <option value="active">Active</option>
          <option value="inactive">Inactive</option>
        </select>
      </div>

      <!-- Table -->
      <div class="table-container" *ngIf="!loading">
        <table class="data-table">
          <thead>
            <tr>
              <th class="col-expand"></th>
              <th class="col-status"></th>
              <th class="col-name" (click)="sort('name')">Name <span class="sort-icon">{{ sortIcon('name') }}</span></th>
              <th class="col-ns" (click)="sort('namespace')">Namespace <span class="sort-icon">{{ sortIcon('namespace') }}</span></th>
              <th class="col-cluster" (click)="sort('clusterName')">Cluster <span class="sort-icon">{{ sortIcon('clusterName') }}</span></th>
              <th class="col-env">Env</th>
              <th class="col-links">Swagger</th>
              <th class="col-links">Health</th>
              <th class="col-links">URL</th>
              <th class="col-actions">Actions</th>
            </tr>
          </thead>
          <tbody>
            <ng-container *ngFor="let item of paged; trackBy: trackById">
              <tr [class.expanded]="expandedId === item.id">
                <td class="col-expand">
                  <button class="expand-btn" (click)="toggleLogs(item)" [title]="expandedId === item.id ? 'Collapse' : 'View Logs'">
                    <span class="material-icons-outlined">{{ expandedId === item.id ? 'expand_less' : 'expand_more' }}</span>
                  </button>
                </td>
                <td class="col-status">
                  <span class="status-dot" [class.active]="item.isActive" [class.inactive]="!item.isActive"></span>
                </td>
                <td class="col-name">
                  <span class="name-text">{{ item.name }}</span>
                </td>
                <td class="col-ns"><span class="badge badge-ns">{{ item.namespace }}</span></td>
                <td class="col-cluster"><span class="badge badge-cluster">{{ shortCluster(item.clusterName) }}</span></td>
                <td class="col-env"><span class="badge badge-env" [attr.data-env]="item.environment">{{ item.environment }}</span></td>
                <td class="col-links">
                  <a *ngIf="item.swaggerUrl" [href]="item.swaggerUrl" target="_blank" class="url-link link-swagger" title="Open Swagger">
                    <span class="material-icons-outlined">description</span> Swagger
                  </a>
                  <span *ngIf="!item.swaggerUrl" class="no-link">—</span>
                </td>
                <td class="col-links">
                  <a *ngIf="item.healthCheckUrl" [href]="item.healthCheckUrl" target="_blank" class="url-link link-health" title="Health Check">
                    <span class="material-icons-outlined">monitor_heart</span> Health
                  </a>
                  <span *ngIf="!item.healthCheckUrl" class="no-link">—</span>
                </td>
                <td class="col-links">
                  <a *ngIf="item.url" [href]="item.url" target="_blank" class="url-link link-url" title="Open API">
                    <span class="material-icons-outlined">open_in_new</span> API
                  </a>
                  <span *ngIf="!item.url" class="no-link">—</span>
                </td>
                <td class="col-actions">
                  <div class="action-btns">
                    <button class="action-btn btn-info" title="Details" (click)="toggleDetail(item)">
                      <span class="material-icons-outlined">info</span>
                    </button>
                  </div>
                </td>
              </tr>
              <tr class="log-row" *ngIf="expandedId === item.id">
                <td [attr.colspan]="10">
                  <div class="log-panel">
                    <div class="log-header">
                      <div class="log-meta" *ngIf="logsData[item.id] as logs">
                        <span class="log-tag"><strong>Pod:</strong> {{ logs.podName }}</span>
                        <span class="log-tag"><strong>Container:</strong> {{ logs.containerName }}</span>
                        <span class="log-tag"><strong>Status:</strong> {{ logs.status }}</span>
                        <span class="log-tag" *ngIf="logs.restartCount > 0"><strong>Restarts:</strong> {{ logs.restartCount }}</span>
                      </div>
                      <button class="action-btn btn-refresh" title="Refresh Logs" (click)="fetchLogs(item, true)">
                        <span class="material-icons-outlined">refresh</span>
                      </button>
                    </div>
                    <div class="log-loading" *ngIf="logsLoading[item.id]">
                      <div class="spinner-sm"></div>
                      <span>Fetching logs...</span>
                    </div>
                    <div class="log-content" *ngIf="!logsLoading[item.id] && logsData[item.id]">
                      <div *ngFor="let line of formatLogLines(logsData[item.id].logs)" 
                           class="log-line" [ngClass]="line.level">
                        <span class="log-line-text">{{ line.text }}</span>
                      </div>
                    </div>
                  </div>
                </td>
              </tr>
            </ng-container>
          </tbody>
        </table>

        <div class="no-results" *ngIf="filtered.length === 0">
          <span class="material-icons-outlined">search_off</span>
          <p>No APIs found matching your filters</p>
        </div>
      </div>

      <!-- Pagination -->
      <div class="pagination" *ngIf="totalPages > 1">
        <button (click)="goPage(page - 1)" [disabled]="page === 1" class="page-btn">
          <span class="material-icons-outlined">chevron_left</span>
        </button>
        <span class="page-info">Page {{ page }} of {{ totalPages }}</span>
        <button (click)="goPage(page + 1)" [disabled]="page === totalPages" class="page-btn">
          <span class="material-icons-outlined">chevron_right</span>
        </button>
        <select [(ngModel)]="pageSize" (change)="applyFilters()" class="page-size-select">
          <option [ngValue]="25">25</option>
          <option [ngValue]="50">50</option>
          <option [ngValue]="100">100</option>
        </select>
      </div>

      <!-- Detail Panel -->
      <div class="detail-panel" *ngIf="selectedItem" (click)="selectedItem = null">
        <div class="detail-content" (click)="$event.stopPropagation()">
          <div class="detail-header">
            <h2>{{ selectedItem.name }}</h2>
            <button class="close-btn" (click)="selectedItem = null">
              <span class="material-icons-outlined">close</span>
            </button>
          </div>
          <div class="detail-body">
            <div class="detail-row"><label>Type</label><span>{{ selectedItem.type }}</span></div>
            <div class="detail-row"><label>Cluster</label><span>{{ selectedItem.clusterName }}</span></div>
            <div class="detail-row"><label>Namespace</label><span>{{ selectedItem.namespace }}</span></div>
            <div class="detail-row"><label>Environment</label><span>{{ selectedItem.environment }}</span></div>
            <div class="detail-row"><label>Status</label><span>{{ selectedItem.isActive ? 'Active' : 'Inactive' }}</span></div>
            <div class="detail-row"><label>Description</label><span>{{ selectedItem.description }}</span></div>
            <div class="detail-row"><label>Notes</label><span class="notes-text">{{ selectedItem.notes }}</span></div>
            <div class="detail-row"><label>Created</label><span>{{ selectedItem.createdAt | date:'medium' }}</span></div>
            <div class="detail-links" *ngIf="selectedItem.swaggerUrl || selectedItem.url || selectedItem.healthCheckUrl">
              <a *ngIf="selectedItem.swaggerUrl" [href]="selectedItem.swaggerUrl" target="_blank" class="detail-link link-swagger">
                <span class="material-icons-outlined">description</span> Swagger
              </a>
              <a *ngIf="selectedItem.url" [href]="selectedItem.url" target="_blank" class="detail-link link-url">
                <span class="material-icons-outlined">open_in_new</span> URL
              </a>
              <a *ngIf="selectedItem.healthCheckUrl" [href]="selectedItem.healthCheckUrl" target="_blank" class="detail-link link-health">
                <span class="material-icons-outlined">monitor_heart</span> Health
              </a>
            </div>
          </div>
        </div>
      </div>

      <div *ngIf="loading" class="loading-state">
        <div class="spinner"></div>
        <p>Loading APIs...</p>
      </div>
    </div>
  `,
  styleUrl: './apis.component.scss'
})
export class ApisComponent implements OnInit {
  items: ServiceInfo[] = [];
  filtered: ServiceInfo[] = [];
  paged: ServiceInfo[] = [];
  clusters: string[] = [];
  namespaces: string[] = [];
  environments: string[] = [];

  searchTerm = '';
  clusterFilter = '';
  nsFilter = '';
  envFilter = '';
  statusFilter = '';
  sortField = 'name';
  sortAsc = true;
  page = 1;
  pageSize = 50;
  totalPages = 1;
  loading = true;
  selectedItem: ServiceInfo | null = null;
  expandedId: string | null = null;
  logsData: Record<string, PodLogsResult> = {};
  logsLoading: Record<string, boolean> = {};

  constructor(private dashboardService: DashboardService) {}

  ngOnInit(): void {
    this.dashboardService.getApis().subscribe({
      next: (data) => {
        this.items = data;
        this.clusters = [...new Set(data.map(s => s.clusterName).filter(Boolean))].sort();
        this.namespaces = [...new Set(data.map(s => s.namespace).filter(Boolean))].sort();
        this.environments = [...new Set(data.map(s => s.environment).filter(Boolean))].sort();
        this.applyFilters();
        this.loading = false;
      },
      error: () => this.loading = false
    });
  }

  applyFilters(): void {
    this.filtered = this.items.filter(s => {
      const matchSearch = !this.searchTerm || s.name.toLowerCase().includes(this.searchTerm.toLowerCase());
      const matchCluster = !this.clusterFilter || s.clusterName === this.clusterFilter;
      const matchNs = !this.nsFilter || s.namespace === this.nsFilter;
      const matchEnv = !this.envFilter || s.environment === this.envFilter;
      const matchStatus = !this.statusFilter ||
        (this.statusFilter === 'active' ? s.isActive : !s.isActive);
      return matchSearch && matchCluster && matchNs && matchEnv && matchStatus;
    });
    this.sortData();
    this.page = 1;
    this.paginate();
  }

  sort(field: string): void {
    if (this.sortField === field) { this.sortAsc = !this.sortAsc; }
    else { this.sortField = field; this.sortAsc = true; }
    this.sortData();
    this.paginate();
  }

  sortIcon(field: string): string {
    if (this.sortField !== field) return '↕';
    return this.sortAsc ? '↑' : '↓';
  }

  private sortData(): void {
    const dir = this.sortAsc ? 1 : -1;
    this.filtered.sort((a: any, b: any) => {
      const va = (a[this.sortField] || '').toString().toLowerCase();
      const vb = (b[this.sortField] || '').toString().toLowerCase();
      return va < vb ? -dir : va > vb ? dir : 0;
    });
  }

  private paginate(): void {
    this.totalPages = Math.max(1, Math.ceil(this.filtered.length / this.pageSize));
    if (this.page > this.totalPages) this.page = this.totalPages;
    const start = (this.page - 1) * this.pageSize;
    this.paged = this.filtered.slice(start, start + this.pageSize);
  }

  goPage(p: number): void {
    if (p >= 1 && p <= this.totalPages) { this.page = p; this.paginate(); }
  }

  shortCluster(name: string): string {
    return name?.replace('inmar-finance-', '') || '';
  }

  viewLogs(item: ServiceInfo): void {
    const base = 'https://portal.azure.com/#view/Microsoft_OperationsManagementSuite_Workspace/Logs.ReactView';
    window.open(`${base}`, '_blank');
  }

  toggleLogs(item: ServiceInfo): void {
    if (this.expandedId === item.id) {
      this.expandedId = null;
    } else {
      this.expandedId = item.id;
      if (!this.logsData[item.id]) {
        this.fetchLogs(item);
      }
    }
  }

  fetchLogs(item: ServiceInfo, force = false): void {
    if (this.logsLoading[item.id] && !force) return;
    this.logsLoading[item.id] = true;
    this.dashboardService.getPodLogs(item.name, item.namespace, item.clusterName, 'Deployment').subscribe({
      next: (data) => {
        this.logsData[item.id] = data;
        this.logsLoading[item.id] = false;
      },
      error: () => {
        this.logsData[item.id] = { podName: '', containerName: '', logs: 'Failed to fetch logs', startTime: null, status: 'Error', restartCount: 0 };
        this.logsLoading[item.id] = false;
      }
    });
  }

  toggleDetail(item: ServiceInfo): void {
    this.selectedItem = this.selectedItem?.id === item.id ? null : item;
  }

  trackById(_: number, item: ServiceInfo): string { return item.id; }

  formatLogLines(logs: string): { text: string; level: string }[] {
    if (!logs) return [];
    return logs.split('\n').map(line => {
      const lower = line.toLowerCase();
      let level = 'log-default';
      if (/\b(error|err|fail|fatal|exception|unhandled|critical)\b/i.test(line)) level = 'log-error';
      else if (/\b(warn|warning)\b/i.test(line)) level = 'log-warn';
      else if (/\b(info|information)\b/i.test(line)) level = 'log-info';
      else if (/\b(debug|dbg|trace|verbose)\b/i.test(line)) level = 'log-debug';
      else if (/^\d{4}-\d{2}-\d{2}|^\[\d{2}:\d{2}/.test(line)) level = 'log-info';
      return { text: line, level };
    });
  }
}
