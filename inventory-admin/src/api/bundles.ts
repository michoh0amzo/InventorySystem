import client from './client'

export const getBundles = () =>
    client.get('/bundles')

export const getActiveBundles = () =>
    client.get('/bundles/active')

export const createBundle = (data: any) =>
    client.post('/bundles', data)

export const updateBundle = (id: number, data: any) =>
    client.put(`/bundles/${id}`, data)

export const toggleBundle = (id: number) =>
    client.put(`/bundles/${id}/toggle`)

export const deleteBundle = (id: number) =>
    client.delete(`/bundles/${id}`)