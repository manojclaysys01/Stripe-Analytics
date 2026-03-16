import { Component } from '@angular/core';

@Component({
  selector: 'app-invoices',
  standalone: true,
  template: `
    <div class="invoices-container">
      <h1>Invoices</h1>
    </div>
  `,
  styles: [`
    .invoices-container { padding: 2rem; }
  `]
})
export class InvoicesComponent {}
