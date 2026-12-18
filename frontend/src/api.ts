import type { Notification, NotificationRequest } from './types'

const BASE = '/notifications'

export async function publishNotification(req: NotificationRequest): Promise<Notification> {
  const res = await fetch(BASE, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(req),
  })

  if (!res.ok) {
    const text = await res.text()
    throw new Error(text || `HTTP ${res.status}`)
  }

  return res.json() as Promise<Notification>
}
