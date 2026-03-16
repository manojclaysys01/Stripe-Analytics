import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class ExportService {
  private apiUrl = `${environment.apiUrl}/api/export`;

  constructor(private http: HttpClient) { }

  exportData(type: 'revenue' | 'subscriptions' | 'invoices', format: 'csv' | 'json') {
    window.open(`${this.apiUrl}/${type}?format=${format}`, '_blank');
  }
}
