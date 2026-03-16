import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Router } from '@angular/router';
import { NotificationsComponent } from './notifications.component';

@Component({
  selector: 'app-shell',
  standalone: true,
  imports: [CommonModule, RouterModule, NotificationsComponent],
  template: `
    <div class="shell-container">
      <aside class="sidebar">
        <div class="logo">
          <span class="material-icons">query_stats</span>
          <span>Antigravity</span>
        </div>
        <nav class="side-nav">
          <a routerLink="/dashboard" routerLinkActive="active">
            <span class="material-icons">dashboard</span> Dashboard
          </a>
          <a routerLink="/customers" routerLinkActive="active">
            <span class="material-icons">people</span> Customers
          </a>
          <a routerLink="/subscriptions" routerLinkActive="active">
            <span class="material-icons">card_membership</span> Subscriptions
          </a>
          <a routerLink="/invoices" routerLinkActive="active">
            <span class="material-icons">receipt_long</span> Invoices
          </a>
          <div class="nav-divider"></div>
          <a routerLink="/billing" routerLinkActive="active">
            <span class="material-icons">account_balance_wallet</span> Billing
          </a>
          <a routerLink="/settings" routerLinkActive="active">
            <span class="material-icons">settings</span> Settings
          </a>
        </nav>
      </aside>

      <div class="main-layout">
        <header class="top-header">
          <div class="search-box">
            <span class="material-icons">search</span>
            <input type="text" placeholder="Search anything...">
          </div>
          <div class="header-right">
            <app-notifications></app-notifications>
            <div class="user-profile">
              <img src="https://ui-avatars.com/api/?name=User&background=6366f1&color=fff" alt="User">
            </div>
          </div>
        </header>

        <main class="content-area">
          <router-outlet></router-outlet>
        </main>
      </div>
    </div>
  `,
  styles: [`
    .shell-container { display: flex; height: 100vh; overflow: hidden; background: #f8fafc; }
    .sidebar { width: 260px; background: white; border-right: 1px solid #e2e8f0; display: flex; flex-direction: column; }
    .logo { padding: 2rem; display: flex; align-items: center; gap: 0.75rem; color: #6366f1; font-weight: 700; font-size: 1.25rem; }
    .side-nav { flex: 1; padding: 0 1rem; }
    .side-nav a { display: flex; align-items: center; gap: 1rem; padding: 0.75rem 1rem; color: #64748b; text-decoration: none; border-radius: 0.5rem; transition: all 0.2s; font-weight: 500; margin-bottom: 0.25rem; }
    .side-nav a:hover { background: #f1f5f9; color: #1e293b; }
    .side-nav a.active { background: #eef2ff; color: #6366f1; }
    .nav-divider { height: 1px; background: #e2e8f0; margin: 1.5rem 0; }
    
    .main-layout { flex: 1; display: flex; flex-direction: column; overflow: hidden; }
    .top-header { height: 72px; background: white; border-bottom: 1px solid #e2e8f0; display: flex; align-items: center; justify-content: space-between; padding: 0 2rem; flex-shrink: 0; }
    .search-box { display: flex; align-items: center; gap: 0.75rem; background: #f1f5f9; padding: 0.5rem 1rem; border-radius: 0.75rem; width: 300px; }
    .search-box input { border: none; background: transparent; outline: none; width: 100%; font-size: 0.9rem; }
    .header-right { display: flex; align-items: center; gap: 1.5rem; }
    .user-profile img { width: 40px; height: 40px; border-radius: 50%; }
    
    .content-area { flex: 1; overflow-y: auto; }
  `]
})
export class ShellComponent { }
