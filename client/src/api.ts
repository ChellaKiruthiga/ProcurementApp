import type { PagedResult, PurchaseRequest } from './types'

export async function listRequests(
  page: number, signal?: AbortSignal,
): Promise<PagedResult<PurchaseRequest>> {
  const response = await fetch(`/api/purchase-requests?page=${page}&pageSize=10`, { signal })
  if (!response.ok) throw new Error(`Request failed: ${response.status}`)
  return response.json()
}