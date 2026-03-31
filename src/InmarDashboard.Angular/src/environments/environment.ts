export const environment = {
  production: false,
  apiUrl: 'http://localhost:5000/api',
  azureAd: {
    clientId: '60f2e93d-b848-4ce7-9544-76758bf423ad',
    authority: 'https://login.microsoftonline.com/d5c11250-09b7-4202-838a-760d8207ec9a',
    redirectUri: 'http://localhost:4200',
    postLogoutRedirectUri: 'http://localhost:4200',
    scopes: ['User.Read', 'openid', 'profile']
  }
};
