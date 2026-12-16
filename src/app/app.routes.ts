import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth.guard';
import { adminGuard } from './core/guards/admin.guard';

export const routes: Routes = [
  {
    path: '',
    loadComponent: () => import('./layout/public-layout/public-layout').then(m => m.PublicLayoutComponent),
    children: [
      { path: '', pathMatch: 'full', loadComponent: () => import('./features/public-pages/public-home').then(m => m.PublicHome) },
      { path: 'about', loadComponent: () => import('./features/public-pages/public-information-page').then(m => m.PublicInformationPage), data: { title: 'About APNA SATHI', description: 'A voice-first personal assistant designed to help people manage everyday life tasks, money and reminders with clear confirmation before actions.' } },
      { path: 'features', loadComponent: () => import('./features/public-pages/public-information-page').then(m => m.PublicInformationPage), data: { title: 'Features', description: 'Explore the assistant, personal ledger, reminders and personal context. Availability depends on the enabled service providers and account features.' } },
      { path: 'how-it-works', loadComponent: () => import('./features/public-pages/public-information-page').then(m => m.PublicInformationPage), data: { title: 'How it works', description: 'Speak or type, review the interpreted request, and confirm before an action is saved. Financial actions require an explicit approval step.' } },
      { path: 'voice-demo', loadComponent: () => import('./features/public-pages/public-information-page').then(m => m.PublicInformationPage), data: { title: 'Voice demo', description: 'A live voice demo is not enabled in this environment. Speech provider configuration and evaluation are still required.' } },
      { path: 'login', loadComponent: () => import('./features/auth/login/login').then(m => m.Login) },
      { path: 'register', loadComponent: () => import('./features/auth/register/register').then(m => m.Register) },
      { path: 'forgot-password', loadComponent: () => import('./features/public-pages/public-information-page').then(m => m.PublicInformationPage), data: { title: 'Forgot password', description: 'Password recovery is not available yet. Do not share your password or authentication codes with anyone.' } },
      { path: 'privacy', loadComponent: () => import('./features/public-pages/public-information-page').then(m => m.PublicInformationPage), data: { title: 'Privacy policy', description: 'The privacy policy is being prepared. This application does not claim that legal review or production privacy controls are complete.' } },
      { path: 'terms', loadComponent: () => import('./features/public-pages/public-information-page').then(m => m.PublicInformationPage), data: { title: 'Terms of service', description: 'Terms of service are being prepared and require review before public launch.' } },
      { path: 'support', loadComponent: () => import('./features/public-pages/public-information-page').then(m => m.PublicInformationPage), data: { title: 'Support', description: 'Support ticket submission is not available yet. The public support workflow has not been connected to an API.' } },
    ]
  },
  {
    path: 'app',
    loadComponent: () => import('./layout/dashboard-layout/dashboard-layout').then(m => m.DashboardLayoutComponent),
    canActivate: [authGuard],
    canActivateChild: [authGuard],
    children: [
      { path: '', pathMatch: 'full', redirectTo: 'dashboard' },
      { path: 'dashboard', loadComponent: () => import('./features/dashboard/dashboard').then(m => m.Dashboard) },
      { path: 'assistant', loadComponent: () => import('./features/ai-assistant/ai-assistant').then(m => m.AiAssistant) },
      { path: 'ledger', loadComponent: () => import('./features/household/household').then(m => m.Household) },
      { path: 'transactions', loadComponent: () => import('./features/household/household').then(m => m.Household) },
      { path: 'loans', loadComponent: () => import('./features/loans/loans').then(m => m.Loans) },
      { path: 'reminders', loadComponent: () => import('./features/user-pages/user-module-page').then(m => m.UserModulePage), data: { title: 'Reminders', description: 'Reminder APIs are available; a dedicated reminder management screen is not implemented yet.' } },
      { path: 'tasks', loadComponent: () => import('./features/user-pages/user-module-page').then(m => m.UserModulePage), data: { title: 'Tasks', description: 'Task APIs are available; a dedicated task management screen is not implemented yet.' } },
      { path: 'contacts', loadComponent: () => import('./features/user-pages/user-module-page').then(m => m.UserModulePage), data: { title: 'Contacts', description: 'Contact management and its API are not implemented yet.' } },
      { path: 'memory', loadComponent: () => import('./features/user-pages/user-module-page').then(m => m.UserModulePage), data: { title: 'Personal memory', description: 'Personal memory APIs exist; a dedicated memory management screen is not implemented yet.' } },
      { path: 'reports', loadComponent: () => import('./features/user-pages/user-module-page').then(m => m.UserModulePage), data: { title: 'Reports', description: 'Reports and export views are not implemented yet.' } },
      { path: 'farmer', loadComponent: () => import('./features/farmer/farmer').then(m => m.Farmer) },
      { path: 'jobs', loadComponent: () => import('./features/jobs/jobs').then(m => m.Jobs) },
      { path: 'schemes', loadComponent: () => import('./features/government-schemes/government-schemes').then(m => m.GovernmentSchemes) },
      { path: 'local-services', loadComponent: () => import('./features/local-services/local-services').then(m => m.LocalServices) },
      { path: 'family', loadComponent: () => import('./features/user-pages/user-module-page').then(m => m.UserModulePage), data: { title: 'Family circle', description: 'Family membership APIs are available; a dedicated family management screen is not implemented yet.' } },
      { path: 'documents', loadComponent: () => import('./features/user-pages/user-module-page').then(m => m.UserModulePage), data: { title: 'Documents', description: 'Document management APIs are available; secure upload and a dedicated document screen are not implemented yet.' } },
      { path: 'profile', loadComponent: () => import('./features/profile/profile').then(m => m.Profile) },
      { path: 'settings', loadComponent: () => import('./features/user-pages/user-module-page').then(m => m.UserModulePage), data: { title: 'Settings', description: 'Account settings are not implemented yet.' } },
    ]
  },
  {
    path: 'admin',
    loadComponent: () => import('./layout/admin-layout/admin-layout').then(m => m.AdminLayoutComponent),
    canActivateChild: [adminGuard],
    children: [
      { path: '', pathMatch: 'full', redirectTo: 'dashboard' },
      { path: 'dashboard', loadComponent: () => import('./features/admin/admin-dashboard').then(m => m.AdminDashboard) },
      { path: 'users', loadComponent: () => import('./features/admin/admin-users').then(m => m.AdminUsers) },
      { path: 'roles', loadComponent: () => import('./features/admin/admin-section-page').then(m => m.AdminSectionPage), data: { title: 'Roles and permissions', description: 'Role assignment and role listing are available. Fine-grained permission management is not implemented yet.', endpoint: 'roles' } },
      { path: 'permissions', loadComponent: () => import('./features/admin/admin-section-page').then(m => m.AdminSectionPage), data: { title: 'Permissions', description: 'Fine-grained permissions and policy management are not implemented yet.' } },
      { path: 'content', loadComponent: () => import('./features/admin/admin-section-page').then(m => m.AdminSectionPage), data: { title: 'Content management', description: 'Public content, FAQ, announcement and language management are not implemented yet.' } },
      { path: 'jobs', loadComponent: () => import('./features/admin/admin-section-page').then(m => m.AdminSectionPage), data: { title: 'Jobs management', description: 'Job moderation queues and approve/reject actions are not implemented yet.' } },
      { path: 'services', loadComponent: () => import('./features/admin/admin-section-page').then(m => m.AdminSectionPage), data: { title: 'Local services management', description: 'Service-provider review, complaints and moderation actions are not implemented yet.' } },
      { path: 'schemes', loadComponent: () => import('./features/admin/admin-section-page').then(m => m.AdminSectionPage), data: { title: 'Government schemes management', description: 'Scheme editing, source verification workflow and publishing are not implemented yet.' } },
      { path: 'farmer', loadComponent: () => import('./features/admin/admin-section-page').then(m => m.AdminSectionPage), data: { title: 'Farmer data management', description: 'Crop and mandi reference data management and provider monitoring are not implemented yet.' } },
      { path: 'ai-monitoring', loadComponent: () => import('./features/admin/admin-section-page').then(m => m.AdminSectionPage), data: { title: 'AI and voice monitoring', description: 'Provider health, latency, request failure, usage and cost monitoring are not implemented yet.' } },
      { path: 'support', loadComponent: () => import('./features/admin/admin-section-page').then(m => m.AdminSectionPage), data: { title: 'Complaints and support', description: 'Support ticket assignment, resolution and abuse-report workflows are not implemented yet.' } },
      { path: 'notifications', loadComponent: () => import('./features/admin/admin-section-page').then(m => m.AdminSectionPage), data: { title: 'Notifications management', description: 'Notification templates and delivery monitoring are not implemented yet.' } },
      { path: 'system', loadComponent: () => import('./features/admin/admin-section-page').then(m => m.AdminSectionPage), data: { title: 'System management', description: 'System health dashboard, integration status and configuration management are not implemented yet.' } },
      { path: 'audit-logs', loadComponent: () => import('./features/admin/admin-section-page').then(m => m.AdminSectionPage), data: { title: 'Administrative audit logs', description: 'Review recorded administrator account and role changes.', endpoint: 'audit-logs' } },
    ]
  },
  { path: 'dashboard', pathMatch: 'full', redirectTo: 'app/dashboard' },
  { path: 'assistant', pathMatch: 'full', redirectTo: 'app/assistant' },
  { path: 'household', pathMatch: 'full', redirectTo: 'app/ledger' },
  { path: 'farmer', pathMatch: 'full', redirectTo: 'app/farmer' },
  { path: 'jobs', pathMatch: 'full', redirectTo: 'app/jobs' },
  { path: 'government-schemes', pathMatch: 'full', redirectTo: 'app/schemes' },
  { path: 'local-services', pathMatch: 'full', redirectTo: 'app/local-services' },
  { path: 'profile', pathMatch: 'full', redirectTo: 'app/profile' },
  { path: '**', redirectTo: '' }
];
