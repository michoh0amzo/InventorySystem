import client from './client'

export const registerCustomer = (data: {
    name: string
    email: string
    password: string
    phone?: string
    address?: string
}) => client.post('/registration/customer', data)

export const submitSupplierRequest = (data: {
    companyName: string
    contactPerson: string
    email: string
    phone?: string
    address?: string
    message?: string
}) => client.post('/registration/supplier-request', data)

export const getSupplierRequests = () =>
    client.get('/registration/supplier-requests')

export const reviewSupplierRequest = (id: number, data: {
    approved: boolean
    reviewNotes?: string
    portalPassword?: string
}) => client.put(`/registration/supplier-requests/${id}/review`, data)

export const createStaff = (data: {
    username: string
    email: string
    password: string
    role: string
}) => client.post('/registration/staff', data)

export const changePassword = (data: {
    currentPassword: string
    newPassword: string
}) => client.put('/registration/change-password', data)

export const forgotPassword = (email: string) =>
    client.post('/registration/forgot-password', { email })

export const resetPassword = (data: {
    email: string
    token: string
    newPassword: string
}) => client.post('/registration/reset-password', data)