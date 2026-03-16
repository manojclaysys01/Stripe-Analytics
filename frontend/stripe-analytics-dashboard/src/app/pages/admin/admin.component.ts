import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AdminService } from '../../services/admin.service';
import { HealthComponent } from '../../components/health.component';

@Component({
  selector: 'app-admin',
  standalone: true,
  imports: [CommonModule, HealthComponent],
  template: `
    <div class="admin-wrapper">
      <header class="admin-header">
        <h1>Admin Control Panel</h1>
        <div class="tabs">
          <button [class.active]="view === 'stats'" (click)="view = 'stats'">Overview</button>
          <button [class.active]="view === 'health'" (click)="view = 'health'">System Health</button>
        </div>
      </header>

      <div *ngIf="view === 'stats'" class="admin-content">
        <div class="stats-grid">
          <div class="stat-card premium-card">
            <label>Total Global MRR</label>
            <h3>{{revenue?.totalMRR | currency}}</h3>
          </div>
          <div class="stat-card premium-card">
            <label>Across All Organizations</label>
            <h3>{{revenue?.activeSubscriptions}} Users</h3>
          </div>
        </div>

        <div class="card organizations-list">
          <h2>Organizations</h2>
          <table>
            <thead>
              <tr>
                <th>Name</th>
                <th>Email</th>
                <th>Users</th>
                <th>Status</th>
                <th>Actions</th>
              </tr>
            </thead>
            <tbody>
              <tr *ngFor="let org of organizations">
                <td><strong>{{org.name}}</strong></td>
                <td>{{org.email}}</td>
                <td>{{org.userCount}}</td>
                <td><span class="status-badge" [class.active]="org.isActive">{{org.isActive ? 'Active' : 'Disabled'}}</span></td>
                <td>
                  <button class="btn-disable" *ngIf="org.isActive" (click)="disable(org.organizationId)">Disable</button>
                </td>
              </tr>
            </tbody>
          </table>
        </div>
      </div>

      <div *ngIf="view === 'health'" class="admin-content">
        <app-health></app-health>
      </div>
    </div>
  `,
  styles: [`
    .admin-wrapper { padding: 3rem; background: #f8fafc; min-height: 100vh; }
    .admin-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: 2rem; }
    .tabs { display: flex; gap: 1rem; }
    .tabs button { background: white; border: 1px solid #e2e8f0; padding: 0.5rem 1.5rem; border-radius: 0.75rem; cursor: pointer; font-weight: 600; color: #64748b; }
    .tabs button.active { background: #6366f1; color: white; border-color: #6366f1; }
    .stats-grid { display: grid; grid-template-columns: repeat(auto-fit, minmax(300px, 1fr)); gap: 1.5rem; margin-bottom: 2rem; }
    .premium-card { background: white; padding: 1.5rem; border-radius: 1rem; box-shadow: 0 4px 6px -1px rgba(0,0,0,0.05); }
    .premium-card label { display: block; color: #64748b; font-size: 0.875rem; margin-bottom: 0.5rem; }
    .premium-card h3 { font-size: 1.75rem; margin: 0; }
    .card { background: white; padding: 2rem; border-radius: 1rem; box-shadow: 0 4px 6px -1px rgba(0,0,0,0.05); }
    table { width: 100%; border-collapse: collapse; }
    th { text-align: left; color: #64748b; font-size: 0.875rem; padding-bottom: 1rem; }
    td { padding: 1rem 0; border-top: 1px solid #f1f5f9; }
    .status-badge { padding: 4px 12px; border-radius: 9999px; font-size: 0.75rem; font-weight: 600; }
    .status-badge.active { background: #ecfdf5; color: #10b981; }
    .btn-disable { background: #fee2e2; color: #ef4444; border: none; padding: 6px 12px; border-radius: 6px; cursor: pointer; font-size: 0.75rem; font-weight: 600; }
  `]
})
export class AdminComponent implements OnInit {
  private adminService = inject(AdminService);
  organizations: any[] = [];
  revenue: any;
  view = 'stats';

  ngOnInit() {
    this.adminService.getOrganizations().subscribe(res => this.organizations = res);
    this.adminService.getRevenue().subscribe(res => this.revenue = res);
  }

  disable(id: string) {
    this.adminService.disableOrganization(id).subscribe(() => {
      this.ngOnInit();
    });
  }
}
