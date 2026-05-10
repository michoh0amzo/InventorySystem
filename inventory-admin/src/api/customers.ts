import client from './client'
import type { Customer, Order } from '../types'

export const getCustomers = () =>
    client.get<Customer[]>('/customers')

export const getCustomer = (id: number) =>
    client.get<Customer>(`/customers/${id}`)

export const getCustomerOrders = (id: number) =>
    client.get<Order[]>(`/customers/${id}/orders`)

export const createCustomer = (data: Partial<Customer>) =>
    client.post<Customer>('/customers', data)

export const updateCustomer = (id: number, data: Partial<Customer>) =>
    client.put(`/customers/${id}`, { id, ...data })