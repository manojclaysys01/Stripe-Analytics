import { Routes } from '@angular/router';
import { LoginComponent } from './pages/login/login.component';
import { RegisterComponent } from './pages/register/register.component';
import { DashboardComponent } from './pages/dashboard/dashboard.component';
import { CustomersComponent } from './pages/customers/customers.component';
import { SubscriptionsComponent } from './pages/subscriptions/subscriptions.component';
import { InvoicesComponent } from './pages/invoices/invoices.component';
import { SettingsComponent } from './pages/settings/settings.component';
import { BillingComponent } from './pages/billing/billing.component';
import { AdminComponent } from './pages/admin/admin.component';
import { OnboardingComponent } from './pages/onboarding/onboarding.component';

import { ShellComponent } from './components/shell.component';

export const routes: Routes = [
    { path: 'login', component: LoginComponent },
    { path: 'register', component: RegisterComponent },
    { path: 'onboarding', component: OnboardingComponent },
    {
        path: '',
        component: ShellComponent,
        children: [
            { path: 'dashboard', component: DashboardComponent },
            { path: 'customers', component: CustomersComponent },
            { path: 'subscriptions', component: SubscriptionsComponent },
            { path: 'invoices', component: InvoicesComponent },
            { path: 'settings', component: SettingsComponent },
            { path: 'billing', component: BillingComponent },
            { path: 'admin', component: AdminComponent },
            { path: '', redirectTo: 'dashboard', pathMatch: 'full' }
        ]
    }
];
