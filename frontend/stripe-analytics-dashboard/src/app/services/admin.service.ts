import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class AdminService {
  private apiUrl = `${environment.apiUrl}/admin`;

  constructor(private http: HttpClient) { }

  getOrganizations(): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}/organizations`);
  }

  getSubscriptions(): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}/subscriptions`);
  }

  getRevenue(): Observable<any> {
    return this.http.get<any>(`${this.apiUrl}/revenue`);
  }

  disableOrganization(organizationId: string): Observable<void> {
    return this.http.post<void>(`${this.apiUrl}/organizations/${organizationId}/disable`, {});
  }
}
