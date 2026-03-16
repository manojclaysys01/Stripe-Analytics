import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { NotificationService } from '../services/notification.service';

@Component({
  selector: 'app-notifications',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="notifications-dropdown">
      <button class="notification-trigger" (click)="toggleDropdown()">
        <span class="material-icons">notifications</span>
        <span class="badge" *ngIf="unreadCount > 0">{{ unreadCount }}</span>
      </button>

      <div class="dropdown-content" *ngIf="showDropdown">
        <div class="dropdown-header">
          <h4>Notifications</h4>
        </div>
        <div class="notifications-list">
          <div *ngFor="let n of notifications" class="notification-item" [class.unread]="!n.isRead" (click)="markAsRead(n)">
            <div class="notification-title">{{ n.title }}</div>
            <div class="notification-message">{{ n.message }}</div>
            <div class="notification-time">{{ n.createdAt | date:'short' }}</div>
          </div>
          <div *ngIf="notifications.length === 0" class="no-notifications">
            No notifications
          </div>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .notifications-dropdown { position: relative; }
    .notification-trigger { background: transparent; border: none; cursor: pointer; position: relative; color: #64748b; }
    .badge { position: absolute; top: -5px; right: -5px; background: #f43f5e; color: white; border-radius: 50%; padding: 2px 6px; font-size: 10px; }
    .dropdown-content { position: absolute; right: 0; top: 100%; width: 300px; background: white; border-radius: 12px; box-shadow: 0 10px 15px -3px rgba(0,0,0,0.1); z-index: 1000; border: 1px solid #e2e8f0; }
    .dropdown-header { padding: 1rem; border-bottom: 1px solid #e2e8f0; }
    .dropdown-header h4 { margin: 0; font-size: 1rem; }
    .notifications-list { max-height: 400px; overflow-y: auto; }
    .notification-item { padding: 1rem; border-bottom: 1px solid #f1f5f9; cursor: pointer; transition: background 0.2s; }
    .notification-item:hover { background: #f8fafc; }
    .notification-item.unread { background: #eef2ff; border-left: 4px solid #6366f1; }
    .notification-title { font-weight: 600; font-size: 0.9rem; }
    .notification-message { font-size: 0.85rem; color: #64748b; margin: 4px 0; }
    .notification-time { font-size: 0.75rem; color: #94a3b8; }
    .no-notifications { padding: 2rem; text-align: center; color: #94a3b8; }
  `]
})
export class NotificationsComponent implements OnInit {
  private notificationService = inject(NotificationService);
  notifications: any[] = [];
  unreadCount = 0;
  showDropdown = false;

  ngOnInit() {
    this.loadNotifications();
    setInterval(() => this.loadNotifications(), 60000); // Refresh every minute
  }

  loadNotifications() {
    this.notificationService.getNotifications().subscribe(data => {
      this.notifications = data;
      this.unreadCount = data.filter(n => !n.isRead).length;
    });
  }

  toggleDropdown() {
    this.showDropdown = !this.showDropdown;
  }

  markAsRead(n: any) {
    if (!n.isRead) {
      this.notificationService.markAsRead(n.notificationId).subscribe(() => {
        n.isRead = true;
        this.unreadCount--;
      });
    }
  }
}
