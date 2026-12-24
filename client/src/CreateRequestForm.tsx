import { useState } from 'react'
import { createRequest } from './api'

export function CreateRequestForm({ onCreated }: { onCreated: () => void }) {
  const [title, setTitle] = useState('')
  const [requestedBy, setRequestedBy] = useState('')
  const [description, setDescription] = useState('')
  const [quantity, setQuantity] = useState('1')
  const [unitPrice, setUnitPrice] = useState('')
  const [error, setError] = useState<string | null>(null)
  const [saving, setSaving] = useState(false)

  async function handleSubmit() {
    setSaving(true)
    setError(null)
    try {
      await createRequest({
        title,
        requestedBy,
        lineItems: [{ description, quantity: Number(quantity), unitPrice: Number(unitPrice) }],
      })
      setTitle('')
      setDescription('')
      setQuantity('1')
      setUnitPrice('')
      onCreated()
    } catch (e) {
      setError(e instanceof Error ? e.message : 'Something went wrong')
    } finally {
      setSaving(false)
    }
  }

  return (
    <form onSubmit={(e) => { e.preventDefault(); handleSubmit() }}>
      <label>Title <input value={title} onChange={(e) => setTitle(e.target.value)} required /></label>
      <label>Requested by <input value={requestedBy} onChange={(e) => setRequestedBy(e.target.value)} required /></label>
      <label>Item <input value={description} onChange={(e) => setDescription(e.target.value)} required /></label>   
      <label>Quantity <input type="number" min="1" value={quantity} onChange={(e) => setQuantity(e.target.value)} required /></label>
      <label>Unit price <input type="number" min="0" step="0.01" value={unitPrice} onChange={(e) => setUnitPrice(e.target.value)} required /></label>
      <button disabled={saving}>{saving ? 'Saving...' : 'Create request'}</button>
      {error && <p role="alert">{error}</p>}
    </form>
  )

  //write the Quantity and Unit price inputs. Copy the pattern and add type="number". Quantity also needs min="1", and price needs min="0" and step="0.01".

}