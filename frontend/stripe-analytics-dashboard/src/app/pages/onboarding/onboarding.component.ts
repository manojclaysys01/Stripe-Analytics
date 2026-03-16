import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';

@Component({
  selector: 'app-onboarding',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="onboarding-container">
      <div class="step-indicator">
        <div [class.active]="step >= 1">1. Register</div>
        <div [class.active]="step >= 2">2. Organization</div>
        <div [class.active]="step >= 3">3. Plan</div>
        <div [class.active]="step >= 4">4. Connect</div>
        <div [class.active]="step >= 5">5. Done</div>
      </div>

      <div class="content" [ngSwitch]="step">
        <div *ngSwitchCase="1">
          <h2>Welcome! Let's get started.</h2>
          <p>Register your account to begin.</p>
          <button (click)="nextStep()">Next</button>
        </div>
        <div *ngSwitchCase="2">
          <h2>Create your Organization</h2>
          <p>Tell us about your business.</p>
          <button (click)="nextStep()">Next</button>
        </div>
        <div *ngSwitchCase="3">
          <h2>Choose a Plan</h2>
          <p>Select the plan that fits your needs.</p>
          <button (click)="goToBilling()">Go to Billing</button>
        </div>
        <div *ngSwitchCase="4">
          <h2>Connect Stripe</h2>
          <p>Connect your Stripe account to see analytics.</p>
          <button (click)="connectStripe()">Connect Now</button>
        </div>
        <div *ngSwitchCase="5">
          <h2>You're all set!</h2>
          <p>Heading to your dashboard...</p>
          <button (click)="finish()">Dashboard</button>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .onboarding-container { max-width: 600px; margin: 100px auto; text-align: center; }
    .step-indicator { display: flex; justify-content: space-between; margin-bottom: 40px; }
    .step-indicator div { color: #ccc; font-weight: bold; }
    .step-indicator div.active { color: #6366f1; }
    .content { background: white; padding: 40px; border-radius: 12px; box-shadow: 0 4px 6px -1px rgba(0,0,0,0.1); }
    button { background: #6366f1; color: white; border: none; padding: 12px 24px; border-radius: 6px; cursor: pointer; margin-top: 20px; font-weight: bold; }
  `]
})
export class OnboardingComponent {
  step = 1;

  constructor(private router: Router) {}

  nextStep() { this.step++; }
  goToBilling() { this.router.navigate(['/billing']); }
  connectStripe() { window.location.href = 'https://localhost:5001/api/stripe/connect/start'; }
  finish() { this.router.navigate(['/dashboard']); }
}
