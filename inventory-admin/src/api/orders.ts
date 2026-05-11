import client from './client'
import type { Order, StockMovement } from '../types'

export const getOrders = () =>
    client.get<Order[]>('/orders')

export const getOrder = (id: number) =>
    client.get<Order>(`/orders/${id}`)

export const createOrder = (data: {
    customerId?: number
    customerName?: string
    items: { productId: number; quantity: number }[]
}) => client.post<Order>('/orders', data)

export const fulfilOrder = (id: number) =>
    client.put(`/orders/${id}/fulfil`)

export const cancelOrder = (id: number) =>
    client.delete(`/orders/${id}`)

export const getStockMovements = (productId?: number) =>
    client.get<StockMovement[]>('/orders/stock-movements', {
        params: productId ? { productId } : undefined
    })

export const downloadInvoice = async (id: number) => {
    const token = localStorage.getItem('token')
    const res = await fetch(`https://localhost:7219/api/orders/${id}/invoice`, {
        headers: { 'Authorization': `Bearer ${token}` }
    })
    const blob = await res.blob()
    const url = URL.createObjectURL(blob)
    const a = document.createElement('a')
    a.href = url
    a.download = `Invoice-${id}.pdf`
    a.click()
    URL.revokeObjectURL(url)
}