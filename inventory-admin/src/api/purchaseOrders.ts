import client from './client'
import type { PurchaseOrder } from '../types'

export const getPurchaseOrders = () =>
    client.get<PurchaseOrder[]>('/purchaseorders')

export const createPurchaseOrder = (data: {
    supplierId?: number
    notes?: string
    items: { productId: number; quantity: number; costPrice: number }[]
}) => client.post<PurchaseOrder>('/purchaseorders', data)

export const receivePurchaseOrder = (id: number) =>
    client.put(`/purchaseorders/${id}/receive`)

export const cancelPurchaseOrder = (id: number) =>
    client.delete(`/purchaseorders/${id}`)