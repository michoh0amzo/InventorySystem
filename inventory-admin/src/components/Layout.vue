<template>
    <div class="d-flex" style="min-height: 100vh;">
        <!-- Sidebar -->
        <nav class="d-flex flex-column p-0" style="width:220px; background:#1a1a1a; flex-shrink:0;">
            <!-- Logo -->
            <div class="d-flex align-items-center gap-2 px-3 py-4" style="border-bottom:1px solid #2a2a2a;">
                <span style="color:#fff; font-weight:600; font-size:16px;">InventorySystem</span>
                <span class="badge ms-auto" style="background:#2a2a2a; color:#888; font-size:10px;">
                    {{ auth.user?.role }}
                </span>
            </div>

            <!-- Nav links -->
            <div class="flex-grow-1 p-2">
                <RouterLink v-for="item in navItems"
                            :key="item.to"
                            :to="item.to"
                            class="d-flex align-items-center gap-2 px-3 py-2 mb-1 rounded text-decoration-none nav-link-item"
                            :class="{ active: isActive(item.to) }">
                    <span style="font-size:16px;">{{ item.icon }}</span>
                    <span style="font-size:14px;">{{ item.label }}</span>
                </RouterLink>
            </div>

            <!-- Notification bell -->
            <div class="px-3 py-2 notification-area" style="border-top:1px solid #2a2a2a;">
                <button @click="toggleNotifications"
                        class="d-flex align-items-center gap-2 w-100 rounded border-0 px-2 py-2 position-relative notification-area"
                        style="background:none; color:#888; font-size:14px; cursor:pointer;">
                    <span style="font-size:16px;">🔔</span>
                    <span>Alerts</span>
                    <span v-if="unreadCount > 0" class="badge bg-danger ms-auto" style="font-size:10px;">
                        {{ unreadCount }}
                    </span>
                </button>

                <!-- Notification dropdown -->
                <div v-if="showNotifications"
                     class="notification-area"
                     style="position:fixed; bottom:120px; left:8px; width:320px; background:#fff; border-radius:10px; box-shadow:0 8px 32px rgba(0,0,0,0.18); z-index:2000; max-height:420px; overflow-y:auto;">
                    <div class="d-flex justify-content-between align-items-center px-3 py-2" style="border-bottom:1px solid #f0f0f0;">
                        <span style="font-size:13px; font-weight:600; color:#1a1a1a;">Alerts</span>
                        <button v-if="unreadCount > 0"
                                @click="handleMarkAllRead"
                                style="font-size:11px; color:#888; background:none; border:none; cursor:pointer;">
                            Dismiss all
                        </button>
                    </div>

                    <div v-if="!notifications.length" class="px-3 py-4 text-center" style="font-size:13px; color:#888;">
                        No alerts — all good! ✅
                    </div>

                    <div v-for="n in notifications"
                         :key="n.id"
                         class="px-3 py-2"
                         style="border-bottom:1px solid #f9f9f9;"
                         :style="{ background: n.isRead ? '#fff' : '#fefce8' }">
                        <p class="mb-1" style="font-size:12px; font-weight:500; color:#1a1a1a;">
                            {{ n.message }}
                        </p>
                        <p class="mb-2" style="font-size:11px; color:#aaa;">
                            {{ fmtDate(n.createdAt) }}
                            <span v-if="n.product?.supplier"> · Supplier: {{ n.product.supplier.name }}</span>
                        </p>
                        <div class="d-flex gap-2">
                            <button class="btn btn-sm btn-dark"
                                    style="font-size:11px; padding:3px 10px;"
                                    @click="openRestock(n)">
                                Restock →
                            </button>
                            <button class="btn btn-sm btn-outline-secondary"
                                    style="font-size:11px; padding:3px 10px;"
                                    @click="handleMarkRead(n)">
                                Ignore
                            </button>
                        </div>
                    </div>
                </div>
            </div>

            <!-- User + logout -->
            <div class="p-2" style="border-top:1px solid #2a2a2a;">
                <div class="px-3 py-2 mb-1">
                    <p class="mb-0" style="color:#fff; font-size:13px; font-weight:500;">{{ auth.user?.username }}</p>
                    <p class="mb-0" style="color:#555; font-size:11px;">{{ auth.user?.email }}</p>
                </div>
                <button @click="handleLogout"
                        class="d-flex align-items-center gap-2 px-3 py-2 w-100 rounded border-0 text-start"
                        style="background:none; color:#666; font-size:14px; cursor:pointer;">
                    <span>🚪</span> Log out
                </button>
            </div>
        </nav>

        <!-- Main content -->
        <main class="flex-grow-1 overflow-auto" style="background:#f9f9f8;">
            <RouterView />
        </main>

        <!-- Restock Modal -->
        <div v-if="showRestock" style="position:fixed; inset:0; background:rgba(0,0,0,0.5); z-index:3000; display:flex; align-items:center; justify-content:center;">
            <div style="background:#fff; border-radius:12px; padding:24px; width:100%; max-width:400px; box-shadow:0 8px 32px rgba(0,0,0,0.18);">
                <h6 class="fw-semibold mb-1">Restock {{ restockNotification?.product?.name }}</h6>
                <p class="text-muted mb-3" style="font-size:13px;">
                    Current stock: <strong>{{ restockNotification?.product?.stock }}</strong>
                    <span v-if="restockNotification?.product?.supplier">
                        · Supplier: <strong>{{ restockNotification.product.supplier.name }}</strong>
                    </span>
                </p>

                <div class="mb-3">
                    <label class="form-label fw-medium" style="font-size:13px;">Quantity to order</label>
                    <input v-model.number="restockQty"
                           type="number"
                           min="1"
                           class="form-control"
                           placeholder="e.g. 20" />
                    <small class="text-muted">
                        Suggested: {{ suggestedQty }} units (threshold × 2)
                    </small>
                </div>

                <div class="mb-4">
                    <label class="form-label fw-medium" style="font-size:13px;">Supplier</label>
                    <select v-model="restockSupplierId" class="form-select">
                        <option :value="undefined">No supplier</option>
                        <option v-for="s in suppliers" :key="s.id" :value="s.id">{{ s.name }}</option>
                    </select>
                </div>

                <div class="d-flex gap-2 justify-content-end">
                    <button class="btn btn-outline-secondary btn-sm"
                            @click="showRestock = false">
                        Cancel
                    </button>
                    <button class="btn btn-dark btn-sm"
                            @click="submitRestock"
                            :disabled="restockLoading || restockQty < 1">
                        {{ restockLoading ? 'Creating...' : 'Create Purchase Order' }}
                    </button>
                </div>
            </div>
        </div>
    </div>
