import { Injectable, Optional } from '@angular/core';
import { MsalService } from '@azure/msal-angular';
import { Observable, from, of } from 'rxjs';
import { map, catchError } from 'rxjs/operators';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  constructor(@Optional() private msalService: MsalService) {}

  get isLoggedIn(): boolean {
    if (!this.msalService) return true;
    return this.msalService.instance.getAllAccounts().length > 0;
  }

  get currentUser(): any {
    if (!this.msalService) return { name: 'Dev User', username: 'dev@inmar.com' };
    const accounts = this.msalService.instance.getAllAccounts();
    return accounts.length > 0 ? accounts[0] : null;
  }

  get userName(): string {
    const user = this.currentUser;
    return user ? user.name || user.username : 'Guest';
  }

  get userEmail(): string {
    const user = this.currentUser;
    return user ? user.username : '';
  }

  get userInitials(): string {
    const name = this.userName;
    if (name === 'Guest') return 'G';
    const parts = name.split(' ');
    return parts.length > 1
      ? `${parts[0][0]}${parts[parts.length - 1][0]}`.toUpperCase()
      : name.substring(0, 2).toUpperCase();
  }

  login(): void {
    if (this.msalService) this.msalService.loginRedirect();
  }

  logout(): void {
    if (this.msalService) this.msalService.logoutRedirect();
  }
}
