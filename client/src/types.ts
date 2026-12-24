export interface PurchaseRequest {
  id: number
  title: string
  requestedBy: string
  status: 'Draft' | 'Submitted' | 'Approved' | 'Rejected'
  total: number
}

export interface PagedResult<T> {
  items: T[]
  page: number
  pageSize: number
  totalCount: number
}

export interface CreatePurchaseRequest {
  title: string
  requestedBy: string
  lineItems: { description: string; quantity: number; unitPrice: number }[]
}