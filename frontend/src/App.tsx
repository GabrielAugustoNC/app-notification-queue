import { useState } from 'react'
import { publishNotification } from './api'
import type { Notification, NotificationRequest, NotificationType } from './types'

const TYPE_LABELS: Record<NotificationType, string> = {
  'order.created':    'order',
  'payment.approved': 'payment',
  'alert':            'alert',
}

const TYPE_BADGE: Record<NotificationType, string> = {
  'order.created':    'badge badge-order',
  'payment.approved': 'badge badge-payment',
  'alert':            'badge badge-alert',
}

const INITIAL: NotificationRequest = {
  type:      'order.created',
  title:     '',
  body:      '',
  recipient: '',
}

export default function App() {
  const [form, setForm]           = useState<NotificationRequest>(INITIAL)
  const [sent, setSent]           = useState<Notification[]>([])
  const [loading, setLoading]     = useState(false)
  const [toast, setToast]         = useState<string | null>(null)
  const [error, setError]         = useState<string | null>(null)

  function showToast(msg: string) {
    setToast(msg)
    setTimeout(() => setToast(null), 2500)
  }

  async function handleSubmit(e: React.FormEvent) {
    e.preventDefault()
    setError(null)
    setLoading(true)
    try {
      const notification = await publishNotification(form)
      setSent(prev => [notification, ...prev])
      setForm(INITIAL)
      showToast('Notification published!')
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Unknown error')
    } finally {
      setLoading(false)
    }
  }

  return (
    <>
      <div style={{ maxWidth: 680, margin: '0 auto' }}>
        <h1>Notification Queue</h1>
        <p className="subtitle">
          Publish events to RabbitMQ — the consumer processes them in the background.
        </p>

        {/* Publisher form */}
        <div className="card">
          <h2>Publish notification</h2>
          <form onSubmit={handleSubmit}>
            <div className="form-grid">

              <label>
                Type
                <select
                  value={form.type}
                  onChange={e => setForm(f => ({ ...f, type: e.target.value as NotificationType }))}
                >
                  <option value="order.created">order.created</option>
                  <option value="payment.approved">payment.approved</option>
                  <option value="alert">alert</option>
                </select>
              </label>

              <label>
                Recipient
                <input
                  required
                  placeholder="user@example.com"
                  value={form.recipient}
                  onChange={e => setForm(f => ({ ...f, recipient: e.target.value }))}
                />
              </label>

              <label className="full">
                Title
                <input
                  required
                  placeholder="e.g. Order #1234 confirmed"
                  value={form.title}
                  onChange={e => setForm(f => ({ ...f, title: e.target.value }))}
                />
              </label>

              <label className="full">
                Body (optional)
                <textarea
                  placeholder="Additional details…"
                  value={form.body}
                  onChange={e => setForm(f => ({ ...f, body: e.target.value }))}
                />
              </label>

            </div>

            {error && (
              <p style={{ color: '#f87171', fontSize: '0.85rem', marginTop: '0.75rem' }}>
                {error}
              </p>
            )}

            <button type="submit" disabled={loading}>
              {loading ? 'Publishing…' : 'Publish'}
            </button>
          </form>
        </div>

        {/* Published list */}
        <div className="card">
          <h2>Published this session ({sent.length})</h2>
          {sent.length === 0 ? (
            <p className="empty">No notifications published yet.</p>
          ) : (
            <ul className="notification-list">
              {sent.map(n => (
                <li key={n.id} className="notification-item">
                  <div className="row">
                    <span className="title">{n.title}</span>
                    <span className={TYPE_BADGE[n.type]}>{TYPE_LABELS[n.type]}</span>
                  </div>
                  {n.body && <span className="body">{n.body}</span>}
                  <span className="meta">
                    → {n.recipient} · {new Date(n.createdAt).toLocaleTimeString()}
                  </span>
                </li>
              ))}
            </ul>
          )}
        </div>
      </div>

      {toast && <div className="toast">{toast}</div>}
    </>
  )
}
