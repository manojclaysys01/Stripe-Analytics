import { Component } from '@angular/core';

@Component({
  selector: 'app-login',
  standalone: true,
  template: `
    <div class="login-container">
      <h1>Login</h1>
    </div>
  `,
  styles: [`
    .login-container { padding: 2rem; }
  `]
})
export class LoginComponent {}
