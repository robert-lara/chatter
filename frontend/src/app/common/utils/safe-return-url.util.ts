const DEFAULT_URL = '/chats';

export function safeReturnUrl(returnUrl: string | undefined): string {
  const isLocalPath = returnUrl !== undefined && returnUrl.startsWith('/') && !returnUrl.startsWith('//');

  return isLocalPath ? returnUrl : DEFAULT_URL;
}
