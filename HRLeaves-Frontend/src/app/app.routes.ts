import { Routes } from '@angular/router';

export const routes: Routes = [
    { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
  {
    path: 'dashboard',
    loadComponent: () => import('./components/dashboard/dashboard').then(m => m.DashboardComponent)
  },
  {
    path: 'apply',
    loadComponent: () => import('./components/apply-leave/apply-leave').then(m => m.ApplyLeaveComponent)
  },
  {
    path: 'approval',
    loadComponent: () => import('./components/leave-approval/leave-approval').then(m => m.LeaveApprovalComponent)
  },
  {
    path: 'leave-types',
    loadComponent: () => import('./components/leave-types/leave-types').then(m => m.LeaveTypesComponent)
  },
  {
    path: 'settlements',
    loadComponent: () => import('./components/leave-settlements/leave-settlements').then(m => m.LeaveSettlementsComponent)
  },
  { path: '**', redirectTo: 'dashboard' }
];
