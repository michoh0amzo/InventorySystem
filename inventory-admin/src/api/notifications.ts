import client from './client'

export const getUnreadNotifications = () =>
    client.get('/notifications/unread')

export const getNotificationCount = () =>
    client.get('/notifications/count')

export const markAsRead = (id: number) =>
    client.put(`/notifications/${id}/read`)

export const markAllAsRead = () =>
    client.put('/notifications/read-all')

export const restockFromNotification = (id: number, data: {
    quantity: number
    supplierId?: number | null
}) => client.post(`/notifications/${id}/restock`, data)