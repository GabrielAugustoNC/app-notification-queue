export type NotificationType = 'order.created' | 'payment.approved' | 'alert'

export interface Notification {
  id: string
  type: NotificationType
  title: string
  body: string
  recipient: string
  createdAt: string
}

export interface NotificationRequest {
  type: NotificationType
  title: string
  body: string
  recipient: string
}
