export interface DashboardSummary {
  totalClusters: number;
  totalNamespaces: number;
  totalDeployments: number;
  totalPods: number;
  totalCronJobs: number;
  totalApis: number;
  healthyDeployments: number;
  unhealthyDeployments: number;
  runningPods: number;
  failedPods: number;
  clusters: Cluster[];
  environmentSummaries: EnvironmentSummary[];
}

export interface Cluster {
  id: string;
  name: string;
  resourceGroup: string;
  subscriptionId: string;
  region: string;
  kubernetesVersion: string;
  status: string;
  nodeCount: number;
  lastSyncedAt: string;
  namespaceCount: number;
  deploymentCount: number;
  podCount: number;
}

export interface Deployment {
  id: string;
  name: string;
  namespaceName: string;
  clusterName: string;
  image: string;
  replicas: number;
  readyReplicas: number;
  status: string;
  createdAt: string;
  lastUpdatedAt: string;
  cpuRequest: string;
  memoryRequest: string;
  cpuLimit: string;
  memoryLimit: string;
  podCount: number;
  pods: Pod[];
}

export interface Pod {
  id: string;
  name: string;
  status: string;
  nodeName: string;
  podIP: string;
  restartCount: number;
  startTime: string;
  phase: string;
}

export interface ServiceInfo {
  id: string;
  name: string;
  type: string;
  description: string;
  environment: string;
  category: string;
  url: string;
  swaggerUrl: string;
  healthCheckUrl: string;
  repository: string;
  azureDevOpsLink: string;
  pipelineStatus: string;
  team: string;
  contactEmail: string;
  clusterName: string;
  namespace: string;
  isActive: boolean;
  createdAt: string;
  lastUpdatedAt: string;
  notes: string;
}

export interface EnvironmentSummary {
  environment: string;
  apiCount: number;
  cronJobCount: number;
  webAppCount: number;
  healthyCount: number;
  unhealthyCount: number;
}

export interface PodLogsResult {
  podName: string;
  containerName: string;
  logs: string;
  startTime: string | null;
  status: string;
  restartCount: number;
}

export interface LiveCronJob {
  name: string;
  namespace: string;
  cluster: string;
  schedule: string;
  isSuspended: boolean;
  activeJobs: number;
  lastScheduleTime: string | null;
  createdAt: string;
  containers: string[];
  images: string[];
}

export interface LiveService {
  name: string;
  namespace: string;
  cluster: string;
  type: string;
  clusterIP: string;
  externalIP: string;
  ports: string[];
  createdAt: string;
  selector: Record<string, string>;
}
