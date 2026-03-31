import { Routes } from '@angular/router';
import { MsalGuard } from '@azure/msal-angular';
import { environment } from '@environments/environment';

const authGuard = environment.production ? [MsalGuard] : [];

export const routes: Routes = [
  {
    path: '',
    redirectTo: 'home',
    pathMatch: 'full'
  },
  {
    path: 'home',
    loadComponent: () => import('./features/home/home.component').then(m => m.HomeComponent),
    canActivate: authGuard,
    children: [
      {
        path: '',
        redirectTo: 'internal',
        pathMatch: 'full'
      },
      {
        path: 'internal',
        loadComponent: () => import('./features/dashboard/dashboard.component').then(m => m.DashboardComponent)
      }
    ]
  },
  {
    path: 'clusters',
    loadComponent: () => import('./features/clusters/clusters.component').then(m => m.ClustersComponent),
    canActivate: authGuard,
  },
  {
    path: 'clusters/:id',
    loadComponent: () => import('./features/cluster-detail/cluster-detail.component').then(m => m.ClusterDetailComponent),
    canActivate: authGuard,
  },
  {
    path: 'deployments',
    loadComponent: () => import('./features/deployments/deployments.component').then(m => m.DeploymentsComponent),
    canActivate: authGuard,
  },
  {
    path: 'services',
    loadComponent: () => import('./features/services/services.component').then(m => m.ServicesComponent),
    canActivate: authGuard,
  },
  {
    path: 'apis',
    loadComponent: () => import('./features/apis/apis.component').then(m => m.ApisComponent),
    canActivate: authGuard,
  },
  {
    path: 'cronjobs',
    loadComponent: () => import('./features/cronjobs/cronjobs.component').then(m => m.CronjobsComponent),
    canActivate: authGuard,
  },
  {
    path: 'webapps',
    loadComponent: () => import('./features/webapps/webapps.component').then(m => m.WebappsComponent),
    canActivate: authGuard,
  },
  {
    path: 'live',
    loadComponent: () => import('./features/live-data/live-data.component').then(m => m.LiveDataComponent),
    canActivate: authGuard,
  },
  {
    path: '**',
    redirectTo: 'home'
  }
];
