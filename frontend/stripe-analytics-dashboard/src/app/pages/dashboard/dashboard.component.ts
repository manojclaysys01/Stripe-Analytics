import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AnalyticsService } from '../../services/analytics.service';
import { BaseChartDirective } from 'ng2-charts';
import { ChartConfiguration, ChartData, ChartType } from 'chart.js';
import { ExportService } from '../../services/export.service';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, BaseChartDirective],
  template: `
    <div class="dashboard-wrapper">
      <header class="dashboard-header">
        <div class="header-content">
          <h1>Analytics Overview</h1>
          <p class="subtitle">Real-time performance metrics for your Stripe account</p>
        </div>
        <div class="header-actions">
          <div class="export-dropdown">
            <button class="btn-export" (click)="toggleExport()">
              <span class="material-icons">download</span> Export
            </button>
            <div class="export-menu" *ngIf="showExport">
              <div class="export-group">
                <label>Revenue</label>
                <div class="btn-group">
                  <button (click)="export('revenue', 'csv')">CSV</button>
                  <button (click)="export('revenue', 'json')">JSON</button>
                </div>
              </div>
              <div class="export-group">
                <label>Subscriptions</label>
                <div class="btn-group">
                  <button (click)="export('subscriptions', 'csv')">CSV</button>
                  <button (click)="export('subscriptions', 'json')">JSON</button>
                </div>
              </div>
            </div>
          </div>
          <button class="btn-refresh" (click)="loadData()">
            <span class="material-icons">refresh</span> Refresh
          </button>
        </div>
      </header>

      <section class="metrics-grid">
        <div class="metric-card premium">
          <div class="metric-icon mrr">
            <span class="material-icons">payments</span>
          </div>
          <div class="metric-info">
            <label>Monthly Recurring Revenue</label>
            <h3>{{ formatCurrency(overview?.MRR) }}</h3>
            <span class="trend positive">+12% vs last month</span>
          </div>
        </div>

        <div class="metric-card premium">
          <div class="metric-icon arr">
            <span class="material-icons">trending_up</span>
          </div>
          <div class="metric-info">
            <label>Annual Recurring Revenue</label>
            <h3>{{ formatCurrency(overview?.ARR) }}</h3>
            <span class="trend positive">+8% vs last month</span>
          </div>
        </div>

        <div class="metric-card premium">
          <div class="metric-icon subs">
            <span class="material-icons">group</span>
          </div>
          <div class="metric-info">
            <label>Active Subscriptions</label>
            <h3>{{ overview?.ActiveSubscriptions || 0 }}</h3>
            <span class="trend positive">+5 new today</span>
          </div>
        </div>

        <div class="metric-card premium">
          <div class="metric-icon churn">
            <span class="material-icons">person_remove</span>
          </div>
          <div class="metric-info">
            <label>Churn Rate</label>
            <h3>{{ (overview?.ChurnRate || 0) | number:'1.1-2' }}%</h3>
            <span class="trend negative">-0.2% improvement</span>
          </div>
        </div>
      </section>

      <section class="charts-grid">
        <div class="chart-container glass">
          <div class="chart-header">
            <h4>MRR Growth</h4>
          </div>
          <div class="chart-body">
            <canvas baseChart
              [data]="mrrChartData"
              [options]="lineChartOptions"
              [type]="'line'">
            </canvas>
          </div>
        </div>

        <div class="chart-container glass">
          <div class="chart-header">
            <h4>Revenue History</h4>
          </div>
          <div class="chart-body">
            <canvas baseChart
              [data]="revenueChartData"
              [options]="barChartOptions"
              [type]="'bar'">
            </canvas>
          </div>
        </div>

        <div class="chart-container glass">
          <div class="chart-header">
            <h4>Subscription Growth</h4>
          </div>
          <div class="chart-body">
            <canvas baseChart
              [data]="growthChartData"
              [options]="lineChartOptions"
              [type]="'line'">
            </canvas>
          </div>
        </div>

        <div class="chart-container glass">
          <div class="chart-header">
            <h4>Churn Rate</h4>
          </div>
          <div class="chart-body">
            <canvas baseChart
              [data]="churnChartData"
              [options]="lineChartOptions"
              [type]="'line'">
            </canvas>
          </div>
        </div>
      </section>
    </div>
  `,
  styles: [`
    .dashboard-wrapper {
      padding: 2.5rem;
      background: #f8fafc;
      min-height: 100vh;
      color: #1e293b;
    }

    .dashboard-header {
      display: flex;
      justify-content: space-between;
      align-items: center;
      margin-bottom: 3rem;
    }

    .header-content h1 {
      font-size: 2.25rem;
      font-weight: 700;
      letter-spacing: -0.025em;
      margin: 0;
      background: linear-gradient(135deg, #6366f1 0%, #a855f7 100%);
      -webkit-background-clip: text;
      -webkit-text-fill-color: transparent;
    }

    .subtitle {
      color: #64748b;
      margin-top: 0.5rem;
      font-size: 1.1rem;
    }

    .metrics-grid {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(240px, 1fr));
      gap: 1.5rem;
      margin-bottom: 3rem;
    }

    .metric-card {
      background: white;
      padding: 1.5rem;
      border-radius: 1.25rem;
      display: flex;
      align-items: center;
      gap: 1.25rem;
      box-shadow: 0 4px 6px -1px rgb(0 0 0 / 0.05), 0 2px 4px -2px rgb(0 0 0 / 0.1);
      transition: transform 0.2s ease, box-shadow 0.2s ease;
    }

    .metric-card:hover {
      transform: translateY(-4px);
      box-shadow: 0 20px 25px -5px rgb(0 0 0 / 0.1), 0 8px 10px -6px rgb(0 0 0 / 0.1);
    }

    .metric-icon {
      width: 3.5rem;
      height: 3.5rem;
      border-radius: 1rem;
      display: flex;
      align-items: center;
      justify-content: center;
    }

    .metric-icon span { font-size: 2rem; }

    .mrr { background: #eef2ff; color: #6366f1; }
    .arr { background: #f5f3ff; color: #8b5cf6; }
    .subs { background: #ecfdf5; color: #10b981; }
    .churn { background: #fff1f2; color: #f43f5e; }

    .metric-info label {
      display: block;
      color: #64748b;
      font-size: 0.875rem;
      font-weight: 500;
      margin-bottom: 0.25rem;
    }

    .metric-info h3 {
      font-size: 1.75rem;
      font-weight: 700;
      margin: 0;
    }

    .trend {
      font-size: 0.75rem;
      font-weight: 600;
      margin-top: 0.25rem;
      display: block;
    }

    .positive { color: #10b981; }
    .negative { color: #f43f5e; }

    .charts-grid {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(500px, 1fr));
      gap: 2rem;
    }

    .chart-container {
      background: white;
      padding: 1.5rem;
      border-radius: 1.5rem;
      box-shadow: 0 10px 15px -3px rgb(0 0 0 / 0.1);
    }

    .chart-header h4 {
      margin: 0 0 1.5rem 0;
      font-size: 1.125rem;
      font-weight: 600;
      color: #475569;
    }

    .chart-body {
      height: 300px;
    }

    .glass {
      background: rgba(255, 255, 255, 0.7);
      backdrop-filter: blur(10px);
      border: 1px solid rgba(255, 255, 255, 0.3);
    }

    .btn-refresh {
      background: white;
      border: 1px solid #e2e8f0;
      padding: 0.5rem 1rem;
      border-radius: 0.75rem;
      font-weight: 600;
      display: flex;
      align-items: center;
      gap: 0.5rem;
      cursor: pointer;
      transition: all 0.2s;
    }

    .btn-refresh:hover { background: #f1f5f9; }

    .export-dropdown { position: relative; }
    .btn-export {
      background: #6366f1;
      color: white;
      border: none;
      padding: 0.5rem 1rem;
      border-radius: 0.75rem;
      font-weight: 600;
      display: flex;
      align-items: center;
      gap: 0.5rem;
      cursor: pointer;
    }
    .export-menu {
      position: absolute;
      top: 100%;
      right: 0;
      background: white;
      border-radius: 12px;
      box-shadow: 0 10px 15px -3px rgba(0,0,0,0.1);
      padding: 1rem;
      z-index: 100;
      width: 200px;
      border: 1px solid #e2e8f0;
    }
    .export-group { margin-bottom: 1rem; }
    .export-group label { display: block; font-size: 0.8rem; color: #64748b; margin-bottom: 0.5rem; }
    .btn-group { display: flex; gap: 0.5rem; }
    .btn-group button { 
      flex: 1;
      padding: 4px;
      font-size: 0.8rem;
      border: 1px solid #e2e8f0;
      background: white;
      border-radius: 4px;
      cursor: pointer;
    }
    .btn-group button:hover { background: #f1f5f9; }

    @media (max-width: 640px) {
      .charts-grid { grid-template-columns: 1fr; }
      .chart-body { height: 200px; }
    }
  `]
})
export class DashboardComponent implements OnInit {
  private analyticsService = inject(AnalyticsService);
  private exportService = inject(ExportService);

