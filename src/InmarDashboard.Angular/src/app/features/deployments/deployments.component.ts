import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { DashboardService } from '@core/services/dashboard.service';
import { Deployment } from '@core/models/dashboard.models';

@Component({
  selector: 'app-deployments',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="deployments-page animate-in">
      <div class="page-header">
        <h1>Deployments</h1>
        <p class="page-subtitle">All deployments across AKS clusters</p>
      </div>

      <!-- Filters -->
      <div class="filters-bar">
        <div class="search-box">
          <span class="material-icons-outlined">search</span>
          <input type="text" placeholder="Search deployments..." [(ngModel)]="searchTerm" (input)="filterDeployments()">
        </div>
        <div class="filter-chips">
          <button class="chip" [class.active]="statusFilter === ''" (click)="setStatusFilter('')">All</button>
          <button class="chip chip--success" [class.active]="statusFilter === 'Running'" (click)="setStatusFilter('Running')">Running</button>
          <button class="chip chip--danger" [class.active]="statusFilter === 'Failed'" (click)="setStatusFilter('Failed')">Failed</button>
        </div>
      </div>

      <!-- Table -->
      <div class="table-wrapper" *ngIf="!loading">
        <table class="data-table">
          <thead>
            <tr>
              <th>Deployment</th>
              <th>Cluster</th>
              <th>Namespace</th>
              <th>Image</th>
              <th>Replicas</th>
              <th>CPU / Memory</th>
              <th>Status</th>
              <th>Last Updated</th>
            </tr>
          </thead>
          <tbody>
            <tr *ngFor="let dep of filteredDeployments; trackBy: trackById">
              <td>
                <div class="deploy-name">
                  <span class="material-icons-outlined" style="font-size: 18px; color: #303584;">deployed_code</span>
                  <strong>{{ dep.name }}</strong>
                </div>
              </td>
              <td>{{ dep.clusterName }}</td>
              <td><span class="ns-badge">{{ dep.namespaceName }}</span></td>
              <td class="image-cell" [title]="dep.image">{{ dep.image }}</td>
              <td>
                <div class="replica-bar">
                  <span class="replica-text">{{ dep.readyReplicas }}/{{ dep.replicas }}</span>
                  <div class="replica-track">
                    <div class="replica-fill" [style.width.%]="(dep.readyReplicas / dep.replicas) * 100"
                         [class.full]="dep.readyReplicas === dep.replicas"
                         [class.partial]="dep.readyReplicas < dep.replicas"></div>
                  </div>
                </div>
              </td>
              <td class="resource-cell">
                <span>{{ dep.cpuRequest }} / {{ dep.memoryRequest }}</span>
              </td>
              <td>
                <span class="status-pill" [class.running]="dep.status === 'Running' || dep.status === 'Available'" [class.failed]="dep.status !== 'Running' && dep.status !== 'Available'">
                  <span class="status-dot"></span>
                  {{ dep.status }}
                </span>
              </td>
              <td>{{ dep.lastUpdatedAt | date:'short' }}</td>
            </tr>
            <tr *ngIf="filteredDeployments.length === 0">
              <td colspan="8" class="no-data">No deployments found matching your criteria</td>
            </tr>
          </tbody>
        </table>
      </div>

      <div *ngIf="loading" class="loading-placeholder">
        <div class="skeleton" style="height: 400px;"></div>
      </div>
    </div>
  `,
  styleUrl: './deployments.component.scss'
})
export class DeploymentsComponent implements OnInit {
  deployments: Deployment[] = [];
  filteredDeployments: Deployment[] = [];
  loading = true;
  searchTerm = '';
  statusFilter = '';

  constructor(private dashboardService: DashboardService) {}

  ngOnInit(): void {
    this.dashboardService.getDeployments().subscribe({
      next: (data) => {
        this.deployments = data;
        this.filteredDeployments = data;
        this.loading = false;
      },
      error: () => this.loading = false
    });
  }

  filterDeployments(): void {
    this.filteredDeployments = this.deployments.filter(d => {
      const matchesSearch = !this.searchTerm ||
        d.name.toLowerCase().includes(this.searchTerm.toLowerCase()) ||
        d.clusterName.toLowerCase().includes(this.searchTerm.toLowerCase()) ||
        d.namespaceName.toLowerCase().includes(this.searchTerm.toLowerCase());
      const matchesStatus = !this.statusFilter ||
        (this.statusFilter === 'Running' ? (d.status === 'Running' || d.status === 'Available') : d.status !== 'Running' && d.status !== 'Available');
      return matchesSearch && matchesStatus;
    });
  }

  setStatusFilter(status: string): void {
    this.statusFilter = status;
    this.filterDeployments();
  }

  trackById(index: number, item: Deployment): string {
    return item.id;
  }
}
