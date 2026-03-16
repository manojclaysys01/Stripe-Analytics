import { Component } from '@angular/core';

@Component({
  selector: 'app-customers',
  standalone: true,
  template: `
    <div class="customers-container">
      <h1>Customers</h1>
    </div>
  `,
  styles: [`
    .customers-container { padding: 2rem; }
  `]
})
export class CustomersComponent {}
