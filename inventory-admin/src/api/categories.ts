import client from './client'
import type { Category } from '../types'

export const getCategories = () =>
    client.get<Category[]>('/categories')

export const createCategory = (data: Partial<Category>) =>
    client.post<Category>('/categories', data)

export const updateCategory = (id: number, data: Partial<Category>) =>
    client.put(`/categories/${id}`, { id, ...data })

export const deleteCategory = (id: number) =>
    client.delete(`/categories/${id}`)