import client from './client'

export const registerSupplierAccount = (data: {
    username: string
    email: string
    password: string
    supplierId: number
}) => client.post('/supplier-portal/register', data)

export const getMyOrders = () =>
    client.get('/supplier-portal/my-orders')

export const confirmOrder = (id: number, data: {
    confirmed: boolean
    estimatedDeliveryDate?: string
    supplierNotes?: string
}) => client.put(`/supplier-portal/my-orders/${id}/confirm`, data)