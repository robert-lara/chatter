import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { MainNavComponent } from './common/components/main-nav.component';

@Component({
  imports: [RouterOutlet, MainNavComponent],
  selector: 'app-root',
  template: `
    <app-main-nav />
    <router-outlet />
  `,
})
export class App {}
