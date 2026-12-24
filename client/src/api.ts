import type { CreatePurchaseRequest, PagedResult, PurchaseRequest } from './types'

export async function listRequests(
  page: number, signal?: AbortSignal,
): Promise<PagedResult<PurchaseRequest>> {
  const response = await fetch(`/api/purchase-requests?page=${page}&pageSize=10`, { signal })
  if (!response.ok) throw new Error(`Request failed: ${response.status}`)
  return response.json()
}

export async function createRequest(data: CreatePurchaseRequest): Promise<PurchaseRequest> {
  const response = await fetch('/api/purchase-requests', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(data),
  })
  if (!response.ok) {
    const problem = await response.json().catch(() => null)
    throw new Error(problem?.detail ?? problem?.title ?? `Request failed: ${response.status}`)
  }
  return response.json()
}