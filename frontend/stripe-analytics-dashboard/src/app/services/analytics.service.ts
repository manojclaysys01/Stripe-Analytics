import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class AnalyticsService {
  private apiUrl = `http://localhost:5000/api/analytics`; // Default backend URL

  constructor(private http: HttpClient) {}

  getOverview(): Observable<any> {
    return this.http.get(`${this.apiUrl}/overview`);
  }

  getMrrHistory(): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}/mrr-history`);
  }

  getRevenueHistory(): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}/revenue-history`);
  }

  getSubscriptionGrowth(): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}/subscription-growth`);
  }

  getChurnHistory(): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}/churn`);
  }
}
