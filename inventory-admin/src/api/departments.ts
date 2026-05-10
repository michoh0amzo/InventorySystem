import client from './client'

export const getDepartments = () => client.get('/departments')
export const createDepartment = (data: { name: string; description?: string }) =>
    client.post('/departments', data)
export const updateDepartment = (id: number, data: { name: string; description?: string }) =>
    client.put(`/departments/${id}`, data)
export const deleteDepartment = (id: number) => client.delete(`/departments/${id}`)