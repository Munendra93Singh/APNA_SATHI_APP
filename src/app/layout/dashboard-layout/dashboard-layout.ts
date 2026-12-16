import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { Footer } from '../footer/footer';
import { Header } from '../header/header';
import { Sidebar } from '../sidebar/sidebar';

@Component({
  selector: 'app-dashboard-layout',
  imports: [RouterOutlet, Header, Sidebar, Footer],
  template: `
    <div class="app-layout">
      <app-sidebar />
      <div class="app-main">
        <app-header />
        <main class="app-content"><router-outlet /></main>
        <app-footer />
      </div>
    </div>
  `
})
export class DashboardLayoutComponent {}
