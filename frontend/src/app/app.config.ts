import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { ApplicationConfig, provideBrowserGlobalErrorListeners } from '@angular/core';
import { provideRouter, withComponentInputBinding } from '@angular/router';
import { requestHeaderInterceptor } from './common/interceptors/request-header.interceptor';
import { unauthorizedInterceptor } from './common/interceptors/unauthorized.interceptor';
import { routes } from './app.route';

export const appConfig: ApplicationConfig = {
  providers: [
    provideBrowserGlobalErrorListeners(),
    provideRouter(routes, withComponentInputBinding()),
    provideHttpClient(withInterceptors([requestHeaderInterceptor, unauthorizedInterceptor])),
  ]
};
