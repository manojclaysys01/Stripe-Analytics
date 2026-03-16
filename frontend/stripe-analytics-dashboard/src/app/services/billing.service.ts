import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class BillingService {
  private apiUrl = `${environment.apiUrl}/billing`;

  constructor(private http: HttpClient) { }

  createCheckoutSession(organizationId: string, planId: string): Observable<{ url: string }> {
    return this.http.post<{ url: string }>(`${this.apiUrl}/create-checkout-session`, {
      organizationId,
      planId
    });
  }

  getPlans(): Observable<any[]> {
    // This could also be in a PlanService, but putting here for simplicity
    return this.http.get<any[]>(`${environment.apiUrl}/plans`);
  }
}
