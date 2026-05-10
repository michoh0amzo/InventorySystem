import client from './client'
import type { Supplier } from '../types'

export const getSuppliers = () =>
    client.get<Supplier[]>('/suppliers')

export const createSupplier = (data: Partial<Supplier>) =>
    client.post<Supplier>('/suppliers', data)

export const updateSupplier = (id: number, data: Partial<Supplier>) =>
    client.put(`/suppliers/${id}`, { id, ...data })

export const deleteSupplier = (id: number) =>
    client.delete(`/suppliers/${id}`)