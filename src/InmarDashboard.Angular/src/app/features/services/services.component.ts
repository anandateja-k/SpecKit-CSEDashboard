import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { DashboardService } from '@core/services/dashboard.service';
import { ServiceInfo } from '@core/models/dashboard.models';

@Component({
  selector: 'app-services',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="services-page animate-in">
      <div class="page-header">
        <h1>APIs, CronJobs & Services</h1>
        <p class="page-subtitle">Complete listing of all registered services with Swagger links, API endpoints, and documentation</p>
      </div>

      <!-- Tab Navigation -->
      <div class="tab-nav">
        <button class="tab-btn" [class.active]="activeTab === 'all'" (click)="setTab('all')">
          <span class="material-icons-outlined">apps</span> All Services
          <span class="tab-count">{{ allServices.length }}</span>
        </button>
        <button class="tab-btn" [class.active]="activeTab === 'apis'" (click)="setTab('apis')">
          <span class="material-icons-outlined">api</span> APIs
          <span class="tab-count">{{ apis.length }}</span>
        </button>
        <button class="tab-btn" [class.active]="activeTab === 'cronjobs'" (click)="setTab('cronjobs')">
          <span class="material-icons-outlined">schedule</span> Cron Jobs
          <span class="tab-count">{{ cronJobs.length }}</span>
        </button>
        <button class="tab-btn" [class.active]="activeTab === 'webapps'" (click)="setTab('webapps')">
          <span class="material-icons-outlined">web</span> Web Apps
          <span class="tab-count">{{ webApps.length }}</span>
        </button>
        <button class="tab-btn" [class.active]="activeTab === 'functions'" (click)="setTab('functions')">
          <span class="material-icons-outlined">bolt</span> Functions
          <span class="tab-count">{{ functions.length }}</span>
        </button>
      </div>

      <!-- Filters -->
      <div class="filters-bar">
        <div class="search-box">
          <span class="material-icons-outlined">search</span>
          <input type="text" placeholder="Search services..." [(ngModel)]="searchTerm" (input)="applyFilters()">
        </div>
        <div class="filter-group">
          <select [(ngModel)]="envFilter" (change)="applyFilters()" class="filter-select">
            <option value="">All Environments</option>
            <option value="Production">Production</option>
            <option value="QA">QA</option>
            <option value="Staging">Staging</option>
            <option value="Development">Development</option>
          </select>
          <select [(ngModel)]="categoryFilter" (change)="applyFilters()" class="filter-select">
            <option value="">All Categories</option>
            <option value="Finance">Finance</option>
            <option value="Healthcare">Healthcare</option>
          </select>
        </div>
      </div>

      <!-- Services Cards Grid -->
      <div class="services-grid" *ngIf="!loading">
        <div class="service-card" *ngFor="let service of displayedServices; trackBy: trackById" [class]="'service-card--' + service.type.toLowerCase()">
          <!-- Card Header -->
          <div class="service-card__header">
            <div class="service-icon" [class]="'icon--' + service.type.toLowerCase()">
              <span class="material-icons-outlined">{{ getServiceIcon(service.type) }}</span>
            </div>
            <div class="service-title">
              <h3>{{ service.name }}</h3>
              <div class="service-badges">
                <span class="type-badge" [class]="'type--' + service.type.toLowerCase()">{{ service.type }}</span>
                <span class="env-badge" [class]="'env--' + service.environment.toLowerCase()">{{ service.environment }}</span>
                <span class="cat-badge">{{ service.category }}</span>
              </div>
            </div>
            <span class="status-indicator" [class.active]="service.isActive" [class.inactive]="!service.isActive">
              <span class="status-dot"></span>
            </span>
          </div>

          <!-- Description -->
          <p class="service-card__desc">{{ service.description }}</p>

          <!-- Links Section -->
          <div class="service-card__links">
            <a *ngIf="service.url" [href]="service.url" target="_blank" class="service-link link--primary" title="Open Application">
              <span class="material-icons-outlined">open_in_new</span> URL
            </a>
            <a *ngIf="service.swaggerUrl" [href]="service.swaggerUrl" target="_blank" class="service-link link--swagger" title="Open Swagger Documentation">
              <span class="material-icons-outlined">description</span> Swagger
            </a>
            <a *ngIf="service.healthCheckUrl" [href]="service.healthCheckUrl" target="_blank" class="service-link link--health" title="Health Check">
              <span class="material-icons-outlined">monitor_heart</span> Health
            </a>
            <a *ngIf="service.repository" [href]="service.repository" target="_blank" class="service-link link--repo" title="Source Repository">
              <span class="material-icons-outlined">code</span> Repo
            </a>
            <a *ngIf="service.azureDevOpsLink" [href]="service.azureDevOpsLink" target="_blank" class="service-link link--devops" title="Azure DevOps">
              <span class="material-icons-outlined">rocket_launch</span> DevOps
            </a>
          </div>

          <!-- Card Footer -->
          <div class="service-card__footer">
            <div class="footer-info">
              <span class="team-info">
                <span class="material-icons" style="font-size: 14px;">group</span>
                {{ service.team }}
              </span>
              <span class="contact-info" *ngIf="service.contactEmail">
                <span class="material-icons" style="font-size: 14px;">email</span>
                {{ service.contactEmail }}
              </span>
            </div>
            <span class="updated-info" *ngIf="service.notes">
              <span class="material-icons" style="font-size: 14px;">info</span>
              {{ service.notes }}
            </span>
          </div>
        </div>

        <div class="no-results" *ngIf="displayedServices.length === 0">
          <span class="material-icons-outlined">search_off</span>
          <h3>No services found</h3>
          <p>Try adjusting your search or filter criteria</p>
        </div>
      </div>

      <div *ngIf="loading" class="loading-grid">
        <div class="skeleton" style="height: 250px;" *ngFor="let i of [1,2,3,4,5,6]"></div>
      </div>
    </div>
  `,
  styleUrl: './services.component.scss'
})
export class ServicesComponent implements OnInit {
  allServices: ServiceInfo[] = [];
  apis: ServiceInfo[] = [];
  cronJobs: ServiceInfo[] = [];
  webApps: ServiceInfo[] = [];
  functions: ServiceInfo[] = [];
  displayedServices: ServiceInfo[] = [];

  activeTab = 'all';
  searchTerm = '';
  envFilter = 'Development';
  categoryFilter = '';
  loading = true;

  constructor(
    private dashboardService: DashboardService,
    private route: ActivatedRoute
  ) {}

  ngOnInit(): void {
    this.route.queryParams.subscribe(params => {
      if (params['tab']) {
        this.activeTab = params['tab'];
      }
    });

    this.dashboardService.getServices().subscribe({
      next: (data) => {
        this.allServices = data;
        this.apis = data.filter(s => s.type === 'API');
        this.cronJobs = data.filter(s => s.type === 'CronJob');
        this.webApps = data.filter(s => s.type === 'WebApp');
        this.functions = data.filter(s => s.type === 'Function');
        this.applyFilters();
        this.loading = false;
      },
      error: () => this.loading = false
    });
  }

  setTab(tab: string): void {
    this.activeTab = tab;
    this.applyFilters();
  }

  applyFilters(): void {
    let source: ServiceInfo[];
    switch (this.activeTab) {
      case 'apis': source = this.apis; break;
      case 'cronjobs': source = this.cronJobs; break;
      case 'webapps': source = this.webApps; break;
      case 'functions': source = this.functions; break;
      default: source = this.allServices;
    }

    this.displayedServices = source.filter(s => {
      const matchesSearch = !this.searchTerm ||
        s.name.toLowerCase().includes(this.searchTerm.toLowerCase()) ||
        s.description.toLowerCase().includes(this.searchTerm.toLowerCase()) ||
        s.team.toLowerCase().includes(this.searchTerm.toLowerCase());
      const matchesEnv = !this.envFilter || s.environment === this.envFilter;
      const matchesCategory = !this.categoryFilter || s.category === this.categoryFilter;
      return matchesSearch && matchesEnv && matchesCategory;
    });
  }

  getServiceIcon(type: string): string {
    switch (type) {
      case 'API': return 'api';
      case 'CronJob': return 'schedule';
      case 'WebApp': return 'web';
      case 'Function': return 'bolt';
      default: return 'apps';
    }
  }

  trackById(index: number, item: ServiceInfo): string {
    return item.id;
  }
}