  overview: any;
  showExport = false;
  mrrChartData: ChartData<'line'> = { labels: [], datasets: [] };
  revenueChartData: ChartData<'bar'> = { labels: [], datasets: [] };
  growthChartData: ChartData<'line'> = { labels: [], datasets: [] };
  churnChartData: ChartData<'line'> = { labels: [], datasets: [] };

  lineChartOptions: ChartConfiguration['options'] = {
    responsive: true,
    maintainAspectRatio: false,
    elements: { line: { tension: 0.4 } },
    scales: { x: { display: true }, y: { display: true } }
  };

  barChartOptions: ChartConfiguration['options'] = {
    responsive: true,
    maintainAspectRatio: false,
    scales: { x: { display: true }, y: { display: true } }
  };

  ngOnInit() {
    this.loadData();
  }

  loadData() {
    this.analyticsService.getOverview().subscribe(data => this.overview = data);
    
    this.analyticsService.getMrrHistory().subscribe(data => {
      this.mrrChartData = {
        labels: data.map(d => new Date(d.date).toLocaleDateString()),
        datasets: [{
          data: data.map(d => d.mrr / 100),
          label: 'MRR ($)',
          borderColor: '#6366f1',
          backgroundColor: 'rgba(99, 102, 241, 0.1)',
          fill: true
        }]
      };
    });

    this.analyticsService.getRevenueHistory().subscribe(data => {
      this.revenueChartData = {
        labels: data.map(d => new Date(d.date).toLocaleDateString()),
        datasets: [{
          data: data.map(d => d.revenue / 100),
          label: 'Revenue ($)',
          backgroundColor: '#8b5cf6'
        }]
      };
    });

    this.analyticsService.getSubscriptionGrowth().subscribe(data => {
      this.growthChartData = {
        labels: data.map(d => new Date(d.date).toLocaleDateString()),
        datasets: [
          { data: data.map(d => d.newSubscriptions), label: 'New', borderColor: '#10b981' },
          { data: data.map(d => d.canceledSubscriptions), label: 'Canceled', borderColor: '#f43f5e' }
        ]
      };
    });

    this.analyticsService.getChurnHistory().subscribe(data => {
      this.churnChartData = {
        labels: data.map(d => new Date(d.date).toLocaleDateString()),
        datasets: [{
          data: data.map(d => d.churnRate),
          label: 'Churn Rate (%)',
          borderColor: '#f43f5e',
          fill: false
        }]
      };
    });
  }

  formatCurrency(amount: number | undefined) {
    if (amount === undefined) return '$0.00';
    return new Intl.NumberFormat('en-US', { style: 'currency', currency: 'USD' }).format(amount / 100);
  }

  toggleExport() {
    this.showExport = !this.showExport;
  }

  export(type: 'revenue' | 'subscriptions' | 'invoices', format: 'csv' | 'json') {
    this.exportService.exportData(type, format);
    this.showExport = false;
  }
}
