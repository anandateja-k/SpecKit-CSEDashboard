import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { DashboardService } from '@core/services/dashboard.service';
import { DashboardSummary } from '@core/models/dashboard.models';
import { StatCardComponent } from '@shared/components/stat-card/stat-card.component';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, RouterModule, StatCardComponent],
  template: `
    <div class="dashboard animate-in">
      <!-- Page Header -->
      <div class="page-header">
        <h1>Dashboard Overview</h1>
        <p class="page-subtitle">Real-time visibility into your Azure Kubernetes deployments</p>
      </div>

      <!-- Loading State -->
      <div *ngIf="loading" class="loading-grid">
        <div class="skeleton-card" *ngFor="let i of [1,2,3,4,5,6]">
          <div class="skeleton" style="width: 48px; height: 48px;"></div>
          <div>
            <div class="skeleton" style="width: 80px; height: 24px; margin-bottom: 8px;"></div>
            <div class="skeleton" style="width: 120px; height: 14px;"></div>
          </div>
        </div>
      </div>

      <!-- Stats Cards -->
      <div class="stats-grid" *ngIf="!loading && summary">
        <app-stat-card
          icon="cloud"
          [value]="summary.totalClusters"
          label="AKS Clusters"
          color="plum">
        </app-stat-card>
        <app-stat-card
          icon="view_in_ar"
          [value]="summary.totalNamespaces"
          label="Namespaces"
          color="teal">
        </app-stat-card>
        <app-stat-card
          icon="deployed_code"
          [value]="summary.totalDeployments"
          label="Deployments"
          color="sunset">
        </app-stat-card>
        <app-stat-card
          icon="inventory_2"
          [value]="summary.totalPods"
          label="Running Pods"
          color="goldenrod">
        </app-stat-card>
        <app-stat-card
          icon="check_circle"
          [value]="summary.healthyDeployments"
          label="Healthy"
          color="success">
        </app-stat-card>
        <app-stat-card
          icon="error"
          [value]="summary.unhealthyDeployments"
          label="Unhealthy"
          color="danger">
        </app-stat-card>
      </div>

      <!-- Cluster Overview Cards -->
      <div class="section" *ngIf="!loading && summary">
        <div class="section-header">
          <h2>Cluster Overview</h2>
          <a routerLink="/clusters" class="view-all-link">
            View All <span class="material-icons">arrow_forward</span>
          </a>
        </div>

        <div class="cluster-grid">
          <div class="cluster-card" *ngFor="let cluster of summary.clusters">
            <div class="cluster-card__header">
              <div class="cluster-icon">
                <span class="material-icons-outlined">cloud</span>
              </div>
              <div class="cluster-info">
                <h3>{{ cluster.name }}</h3>
                <span class="cluster-region">
                  <span class="material-icons" style="font-size: 14px;">location_on</span>
                  {{ cluster.region }}
                </span>
              </div>
              <span class="status-badge" [class.running]="cluster.status === 'Running'" [class.stopped]="cluster.status !== 'Running'">
                {{ cluster.status }}
              </span>
            </div>

            <div class="gradient-bar"></div>

            <div class="cluster-card__stats">
              <div class="cluster-stat">
                <span class="stat-num">{{ cluster.nodeCount }}</span>
                <span class="stat-label">Nodes</span>
              </div>
              <div class="cluster-stat">
                <span class="stat-num">{{ cluster.namespaceCount }}</span>
                <span class="stat-label">Namespaces</span>
              </div>
              <div class="cluster-stat">
                <span class="stat-num">{{ cluster.deploymentCount }}</span>
                <span class="stat-label">Deployments</span>
              </div>
              <div class="cluster-stat">
                <span class="stat-num">{{ cluster.podCount }}</span>
                <span class="stat-label">Pods</span>
              </div>
            </div>

            <div class="cluster-card__footer">
              <span class="k8s-version">
                <span class="material-icons-outlined" style="font-size: 14px;">sailing</span>
                Kubernetes {{ cluster.kubernetesVersion }}
              </span>
              <a [routerLink]="['/clusters', cluster.id]" class="detail-link">
                Details <span class="material-icons" style="font-size: 16px;">arrow_forward</span>
              </a>
            </div>
          </div>
        </div>
      </div>

      <!-- Environment Summary -->
      <div class="section" *ngIf="!loading && summary && summary.environmentSummaries.length > 0">
        <div class="section-header">
          <h2>Environment Summary</h2>
          <a routerLink="/services" class="view-all-link">
            View All Services <span class="material-icons">arrow_forward</span>
          </a>
        </div>

        <div class="env-grid">
          <div class="env-card" *ngFor="let env of summary.environmentSummaries">
            <div class="env-card__header">
              <span class="env-name">{{ env.environment }}</span>
              <span class="env-total">{{ env.apiCount + env.cronJobCount + env.webAppCount }} services</span>
            </div>
            <div class="env-card__bars">
              <div class="env-bar">
                <div class="bar-label">APIs</div>
                <div class="bar-track">
                  <div class="bar-fill bar-fill--plum" [style.width.%]="getBarWidth(env.apiCount, env)"></div>
                </div>
                <span class="bar-count">{{ env.apiCount }}</span>
              </div>
              <div class="env-bar">
                <div class="bar-label">CronJobs</div>
                <div class="bar-track">
                  <div class="bar-fill bar-fill--teal" [style.width.%]="getBarWidth(env.cronJobCount, env)"></div>
                </div>
                <span class="bar-count">{{ env.cronJobCount }}</span>
              </div>
              <div class="env-bar">
                <div class="bar-label">WebApps</div>
                <div class="bar-track">
                  <div class="bar-fill bar-fill--sunset" [style.width.%]="getBarWidth(env.webAppCount, env)"></div>
                </div>
                <span class="bar-count">{{ env.webAppCount }}</span>
              </div>
            </div>
            <div class="env-card__health">
              <span class="health-item healthy">
                <span class="material-icons" style="font-size: 14px;">check_circle</span>
                {{ env.healthyCount }} Healthy
              </span>
              <span class="health-item unhealthy" *ngIf="env.unhealthyCount > 0">
                <span class="material-icons" style="font-size: 14px;">error</span>
                {{ env.unhealthyCount }} Issues
              </span>
            </div>
          </div>
        </div>
      </div>

      <!-- Error State -->
      <div class="error-state" *ngIf="error">
        <span class="material-icons-outlined">error_outline</span>
        <h3>Unable to load dashboard data</h3>
        <p>{{ error }}</p>
        <button class="retry-btn" (click)="loadData()">
          <span class="material-icons">refresh</span> Retry
        </button>
      </div>
    </div>
  `,
  styleUrl: './dashboard.component.scss'
})
export class DashboardComponent implements OnInit {
  summary: DashboardSummary | null = null;
  loading = true;
  error: string | null = null;

  constructor(private dashboardService: DashboardService) {}

  ngOnInit(): void {
    this.loadData();
  }

  loadData(): void {
    this.loading = true;
    this.error = null;

    this.dashboardService.getDashboardSummary().subscribe({
      next: (data) => {
        this.summary = data;
        this.loading = false;
      },
      error: (err) => {
        this.error = 'Could not connect to the API. Make sure the backend server is running.';
        this.loading = false;
        console.error('Dashboard load error:', err);
      }
    });
  }

  getBarWidth(count: number, env: any): number {
    const total = env.apiCount + env.cronJobCount + env.webAppCount;
    return total > 0 ? (count / total) * 100 : 0;
  }
}
