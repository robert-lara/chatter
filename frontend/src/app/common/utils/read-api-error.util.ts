import { HttpErrorResponse } from '@angular/common/http';

const SERVER_ERROR_STATUS = 500;
const TOO_MANY_REQUESTS_STATUS = 429;

export function readApiError(error: HttpErrorResponse, fallback: string): string {
  if (error.status === 0) {
    return 'Cannot reach the server. Check your connection and try again.';
  }

  if (error.status === TOO_MANY_REQUESTS_STATUS) {
    return 'Too many tries. Wait a minute and try again.';
  }

  const fieldErrors = error.error?.errors as Record<string, string[]> | undefined;
  const firstFieldError = fieldErrors ? Object.values(fieldErrors).flat()[0] : undefined;
  const title = error.error?.title as string | undefined;

  if (firstFieldError ?? title) {
    return (firstFieldError ?? title)!;
  }

  return error.status >= SERVER_ERROR_STATUS ? 'Something went wrong on the server. Try again in a moment.' : fallback;
}
