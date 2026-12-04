/**
 * Thin fetch wrapper around the CMSEngineV2 backend's `/api/*` controllers.
 * Requests go through the Next.js rewrite proxy (see next.config.ts), so they're
 * same-origin from the browser's perspective - no CORS/credentials config needed here.
 */

interface ApiEnvelope<T> {
  success: boolean;
  data: T;
  message?: string;
}

interface ApiPagedEnvelope<T> extends ApiEnvelope<T[]> {
  total: number;
  page: number;
  pageSize: number;
}

export class ApiError extends Error {
  constructor(
    message: string,
    public status: number,
  ) {
    super(message);
    this.name = "ApiError";
  }
}

async function request<T>(path: string, init?: RequestInit): Promise<T> {
  const response = await fetch(path, {
    ...init,
    headers: {
      "Content-Type": "application/json",
      ...init?.headers,
    },
    credentials: "include",
  });

  const body = (await response.json().catch(() => null)) as ApiEnvelope<T> | null;

  if (!response.ok || !body || body.success === false) {
    throw new ApiError(
      body?.message ?? `Request to ${path} failed with ${response.status}`,
      response.status,
    );
  }

  return body.data;
}

export function apiGet<T>(path: string, params?: Record<string, string | number | undefined>): Promise<T> {
  const query = params
    ? "?" +
      Object.entries(params)
        .filter(([, value]) => value !== undefined && value !== "")
        .map(([key, value]) => `${encodeURIComponent(key)}=${encodeURIComponent(String(value))}`)
        .join("&")
    : "";
  return request<T>(`${path}${query}`);
}

export async function apiGetPaged<T>(
  path: string,
  params?: Record<string, string | number | undefined>,
): Promise<{ items: T[]; total: number; page: number; pageSize: number }> {
  const query = params
    ? "?" +
      Object.entries(params)
        .filter(([, value]) => value !== undefined && value !== "")
        .map(([key, value]) => `${encodeURIComponent(key)}=${encodeURIComponent(String(value))}`)
        .join("&")
    : "";
  const response = await fetch(`${path}${query}`, { credentials: "include" });
  const body = (await response.json().catch(() => null)) as ApiPagedEnvelope<T> | null;
  if (!response.ok || !body || body.success === false) {
    throw new ApiError(body?.message ?? `Request to ${path} failed with ${response.status}`, response.status);
  }
  return { items: body.data, total: body.total, page: body.page, pageSize: body.pageSize };
}

export function apiPost<T>(path: string, payload?: unknown): Promise<T> {
  return request<T>(path, {
    method: "POST",
    body: payload !== undefined ? JSON.stringify(payload) : undefined,
  });
}
