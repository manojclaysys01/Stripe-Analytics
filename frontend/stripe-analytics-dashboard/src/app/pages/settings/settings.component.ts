import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ApiKeyService } from '../../services/api-key.service';
import { ReportService } from '../../services/report.service';

@Component({
  selector: 'app-settings',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="settings-wrapper">
      <header class="settings-header">
        <h1>Settings</h1>
        <p>Manage your account, API keys, and scheduled reports.</p>
      </header>

      <nav class="settings-nav">
        <button [class.active]="activeTab === 'general'" (click)="activeTab = 'general'">General</button>
        <button [class.active]="activeTab === 'api-keys'" (click)="activeTab = 'api-keys'">API Keys</button>
        <button [class.active]="activeTab === 'reports'" (click)="activeTab = 'reports'">Scheduled Reports</button>
      </nav>

      <div class="settings-content card">
        <!-- API Keys Tab -->
        <div *ngIf="activeTab === 'api-keys'" class="tab-pane">
          <div class="pane-header">
            <h3>API Keys</h3>
            <button class="btn-primary" (click)="createApiKey()">Generate New Key</button>
          </div>
          <p class="description">Use these keys to authenticate with our API (X-API-KEY header).</p>
          
          <div class="keys-list">
            <div *ngFor="let key of apiKeys" class="key-item">
              <div class="key-info">
                <code>{{ key.keyValue }}</code>
                <span class="created">Created: {{ key.createdAt | date }}</span>
              </div>
              <button class="btn-delete" (click)="deleteApiKey(key.apiKeyId)">
                <span class="material-icons">delete</span>
              </button>
            </div>
            <div *ngIf="apiKeys.length === 0" class="empty-state">No API keys generated.</div>
          </div>
        </div>

        <!-- Reports Tab -->
        <div *ngIf="activeTab === 'reports'" class="tab-pane">
          <div class="pane-header">
            <h3>Scheduled Reports</h3>
            <button class="btn-primary" (click)="createReport()">Add Report</button>
          </div>
          
          <div class="reports-list">
            <div *ngFor="let report of reports" class="report-item">
              <div class="report-info">
                <strong>{{ report.reportType }}</strong>
                <span>Freq: {{ report.frequency }} | To: {{ report.emailRecipients }}</span>
              </div>
              <button class="btn-delete" (click)="deleteReport(report.reportId)">
                <span class="material-icons">delete</span>
              </button>
            </div>
          </div>
        </div>

        <!-- General Tab -->
        <div *ngIf="activeTab === 'general'" class="tab-pane">
          <h3>Account Settings</h3>
          <p>Email: organization_admin@example.com</p>
          <hr/>
          <h3>Branding</h3>
          <p>Upload your logo or change your display name.</p>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .settings-wrapper { padding: 3rem; background: #f8fafc; min-height: 100vh; }
    .settings-header h1 { margin: 0; font-size: 2rem; color: #1e293b; }
    .settings-header p { color: #64748b; margin-top: 0.5rem; }
    .settings-nav { display: flex; gap: 2rem; border-bottom: 1px solid #e2e8f0; margin: 2rem 0; }
    .settings-nav button { padding: 1rem 0; background: none; border: none; border-bottom: 2px solid transparent; cursor: pointer; color: #64748b; font-weight: 500; font-size: 1rem; }
    .settings-nav button.active { color: #6366f1; border-bottom-color: #6366f1; }
    .card { background: white; border-radius: 1rem; box-shadow: 0 4px 6px -1px rgba(0,0,0,0.05); padding: 2rem; }
    .pane-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: 1.5rem; }
    .btn-primary { background: #6366f1; color: white; border: none; padding: 0.5rem 1.5rem; border-radius: 0.5rem; cursor: pointer; font-weight: 600; }
    .keys-list, .reports-list { margin-top: 1.5rem; }
    .key-item, .report-item { display: flex; justify-content: space-between; align-items: center; padding: 1rem; border: 1px solid #f1f5f9; border-radius: 0.75rem; margin-bottom: 1rem; }
    .key-info code { background: #f1f5f9; padding: 0.25rem 0.5rem; border-radius: 4px; font-weight: 600; }
    .created { display: block; font-size: 0.75rem; color: #94a3b8; margin-top: 4px; }
    .btn-delete { color: #f43f5e; background: none; border: none; cursor: pointer; padding: 0.5rem; border-radius: 0.5rem; }
    .btn-delete:hover { background: #fff1f2; }
  `]
})
export class SettingsComponent implements OnInit {
  private apiKeyService = inject(ApiKeyService);
  private reportService = inject(ReportService);

  activeTab = 'general';
  apiKeys: any[] = [];
  reports: any[] = [];

  ngOnInit() {
    this.apiKeyService.getKeys().subscribe(keys => this.apiKeys = keys);
    this.reportService.getScheduledReports().subscribe(r => this.reports = r);
  }

  createApiKey() {
    this.apiKeyService.createKey().subscribe(key => this.apiKeys.push(key));
  }

  deleteApiKey(id: string) {
    this.apiKeyService.deleteKey(id).subscribe(() => {
      this.apiKeys = this.apiKeys.filter(k => k.apiKeyId !== id);
    });
  }

  createReport() {
    const report = { reportType: 'MRR summary', frequency: 'Weekly', emailRecipients: 'admin@example.com' };
    this.reportService.createReport(report).subscribe(r => this.reports.push(r));
  }

  deleteReport(id: string) {
    this.reportService.deleteReport(id).subscribe(() => {
      this.reports = this.reports.filter(r => r.reportId !== id);
    });
  }
}
