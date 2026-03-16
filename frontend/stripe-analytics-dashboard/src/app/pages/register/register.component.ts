import { Component } from '@angular/core';

@Component({
  selector: 'app-register',
  standalone: true,
  template: `
    <div class="register-container">
      <h1>Register</h1>
    </div>
  `,
  styles: [`
    .register-container { padding: 2rem; }
  `]
})
export class RegisterComponent {}
