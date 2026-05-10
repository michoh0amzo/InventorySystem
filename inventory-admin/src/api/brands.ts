import client from './client'

export const getBrands = () => client.get('/brands')
export const createBrand = (data: { name: string; description?: string }) =>
    client.post('/brands', data)
export const updateBrand = (id: number, data: { name: string; description?: string }) =>
    client.put(`/brands/${id}`, data)
export const deleteBrand = (id: number) => client.delete(`/brands/${id}`)