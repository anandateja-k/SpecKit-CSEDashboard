import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterModule } from '@angular/router';
import { DashboardService } from '@core/services/dashboard.service';
import { Cluster, Deployment } from '@core/models/dashboard.models';
import { StatCardComponent } from '@shared/components/stat-card/stat-card.component';

@Component({
  selector: 'app-cluster-detail',
  standalone: true,
  imports: [CommonModule, RouterModule, StatCardComponent],
  template: `
    <div class="cluster-detail animate-in" *ngIf="cluster">
      <div class="page-header">
        <a routerLink="/clusters" class="back-link">
          <span class="material-icons">arrow_back</span> Back to Clusters
        </a>
        <h1>{{ cluster.name }}</h1>
        <p class="page-subtitle">{{ cluster.region }} · {{ cluster.resourceGroup }} · Kubernetes v{{ cluster.kubernetesVersion }}</p>
      </div>

      <div class="stats-grid">
        <app-stat-card icon="dns" [value]="cluster.nodeCount" label="Nodes" color="plum"></app-stat-card>
        <app-stat-card icon="view_in_ar" [value]="cluster.namespaceCount" label="Namespaces" color="teal"></app-stat-card>
        <app-stat-card icon="deployed_code" [value]="cluster.deploymentCount" label="Deployments" color="sunset"></app-stat-card>
        <app-stat-card icon="inventory_2" [value]="cluster.podCount" label="Pods" color="goldenrod"></app-stat-card>
      </div>

      <div class="section">
        <h2>Deployments</h2>
        <div class="table-wrapper">
          <table class="data-table">
            <thead>
              <tr>
                <th>Name</th>
                <th>Namespace</th>
                <th>Image</th>
                <th>Replicas</th>
                <th>Status</th>
                <th>Last Updated</th>
              </tr>
            </thead>
            <tbody>
              <tr *ngFor="let dep of deployments">
                <td><strong>{{ dep.name }}</strong></td>
                <td>{{ dep.namespaceName }}</td>
                <td class="image-cell">{{ dep.image }}</td>
                <td>{{ dep.readyReplicas }}/{{ dep.replicas }}</td>
                <td>
                  <span class="status-badge" [class.running]="dep.status === 'Running'" [class.failed]="dep.status !== 'Running'">
                    {{ dep.status }}
                  </span>
                </td>
                <td>{{ dep.lastUpdatedAt | date:'short' }}</td>
              </tr>
            </tbody>
          </table>
        </div>
      </div>
    </div>
  `,
  styles: [`
    @use 'variables' as *;
    @use 'mixins' as *;

    .cluster-detail { max-width: 1400px; margin: 0 auto; }

    .back-link {
      display: inline-flex;
      align-items: center;
      gap: 4px;
      color: $burnt-apricot;
      font-size: 0.85rem;
      font-weight: 600;
      margin-bottom: 8px;
      text-decoration: none;
      &:hover { color: $firey-sunset; text-decoration: none; }
    }

    .section { margin-top: 32px; h2 { margin-bottom: 16px; } }

    .table-wrapper {
      overflow-x: auto;
      border-radius: 12px;
      box-shadow: 0 4px 12px rgba(29, 22, 85, 0.1);
    }

    .image-cell {
      max-width: 300px;
      overflow: hidden;
      text-overflow: ellipsis;
      white-space: nowrap;
      font-family: monospace;
      font-size: 0.8rem;
    }

    .status-badge {
      padding: 4px 12px;
      border-radius: 20px;
      font-size: 0.7rem;
      font-weight: 700;
      text-transform: uppercase;
      &.running { background: rgba(#2ECC71, 0.1); color: #2ECC71; }
      &.failed { background: rgba(#E74C3C, 0.1); color: #E74C3C; }
    }
  `]
})
export class ClusterDetailComponent implements OnInit {
  cluster: Cluster | null = null;
  deployments: Deployment[] = [];

  constructor(
    private route: ActivatedRoute,
    private dashboardService: DashboardService
  ) {}

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.dashboardService.getClusterById(id).subscribe(c => this.cluster = c);
      this.dashboardService.getClusterDeployments(id).subscribe(d => this.deployments = d);
    }
  }
}
