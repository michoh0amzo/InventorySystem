import client from './client'
import type { Product, PagedResult, BarcodeCheckResult } from '../types'

export const getProducts = (params?: {
    search?: string
    categoryId?: number
    supplierId?: number
    page?: number
    pageSize?: number
}) => client.get<PagedResult<Product>>('/products', { params })

export const getProduct = (id: number) =>
    client.get<Product>(`/products/${id}`)

export const createProduct = (data: Partial<Product>) =>
    client.post<Product>('/products', data)

export const updateProduct = (id: number, data: Partial<Product>) =>
    client.put<Product>(`/products/${id}`, { id, ...data })

export const deleteProduct = (id: number) =>
    client.delete(`/products/${id}`)

export const getLowStock = () =>
    client.get<Product[]>('/products/low-stock')

export const checkBarcode = (code: string) =>
    client.get<BarcodeCheckResult>(`/products/barcode/${code}/check`)

export const registerByBarcode = (data: {
    barcode: string
    name: string
    description?: string
    price: number
    initialStock: number
    lowStockThreshold: number
    sku?: string
    categoryId?: number
    supplierId?: number
}) => client.post<Product>('/products/barcode/register', data)