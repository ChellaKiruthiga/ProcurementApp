import { useState } from 'react'
import { CreateRequestForm } from './CreateRequestForm'
import { RequestList } from './RequestList'

export default function App() {
  const [refreshKey, setRefreshKey] = useState(0)

  return (
    <main>
      <h1>Purchase Requests</h1>
      <CreateRequestForm onCreated={() => setRefreshKey((k) => k + 1)} />
      <RequestList key={refreshKey} />
    </main>
  )
}