</template>

<script setup lang="ts">
    import { ref, computed, onMounted, onUnmounted } from 'vue'
    import { useAuthStore } from '../stores/auth'
    import { useRouter, useRoute } from 'vue-router'
    import { useToast } from 'vue-toastification'
    import {
        getUnreadNotifications,
        markAsRead,
        markAllAsRead
    } from '../api/notifications'
    import { getSuppliers } from '../api/suppliers'
    import client from '../api/client'
    import type { Notification } from '../types'

    const auth = useAuthStore()
    const router = useRouter()
    const route = useRoute()
    const toast = useToast()

    const notifications = ref<Notification[]>([])
    const unreadCount = ref(0)
    const showNotifications = ref(false)
    const suppliers = ref<any[]>([])

    // Restock modal
    const showRestock = ref(false)
    const restockNotification = ref<Notification | null>(null)
    const restockQty = ref(10)
    const restockSupplierId = ref<number | undefined>()
    const restockLoading = ref(false)

    const suggestedQty = computed(() => {
        const threshold = restockNotification.value?.product?.lowStockThreshold ?? 5
        return threshold * 2
    })

    let pollInterval: ReturnType<typeof setInterval>

    // Admin sees everything, Staff sees limited set
    const navItems = computed(() => {
        const base = [
            { to: '/', label: 'Dashboard', icon: '📊' },
            { to: '/products', label: 'Products', icon: '📦' },
            { to: '/orders', label: 'Orders', icon: '🛒' },
            { to: '/receiving', label: 'Smart Receiving', icon: '▦' },
            { to: '/inventory', label: 'Inventory', icon: '📋' },
            { to: '/customers', label: 'Customers', icon: '👥' },
            { to: '/departments', label: 'Departments', icon: '🏢' },
            { to: '/brands', label: 'Brands', icon: '🏷️' },
        ]

        const adminOnly = [
            { to: '/suppliers', label: 'Suppliers', icon: '🚚' },
            { to: '/promotions', label: 'Promotions', icon: '🎯' },
            { to: '/bundles', label: 'Bundles', icon: '🎁' },
            { to: '/staff', label: 'Staff & Access', icon: '👤' },
        ]

        return auth.isAdmin ? [...base, ...adminOnly] : base
    })

    const isActive = (to: string) => {
        if (to === '/') return route.path === '/'
        return route.path.startsWith(to)
    }

    const fmtDate = (d: string) => new Date(d).toLocaleDateString()

    const loadNotifications = async () => {
        try {
            const res = await getUnreadNotifications()
            notifications.value = res.data
            unreadCount.value = res.data.length
        } catch {
            // silent fail
        }
    }

    const toggleNotifications = () => {
        showNotifications.value = !showNotifications.value
        if (showNotifications.value) loadNotifications()
    }

    const handleMarkRead = async (n: Notification) => {
        try {
            await markAsRead(n.id)
            notifications.value = notifications.value.filter(x => x.id !== n.id)
            unreadCount.value = Math.max(0, unreadCount.value - 1)
        } catch {
            toast.error('Failed to dismiss alert')
        }
    }

    const handleMarkAllRead = async () => {
        try {
            await markAllAsRead()
            notifications.value = []
            unreadCount.value = 0
            toast.success('All alerts dismissed')
        } catch {
            toast.error('Failed to dismiss alerts')
        }
    }

    const openRestock = (n: Notification) => {
        restockNotification.value = n
        restockSupplierId.value = n.product?.supplierId ?? undefined
        restockQty.value = (n.product?.lowStockThreshold ?? 5) * 2
        showRestock.value = true
        showNotifications.value = false
    }

    const submitRestock = async () => {
        if (!restockNotification.value) return
        restockLoading.value = true
        try {
            const res = await client.post(
                `/notifications/${restockNotification.value.id}/restock`,
                {
                    quantity: restockQty.value,
                    supplierId: restockSupplierId.value ?? null
                }
            )
            toast.success(res.data.message)
            showRestock.value = false
            await loadNotifications()
        } catch {
            toast.error('Failed to create purchase order')
        } finally {
            restockLoading.value = false
        }
    }

    const handleLogout = () => {
        auth.logout()
        toast.success('Logged out successfully')
        router.push('/login')
    }

    const handleClickOutside = (e: MouseEvent) => {
        const target = e.target as HTMLElement
        if (!target.closest('.notification-area')) {
            showNotifications.value = false
        }
    }

    onMounted(async () => {
        await loadNotifications()
        try {
            const res = await getSuppliers()
            suppliers.value = res.data
        } catch { suppliers.value = [] }
        pollInterval = setInterval(loadNotifications, 5 * 60 * 1000)
        document.addEventListener('click', handleClickOutside)
    })

    onUnmounted(() => {
        clearInterval(pollInterval)
        document.removeEventListener('click', handleClickOutside)
    })
</script>

<style scoped>
    .nav-link-item {
        color: #888;
        transition: all 0.15s;
    }

        .nav-link-item:hover {
            background: #2a2a2a;
            color: #fff;
        }

        .nav-link-item.active {
            background: #2a2a2a;
            color: #fff;
        }
</style>