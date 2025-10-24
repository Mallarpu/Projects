import { Routes } from '@angular/router';
import { CustomersComponent } from './src/app/features/customers/customers.component';
import { LeadsComponent } from './src/app/features/leads/leads.component';
import { OpportunitiesComponent } from './src/app/features/opportunities/opportunities.component';
import { TicketsComponent } from './src/app/features/tickets/tickets.component';

export const routes: Routes = [
  { path: '', redirectTo: 'customers', pathMatch: 'full' },
  { path: 'customers', component: CustomersComponent },
  { path: 'leads', component: LeadsComponent },
  { path: 'opportunities', component: OpportunitiesComponent },
  { path: 'tickets', component: TicketsComponent },
];
