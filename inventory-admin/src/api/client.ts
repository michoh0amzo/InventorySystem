import axios from 'axios'

const client = axios.create({
    // Set VITE_API_URL for deployments outside local development.
    baseURL: import.meta.env.VITE_API_URL || 'https://localhost:7219/api'
})

client.interceptors.request.use((config) => {
    const token = localStorage.getItem('token')
    if (token) {
        config.headers.Authorization = `Bearer ${token}`
    }
    return config
})

client.interceptors.response.use(
    (response) => response,
    (error) => {
        if (error.response?.status === 401) {
            localStorage.removeItem('token')
            localStorage.removeItem('user')
            window.location.href = '/login'
        }
        return Promise.reject(error)
    }
)

export default client