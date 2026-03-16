import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { BillingService } from '../../services/billing.service';

@Component({
  selector: 'app-billing',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="billing-container">
      <h1>Choose the Right Plan for Your Business</h1>
      <div class="plans-grid">
        <div *ngFor="let plan of plans" class="plan-card" [class.featured]="plan.name === 'Pro'">
          <h3>{{plan.name}}</h3>
          <p class="price">{{plan.priceMonthly | currency}}<span>/month</span></p>
          <ul>
            <li>{{plan.maxStripeAccounts}} Stripe Account(s)</li>
            <li>{{plan.analyticsHistoryDays}} Days History</li>
            <li>{{plan.maxUsers}} Team Members</li>
          </ul>
          <button (click)="subscribe(plan.planId)">Subscribe Now</button>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .billing-container { padding: 40px; text-align: center; }
    .plans-grid { display: grid; grid-template-columns: repeat(auto-fit, minmax(250px, 1fr)); gap: 20px; margin-top: 40px; }
    .plan-card { border: 1px solid #ddd; padding: 20px; border-radius: 12px; transition: transform 0.3s; }
    .plan-card:hover { transform: translateY(-5px); }
    .plan-card.featured { border-color: #6366f1; box-shadow: 0 10px 15px -3px rgba(99, 102, 241, 0.1); }
    .price { font-size: 2rem; font-weight: bold; }
    .price span { font-size: 1rem; color: #666; }
    button { background: #6366f1; color: white; border: none; padding: 10px 20px; border-radius: 6px; cursor: pointer; margin-top: 20px; }
  `]
})
export class BillingComponent implements OnInit {
  plans: any[] = [
    { planId: 'free-id', name: 'Free', priceMonthly: 0, maxStripeAccounts: 1, analyticsHistoryDays: 30, maxUsers: 1 },
    { planId: 'pro-id', name: 'Pro', priceMonthly: 19, maxStripeAccounts: 1, analyticsHistoryDays: 365, maxUsers: 5 },
    { planId: 'business-id', name: 'Business', priceMonthly: 49, maxStripeAccounts: 5, analyticsHistoryDays: 1000, maxUsers: 20 }
  ];

  constructor(private billingService: BillingService) {}

  ngOnInit() {}

  subscribe(planId: string) {
    const orgId = '00000000-0000-0000-0000-000000000001'; // Mock
    this.billingService.createCheckoutSession(orgId, planId).subscribe(res => {
      window.location.href = res.url;
    });
  }
}
