const API_BASE_URL = import.meta.env.VITE_API_URL ?? 'http://localhost:5029/api';

interface ProblemDetails {
  type?: string;
  title?: string;
  status?: number;
  detail?: string;
  errors?: Record<string, string[]>;
}

export class ApiError extends Error {
  status: number;
  detail: string;
  errors?: Record<string, string[]>;

  constructor(problem: ProblemDetails) {
    super(problem.detail ?? problem.title ?? 'An error occurred');
    this.status = problem.status ?? 500;
    this.detail = problem.detail ?? problem.title ?? 'An error occurred';
    this.errors = problem.errors;
  }
}

async function handleResponse<T>(response: Response): Promise<T> {
  if (!response.ok) {
    const problem: ProblemDetails = await response.json().catch(() => ({
      status: response.status,
      title: response.statusText,
    }));
    throw new ApiError(problem);
  }

  if (response.status === 204) {
    return undefined as T;
  }

  return response.json() as Promise<T>;
}

function getHeaders(token?: string | null): HeadersInit {
  const headers: HeadersInit = { 'Content-Type': 'application/json' };
  if (token) {
    headers['Authorization'] = `Bearer ${token}`;
  }
  return headers;
}

export const api = {
  get<T>(path: string, token?: string | null): Promise<T> {
    return fetch(`${API_BASE_URL}${path}`, {
      headers: getHeaders(token),
    }).then(handleResponse<T>);
  },

  post<T>(path: string, body: unknown, token?: string | null): Promise<T> {
    return fetch(`${API_BASE_URL}${path}`, {
      method: 'POST',
      headers: getHeaders(token),
      body: JSON.stringify(body),
    }).then(handleResponse<T>);
  },

  put<T>(path: string, body: unknown, token?: string | null): Promise<T> {
    return fetch(`${API_BASE_URL}${path}`, {
      method: 'PUT',
      headers: getHeaders(token),
      body: JSON.stringify(body),
    }).then(handleResponse<T>);
  },

  delete<T>(path: string, token?: string | null): Promise<T> {
    return fetch(`${API_BASE_URL}${path}`, {
      method: 'DELETE',
      headers: getHeaders(token),
    }).then(handleResponse<T>);
  },
};
