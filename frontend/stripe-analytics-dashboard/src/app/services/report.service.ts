import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class ReportService {
  private apiUrl = `${environment.apiUrl}/api/scheduledreports`;

  constructor(private http: HttpClient) { }

  getScheduledReports(): Observable<any[]> {
    return this.http.get<any[]>(this.apiUrl);
  }

  createReport(report: any): Observable<any> {
    return this.http.post(this.apiUrl, report);
  }

  deleteReport(id: string): Observable<any> {
    return this.http.delete(`${this.apiUrl}/${id}`);
  }
}
