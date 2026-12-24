import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { tap } from 'rxjs';
import { AccountSession } from './account-session';
import { API_BASE_URL } from './api-base-url';

// Allow only the Cognito operations at this stage. Public and unrecognized paths stay anonymous.
const accountRoutes: Record<string, RegExp[]> = {
  GET: [
    /^\/me$/,
    /^\/users(?:\/[^/]+\/name)?$/,
    /^\/locations\/[^/]+\/tables\/all$/,
    /^\/reservations(?:\/[^/]+(?:\/(?:invite-token|guest-session-id))?)?$/,
    /^\/orders(?:\/[^/]+)?$/,
    /^\/guest\/groups\/[^/]+\/sessions$/,
    /^\/reports(?:\/(?:generate|download))?$/,
    /^\/notifications$/,
  ],
  POST: [
    /^\/reservations$/,
    /^\/orders(?:\/[^/]+\/(?:submit|unsubmit))?$/,
    /^\/guest\/groups\/[^/]+\/submit$/,
  ],
  PUT: [
    /^\/me(?:\/(?:change-password|profile-image))?$/,
    /^\/(?:locations|tables|dishes|orders)\/[^/]+$/,
    /^\/(?:reservations|feedback)$/,
  ],
  PATCH: [
    /^\/reservations\/[^/]+\/(?:status|table)$/,
    /^\/reservations\/[^/]+\/order\/(?:confirmations|cancellations)\/[^/]+$/,
    /^\/notifications\/[^/]+\/read$/,
  ],
  DELETE: [
    /^\/(?:locations|tables|dishes|orders)\/[^/]+$/,
    /^\/locations\/[^/]+\/dishes\/[^/]+$/,
    /^\/reservations$/,
    /^\/guest\/groups\/[^/]+\/sessions\/[^/]+$/,
  ],
};

export const accountInterceptor: HttpInterceptorFn = (request, next) => {
  const base = new URL(inject(API_BASE_URL), document.baseURI);
  const url = new URL(request.url, document.baseURI);
  const stage = base.pathname.replace(/\/+$/, '');
  if (url.origin !== base.origin || !url.pathname.startsWith(stage + '/')) {
    return next(request);
  }

  const path = url.pathname.slice(stage.length);
  const account = accountRoutes[request.method]?.some((pattern) => pattern.test(path));
  const guest = /^\/guest\/sessions\/[^/]+(?:\/(?:menu|dishes|submit))?$/.test(path);
  const session = inject(AccountSession);
  const token = session.idToken;
  const generation = session.sessionGeneration;
  const outgoing =
    account && token
      ? request.clone({ setHeaders: { Authorization: 'Bearer ' + token } })
      : request;

  return next(outgoing).pipe(
    tap({
      error: (error: HttpErrorResponse) => {
        if (error.status === 401 && account && token === session.idToken) {
          session.expire();
        } else if (error.status === 401 && guest) {
          session.notice.set('Please reopen your invitation to continue.');
        } else if (error.status === 403 && (!account || generation === session.sessionGeneration)) {
          session.notice.set('You do not have permission to perform this action.');
        }
      },
    }),
  );
};
