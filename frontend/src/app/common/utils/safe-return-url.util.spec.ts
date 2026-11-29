import { safeReturnUrl } from './safe-return-url.util';

describe('safeReturnUrl', () => {
  it('should keep a local path', () => {
    expect(safeReturnUrl('/chats/1')).toBe('/chats/1');
  });

  it('should fall back when there is no return url', () => {
    expect(safeReturnUrl(undefined)).toBe('/chats');
  });

  it('should refuse other sites', () => {
    expect(safeReturnUrl('https://evil.example')).toBe('/chats');
    expect(safeReturnUrl('//evil.example')).toBe('/chats');
  });
});
