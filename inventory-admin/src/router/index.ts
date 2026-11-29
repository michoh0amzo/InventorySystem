import { createRouter, createWebHistory } from 'vue-router'
import { useAuthStore } from '../stores/auth'

const router = createRouter({
    history: createWebHistory(),
    routes: [
        {
            path: '/login',
            component: () => import('../views/Auth/LoginView.vue'),
            meta: { guest: true }
        },
        {
            path: '/supplier',
            component: () => import('../views/SupplierPortal/SupplierLayout.vue'),
            meta: { requiresAuth: true, supplierOnly: true },
            children: [
                { path: '', component: () => import('../views/SupplierPortal/SupplierOrdersView.vue') },
            ]
        },
        {
            path: '/',
            component: () => import('../components/Layout.vue'),
            meta: { requiresAuth: true, staffOrAdmin: true },
            children: [
                { path: '', component: () => import('../views/Dashboard/DashboardView.vue') },
                { path: 'products', component: () => import('../views/Products/ProductsView.vue') },
                { path: 'orders', component: () => import('../views/Orders/OrdersView.vue') },
                { path: 'receiving', component: () => import('../views/Inventory/ReceivingView.vue') },
                { path: 'inventory', component: () => import('../views/Inventory/InventoryView.vue') },
                { path: 'customers', component: () => import('../views/Customers/CustomersView.vue') },
                {
                    path: 'suppliers',
                    component: () => import('../views/Suppliers/SuppliersView.vue'),
                    meta: { adminOnly: true }
                },
                {
                    path: 'departments',
                    component: () => import('../views/Departments/DepartmentsView.vue'),
                    
                },
                {
                    path: 'brands',
                    component: () => import('../views/Brands/BrandsView.vue'),
                    
                },
                {
                    path: 'promotions',
                    component: () => import('../views/Promotions/PromotionsView.vue'),
                    meta: { adminOnly: true }
                },
                {
                    path: 'bundles',
                    component: () => import('../views/Bundles/BundlesView.vue'),
                    meta: { adminOnly: true }
                },
                {
                    path: 'staff',
                    component: () => import('../views/Staff/StaffView.vue'),
                    meta: { adminOnly: true }
                },
            ]
        }
    ]
})

router.beforeEach((to) => {
    const auth = useAuthStore()

    if (to.meta.requiresAuth && !auth.isAuthenticated)
        return '/login'

    if (to.meta.guest && auth.isAuthenticated) {
        if (auth.isSupplier) return '/supplier'
        if (auth.isViewer) return true
        return '/'
    }

    // Block viewers and customers entirely from admin panel
    if (to.meta.staffOrAdmin && auth.isViewer) {
        auth.logout()
        return '/login'
    }

    // Block suppliers from admin panel
    if (to.meta.staffOrAdmin && auth.isSupplier)
        return '/supplier'

    // Block staff from admin-only pages
    if (to.meta.adminOnly && !auth.isAdmin)
        return '/'
})

export default router