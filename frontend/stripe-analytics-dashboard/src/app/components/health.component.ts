import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../environments/environment';

@Component({
  selector: 'app-health',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="health-container">
      <h2>System Health</h2>
      
      <div class="metrics-grid">
        <div class="metric-card">
          <label>API Latency</label>
          <h3>{{ metrics?.ApiAvgResponseTime }}</h3>
        </div>
        <div class="metric-card">
          <label>Webhook Success</label>
          <h3>{{ metrics?.WebhookSuccessRate }}</h3>
        </div>
        <div class="metric-card">
          <label>Uptime</label>
          <h3>{{ metrics?.Uptime }}</h3>
        </div>
        <div class="metric-card">
          <label>Job Status</label>
          <h3 [class.status-ok]="metrics?.BackgroundJobStatus === 'Healthy'">{{ metrics?.BackgroundJobStatus }}</h3>
        </div>
      </div>

      <div class="logs-section card">
        <h3>Recent System Logs</h3>
        <div class="logs-window">
          <div *ngFor="let log of logs" class="log-line">
            {{ log }}
          </div>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .health-container { padding: 1rem; }
    .metrics-grid { display: grid; grid-template-columns: repeat(auto-fit, minmax(200px, 1fr)); gap: 1rem; margin-bottom: 2rem; }
    .metric-card { background: white; padding: 1.5rem; border-radius: 12px; box-shadow: 0 4px 6px -1px rgba(0,0,0,0.05); }
    .metric-card label { font-size: 0.8rem; color: #64748b; }
    .metric-card h3 { margin: 0.5rem 0 0; }
    .status-ok { color: #10b981; }
    .card { background: white; border-radius: 12px; padding: 1.5rem; box-shadow: 0 4px 6px -1px rgba(0,0,0,0.05); }
    .logs-window { background: #1e293b; color: #e2e8f0; padding: 1rem; border-radius: 8px; font-family: monospace; font-size: 0.85rem; max-height: 400px; overflow-y: auto; }
    .log-line { margin-bottom: 4px; border-bottom: 1px solid #334155; padding-bottom: 4px; }
  `]
})
export class HealthComponent implements OnInit {
  private http = inject(HttpClient);
  metrics: any;
  logs: string[] = [];

  ngOnInit() {
    this.loadData();
  }

  loadData() {
    this.http.get(`${environment.apiUrl}/api/health/metrics`).subscribe(m => this.metrics = m);
    this.http.get<string[]>(`${environment.apiUrl}/api/health/logs`).subscribe(l => this.logs = l);
  }
}
