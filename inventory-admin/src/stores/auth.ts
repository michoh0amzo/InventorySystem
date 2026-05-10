import { defineStore } from 'pinia'
import { ref, computed } from 'vue'
import type { AuthResponse } from '../types'

export const useAuthStore = defineStore('auth', () => {
    const user = ref<AuthResponse | null>(
        JSON.parse(localStorage.getItem('user') || 'null')
    )

    const isAuthenticated = computed(() => !!user.value?.token)
    const isAdmin = computed(() => user.value?.role === 'Admin')
    const isStaff = computed(() => user.value?.role === 'Staff')
    const isSupplier = computed(() => user.value?.role === 'Supplier')
    const isViewer = computed(() =>
        user.value?.role === 'Viewer' || user.value?.role === 'Customer'
    )
    const isStaffOrAdmin = computed(() => isAdmin.value || isStaff.value)

    const setUser = (data: AuthResponse) => {
        user.value = data
        localStorage.setItem('token', data.token)
        localStorage.setItem('user', JSON.stringify(data))
    }

    const logout = () => {
        user.value = null
        localStorage.removeItem('token')
        localStorage.removeItem('user')
    }

    return {
        user,
        isAuthenticated,
        isAdmin,
        isStaff,
        isSupplier,
        isViewer,
        isStaffOrAdmin,
        setUser,
        logout
    }
})