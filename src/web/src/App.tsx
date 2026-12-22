import { useEffect, useState } from 'react'
import './App.css'

type Expense = { id: number; merchant: string; amount: number; category: string }

const inr = new Intl.NumberFormat('en-IN', { style: 'currency', currency: 'INR' })

export default function App() {
  const [expenses, setExpenses] = useState<Expense[]>([])
  const [error, setError] = useState<string | null>(null)
  const [loading, setLoading] = useState(true)

  useEffect(() => {
    fetch('/api/expenses', { signal: AbortSignal.timeout(8000) })
      .then((r) => {
        if (!r.ok) throw new Error(`HTTP ${r.status}`)
        return r.json() as Promise<Expense[]>
      })
      .then(setExpenses)
      .catch((e: Error) =>
        setError(e.name === 'TimeoutError' ? 'the API did not respond within 8 seconds' : e.message),
      )
      .finally(() => setLoading(false))
  }, [])

  return (
    <main>
      <h1>SpendLens</h1>
      <p className="sub">Your expenses, read from the API at <code>/api/expenses</code></p>

      {loading && <p>Loading…</p>}
      {error && <p className="error">Could not load expenses: {error}</p>}

      {!loading && !error && (
        <table>
          <thead>
            <tr><th>Merchant</th><th>Category</th><th className="num">Amount</th></tr>
          </thead>
          <tbody>
            {expenses.map((e) => (
              <tr key={e.id}>
                <td>{e.merchant}</td>
                <td>{e.category}</td>
                <td className="num">{inr.format(e.amount)}</td>
              </tr>
            ))}
          </tbody>
        </table>
      )}
    </main>
  )
}
