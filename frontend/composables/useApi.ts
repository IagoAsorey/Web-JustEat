/**
 * Base URL de la API (NUXT_PUBLIC_API_BASE o http://localhost:5286 por defecto).
 */
export function useApi() {
  const config = useRuntimeConfig()
  const apiBase = (config.public.apiBase as string).replace(/\/$/, '')

  const apiUrl = (path: string) => {
    const p = path.startsWith('/') ? path : `/${path}`
    return `${apiBase}${p}`
  }

  const apiFetch = (path: string, init?: RequestInit) => {
    const headers = new Headers(init?.headers)
    if (init?.body != null && !headers.has('Content-Type')) {
      headers.set('Content-Type', 'application/json')
    }
    return fetch(apiUrl(path), { ...init, headers })
  }

  return { apiBase, apiUrl, apiFetch }
}
