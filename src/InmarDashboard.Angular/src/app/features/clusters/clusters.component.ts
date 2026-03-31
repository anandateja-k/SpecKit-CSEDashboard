import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { DashboardService } from '@core/services/dashboard.service';
import { Cluster } from '@core/models/dashboard.models';

@Component({
  selector: 'app-clusters',
  standalone: true,
  imports: [CommonModule, RouterModule],
  template: `
    <div class="clusters-page animate-in">
      <div class="page-header">
        <h1>AKS Clusters</h1>
        <p class="page-subtitle">All Azure Kubernetes Service clusters across subscriptions</p>
      </div>

      <div class="clusters-list" *ngIf="!loading">
        <div class="cluster-row" *ngFor="let cluster of clusters" [routerLink]="['/clusters', cluster.id]">
          <div class="cluster-row__main">
            <div class="cluster-icon">
              <span class="material-icons-outlined">cloud</span>
            </div>
            <div class="cluster-details">
              <h3>{{ cluster.name }}</h3>
              <div class="cluster-meta">
                <span class="meta-item">
                  <span class="material-icons" style="font-size: 14px;">location_on</span>
                  {{ cluster.region }}
                </span>
                <span class="meta-item">
                  <span class="material-icons" style="font-size: 14px;">folder</span>
                  {{ cluster.resourceGroup }}
                </span>
                <span class="meta-item">
                  <span class="material-icons-outlined" style="font-size: 14px;">sailing</span>
                  v{{ cluster.kubernetesVersion }}
                </span>
              </div>
            </div>
          </div>

          <div class="cluster-row__stats">
            <div class="mini-stat">
              <span class="mini-stat__val">{{ cluster.nodeCount }}</span>
              <span class="mini-stat__label">Nodes</span>
            </div>
            <div class="mini-stat">
              <span class="mini-stat__val">{{ cluster.namespaceCount }}</span>
              <span class="mini-stat__label">Namespaces</span>
            </div>
            <div class="mini-stat">
              <span class="mini-stat__val">{{ cluster.deploymentCount }}</span>
              <span class="mini-stat__label">Deployments</span>
            </div>
            <div class="mini-stat">
              <span class="mini-stat__val">{{ cluster.podCount }}</span>
              <span class="mini-stat__label">Pods</span>
            </div>
          </div>

          <div class="cluster-row__status">
            <span class="status-badge" [class.running]="cluster.status === 'Running'">
              <span class="status-dot"></span>
              {{ cluster.status }}
            </span>
          </div>

          <div class="cluster-row__action">
            <span class="material-icons">chevron_right</span>
          </div>
        </div>
      </div>

      <div *ngIf="loading" class="loading-placeholder">
        <div class="skeleton" style="height: 100px; margin-bottom: 16px;" *ngFor="let i of [1,2,3]"></div>
      </div>
    </div>
  `,
  styleUrl: './clusters.component.scss'
})
export class ClustersComponent implements OnInit {
  clusters: Cluster[] = [];
  loading = true;

  constructor(private dashboardService: DashboardService) {}

  ngOnInit(): void {
    this.dashboardService.getClusters().subscribe({
      next: (data) => {
        this.clusters = data;
        this.loading = false;
      },
      error: () => this.loading = false
    });
  }
}
