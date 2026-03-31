import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '@environments/environment';
import { DashboardSummary, Cluster, Deployment, ServiceInfo, LiveCronJob, LiveService, PodLogsResult } from '../models/dashboard.models';

@Injectable({
  providedIn: 'root'
})
export class DashboardService {
  private readonly apiUrl = environment.apiUrl;

  constructor(private http: HttpClient) {}

  getDashboardSummary(): Observable<DashboardSummary> {
    return this.http.get<DashboardSummary>(`${this.apiUrl}/dashboard/summary`);
  }

  getClusters(): Observable<Cluster[]> {
    return this.http.get<Cluster[]>(`${this.apiUrl}/clusters`);
  }

  getClusterById(id: string): Observable<Cluster> {
    return this.http.get<Cluster>(`${this.apiUrl}/clusters/${id}`);
  }

  getClusterDeployments(clusterId: string): Observable<Deployment[]> {
    return this.http.get<Deployment[]>(`${this.apiUrl}/clusters/${clusterId}/deployments`);
  }

  getDeployments(): Observable<Deployment[]> {
    return this.http.get<Deployment[]>(`${this.apiUrl}/deployments`);
  }

  getServices(type?: string, env?: string, category?: string): Observable<ServiceInfo[]> {
    let params = new HttpParams();
    if (type) params = params.set('type', type);
    if (env) params = params.set('environment', env);
    if (category) params = params.set('category', category);
    return this.http.get<ServiceInfo[]>(`${this.apiUrl}/services`, { params });
  }

  getApis(env?: string): Observable<ServiceInfo[]> {
    let params = new HttpParams();
    if (env) params = params.set('environment', env);
    return this.http.get<ServiceInfo[]>(`${this.apiUrl}/services/apis`, { params });
  }

  getCronJobs(env?: string): Observable<ServiceInfo[]> {
    let params = new HttpParams();
    if (env) params = params.set('environment', env);
    return this.http.get<ServiceInfo[]>(`${this.apiUrl}/services/cronjobs`, { params });
  }

  createService(service: Partial<ServiceInfo>): Observable<ServiceInfo> {
    return this.http.post<ServiceInfo>(`${this.apiUrl}/services`, service);
  }

  getK8sContexts(): Observable<string[]> {
    return this.http.get<string[]>(`${this.apiUrl}/kubernetes/contexts`);
  }

  getLiveCronJobs(context?: string, ns?: string): Observable<LiveCronJob[]> {
    let params = new HttpParams();
    if (context) params = params.set('context', context);
    if (ns) params = params.set('ns', ns);
    return this.http.get<LiveCronJob[]>(`${this.apiUrl}/kubernetes/cronjobs`, { params });
  }

  getLiveServices(context?: string, ns?: string): Observable<LiveService[]> {
    let params = new HttpParams();
    if (context) params = params.set('context', context);
    if (ns) params = params.set('ns', ns);
    return this.http.get<LiveService[]>(`${this.apiUrl}/kubernetes/services`, { params });
  }

  getPodLogs(name: string, ns: string, context: string, type: string = 'Deployment', tailLines: number = 200): Observable<PodLogsResult> {
    let params = new HttpParams()
      .set('name', name)
      .set('ns', ns)
      .set('context', context)
      .set('type', type)
      .set('tailLines', tailLines.toString());
    return this.http.get<PodLogsResult>(`${this.apiUrl}/kubernetes/logs`, { params });
  }
}
