export function getErrorMessage(err: any): string {
  if (err?.status === 0) {
    return 'Cannot reach the server. Make sure the API is running.';
  }
  return err?.error?.message ?? 'Something went wrong. Please try again.';
}
