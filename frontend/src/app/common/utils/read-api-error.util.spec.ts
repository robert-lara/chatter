import { HttpErrorResponse } from '@angular/common/http';
import { readApiError } from './read-api-error.util';

describe('readApiError', () => {
  const fail = (status: number, error: unknown = null) => new HttpErrorResponse({ status, error });

  it('should say when the server cannot be reached', () => {
    expect(readApiError(fail(0), 'fallback')).toContain('Cannot reach the server');
  });

  it('should explain rate limiting', () => {
    expect(readApiError(fail(429), 'fallback')).toContain('Too many tries');
  });

  it('should prefer the first validation message', () => {
    expect(readApiError(fail(400, { errors: { Title: ['Too short', 'Other'] } }), 'fallback')).toBe('Too short');
  });

  it('should use the problem title when there is one', () => {
    expect(readApiError(fail(502, { title: 'Anthropic is down' }), 'fallback')).toBe('Anthropic is down');
  });

  it('should use a calm message for a server error without details', () => {
    expect(readApiError(fail(500), 'fallback')).toContain('went wrong on the server');
  });

  it('should fall back for anything else', () => {
    expect(readApiError(fail(404), 'Could not find it.')).toBe('Could not find it.');
  });
});
