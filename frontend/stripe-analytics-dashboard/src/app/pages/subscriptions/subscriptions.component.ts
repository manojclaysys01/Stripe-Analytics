import { Component } from '@angular/core';

@Component({
  selector: 'app-subscriptions',
  standalone: true,
  template: `
    <div class="subscriptions-container">
      <h1>Subscriptions</h1>
    </div>
  `,
  styles: [`
    .subscriptions-container { padding: 2rem; }
  `]
})
export class SubscriptionsComponent {}
