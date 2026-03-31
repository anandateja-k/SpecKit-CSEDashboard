export const environment = {
  production: true,
  apiUrl: 'https://prod-inm-dashboard-api.azurewebsites.net/api',
  azureAd: {
    clientId: 'YOUR_SPA_CLIENT_ID',
    authority: 'https://login.microsoftonline.com/YOUR_TENANT_ID',
    redirectUri: 'https://prod-inm-dashboard-spa.azurewebsites.net',
    postLogoutRedirectUri: 'https://prod-inm-dashboard-spa.azurewebsites.net',
    scopes: ['api://YOUR_API_CLIENT_ID/access_as_user']
  }
};
