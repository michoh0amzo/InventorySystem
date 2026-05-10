import client from './client'

export const getPromotions = () =>
    client.get('/promotions')

export const getActivePromotions = () =>
    client.get('/promotions/active')

export const createPromotion = (data: any) =>
    client.post('/promotions', data)

export const updatePromotion = (id: number, data: any) =>
    client.put(`/promotions/${id}`, data)

export const deletePromotion = (id: number) =>
    client.delete(`/promotions/${id}`)