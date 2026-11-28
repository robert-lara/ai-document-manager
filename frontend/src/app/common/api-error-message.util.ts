import { HttpErrorResponse } from '@angular/common/http';
import { ProblemDetails } from './problem-details.model';

export function describeApiError(error: unknown, fallback: string): string {
  if (error instanceof HttpErrorResponse) {
    const problem = error.error as ProblemDetails | null;

    if (problem?.detail) {
      return problem.detail;
    }

    if (error.status === 0) {
      return 'The server cannot be reached. Is the API running?';
    }

    if (error.status === 413) {
      return 'The file is too large.';
    }
  }

  return fallback;
}
