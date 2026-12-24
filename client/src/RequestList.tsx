import { useEffect, useState } from 'react'
import { listRequests } from './api'
import type { PagedResult, PurchaseRequest } from './types'

export function RequestList() {
  const [result, setResult] = useState<PagedResult<PurchaseRequest> | null>(null)
  const [error, setError] = useState<string | null>(null)

  useEffect(() => {
    const controller = new AbortController()
    listRequests(1, controller.signal)
      .then(setResult)
      .catch((e: Error) => {
        if (!controller.signal.aborted) setError(e.message)
      })
    return () => controller.abort()
  }, [])

  if (error) return <p>Could not load requests: {error}</p>
  if (!result) return <p>Loading...</p>

  return (
    <table>
      <thead>
        <tr><th>Title</th><th>Requested by</th><th>Status</th><th>Total</th></tr>
      </thead>
      <tbody>
        {result.items.map((r) => (
          <tr key={r.id}>
            <td>{r.title}</td>
            <td>{r.requestedBy}</td>
            <td>{r.status}</td>
            <td>{r.total.toFixed(2)}</td>c        
          </tr>
        ))}
      </tbody>
    </table>
  )
}