<template>
    <div class="p-4">
        <div class="d-flex justify-content-between align-items-center mb-4">
            <h4 class="fw-semibold mb-0">Dashboard</h4>
            <button v-if="auth.isAdmin"
                    class="btn btn-outline-secondary btn-sm"
                    @click="handleExportStock">
                📊 Export Stock Report
            </button>
        </div>

        <!-- KPI Cards -->
        <!-- Full revenue cards — Admin only -->
        <div v-if="auth.isAdmin" class="row g-3 mb-4">
            <div class="col-6 col-md-4 col-lg-2">
                <div class="card border h-100">
                    <div class="card-body">
                        <p class="text-muted mb-1" style="font-size:11px; text-transform:uppercase; letter-spacing:.05em;">Revenue today</p>
                        <p class="fw-semibold mb-0" style="font-size:20px;">{{ fmt(summary?.revenueToday) }}</p>
                    </div>
                </div>
            </div>
            <div class="col-6 col-md-4 col-lg-2">
                <div class="card border h-100">
                    <div class="card-body">
                        <p class="text-muted mb-1" style="font-size:11px; text-transform:uppercase; letter-spacing:.05em;">This month</p>
                        <p class="fw-semibold mb-0" style="font-size:20px;">{{ fmt(summary?.revenueThisMonth) }}</p>
                    </div>
                </div>
            </div>
            <div class="col-6 col-md-4 col-lg-2">
                <div class="card border h-100">
                    <div class="card-body">
                        <p class="text-muted mb-1" style="font-size:11px; text-transform:uppercase; letter-spacing:.05em;">Total revenue</p>
                        <p class="fw-semibold mb-0" style="font-size:20px;">{{ fmt(summary?.totalRevenue) }}</p>
                    </div>
                </div>
            </div>
            <div class="col-6 col-md-4 col-lg-2">
                <div class="card border h-100">
                    <div class="card-body">
                        <p class="text-muted mb-1" style="font-size:11px; text-transform:uppercase; letter-spacing:.05em;">Units sold</p>
                        <p class="fw-semibold mb-0" style="font-size:20px;">{{ summary?.totalUnitsSold ?? 0 }}</p>
                    </div>
                </div>
            </div>
        </div>

        <!-- Basic cards — Staff sees these -->
        <div class="row g-3 mb-4">
            <div class="col-6 col-md-3">
                <div class="card border h-100">
                    <div class="card-body">
                        <p class="text-muted mb-1" style="font-size:11px; text-transform:uppercase; letter-spacing:.05em;">Orders today</p>
                        <p class="fw-semibold mb-0" style="font-size:20px;">{{ summary?.ordersToday ?? 0 }}</p>
                    </div>
                </div>
            </div>
            <div class="col-6 col-md-3">
                <div class="card border h-100">
                    <div class="card-body">
                        <p class="text-muted mb-1" style="font-size:11px; text-transform:uppercase; letter-spacing:.05em;">Pending orders</p>
                        <p class="fw-semibold mb-0 text-warning" style="font-size:20px;">{{ summary?.pendingOrders ?? 0 }}</p>
                    </div>
                </div>
            </div>
            <div class="col-6 col-md-3">
                <div class="card border h-100">
                    <div class="card-body">
                        <p class="text-muted mb-1" style="font-size:11px; text-transform:uppercase; letter-spacing:.05em;">Orders this week</p>
                        <p class="fw-semibold mb-0" style="font-size:20px;">{{ summary?.ordersThisWeek ?? 0 }}</p>
                    </div>
                </div>
            </div>
            <div class="col-6 col-md-3">
                <div class="card border h-100">
                    <div class="card-body">
                        <p class="text-muted mb-1" style="font-size:11px; text-transform:uppercase; letter-spacing:.05em;">Orders this month</p>
                        <p class="fw-semibold mb-0" style="font-size:20px;">{{ summary?.ordersThisMonth ?? 0 }}</p>
                    </div>
                </div>
            </div>
        </div>

        <!-- Top products — Admin only -->
        <div v-if="auth.isAdmin" class="row g-4 mb-4">
            <!-- Low stock alerts -->
            <div class="col-md-6">
                <div class="card border h-100">
                    <div class="card-header bg-white d-flex justify-content-between align-items-center">
                        <span class="fw-medium">Low stock alerts</span>
                        <span v-if="lowStock.length" class="badge bg-danger">{{ lowStock.length }}</span>
                    </div>
                    <div class="card-body p-0">
                        <div v-if="!lowStock.length" class="p-3 text-muted" style="font-size:13px;">
                            All products are well stocked
                        </div>
                        <ul class="list-group list-group-flush">
                            <li v-for="p in lowStock"
                                :key="p.id"
                                class="list-group-item d-flex justify-content-between align-items-center">
                                <div>
                                    <p class="mb-0 fw-medium" style="font-size:13px;">{{ p.name }}</p>
                                    <p class="mb-0 text-muted" style="font-size:11px;">{{ p.category?.name ?? 'No category' }}</p>
                                </div>
                                <div class="text-end">
                                    <span class="badge"
                                          :class="p.stock === 0 ? 'bg-danger' : 'bg-warning text-dark'">
                                        {{ p.stock }} left
                                    </span>
                                    <p class="mb-0 text-muted mt-1" style="font-size:10px;">threshold: {{ p.lowStockThreshold }}</p>
                                </div>
                            </li>
                        </ul>
                    </div>
                </div>
            </div>

            <!-- Top products -->
            <div class="col-md-6">
                <div class="card border h-100">
                    <div class="card-header bg-white fw-medium">Top products</div>
                    <div class="card-body p-0">
                        <div v-if="!topProducts.length" class="p-3 text-muted" style="font-size:13px;">
                            No sales data yet
                        </div>
                        <ul class="list-group list-group-flush">
                            <li v-for="(p, i) in topProducts"
                                :key="p.productId"
                                class="list-group-item d-flex align-items-center gap-3">
                                <span class="badge rounded-pill bg-light text-dark fw-semibold" style="width:24px;">
                                    {{ i + 1 }}
                                </span>
                                <div class="flex-grow-1">
                                    <p class="mb-0 fw-medium" style="font-size:13px;">{{ p.productName }}</p>
                                    <p class="mb-0 text-muted" style="font-size:11px;">{{ p.totalUnitsSold }} units sold</p>
                                </div>
                                <span class="fw-semibold" style="font-size:13px;">{{ fmt(p.totalRevenue) }}</span>
                            </li>
                        </ul>
                    </div>
                </div>
            </div>
        </div>

        <!-- Recent activity -->
        <div class="card border">
            <div class="card-header bg-white fw-medium">Recent stock activity</div>
            <div class="card-body p-0">
                <div v-if="!activity.length" class="p-3 text-muted" style="font-size:13px;">No activity yet</div>
                <ul class="list-group list-group-flush">
                    <li v-for="m in activity"
                        :key="m.id"
                        class="list-group-item d-flex justify-content-between align-items-center">
                        <div>
                            <p class="mb-0 fw-medium" style="font-size:13px;">{{ m.product?.name }}</p>
                            <p class="mb-0 text-muted" style="font-size:11px;">{{ m.reason }}</p>
                        </div>
                        <div class="text-end">
                            <span class="fw-semibold"
                                  :class="m.quantityChanged > 0 ? 'text-success' : 'text-danger'"
                                  style="font-size:13px;">
                                {{ m.quantityChanged > 0 ? '+' : '' }}{{ m.quantityChanged }}
                            </span>
                            <p class="mb-0 text-muted" style="font-size:11px;">
                                {{ new Date(m.date).toLocaleDateString() }}
                            </p>
                        </div>
                    </li>
                </ul>
            </div>
        </div>
    </div>
</template>

<script setup lang="ts">
    import { ref, onMounted } from 'vue'
    import { getSummary, getTopProducts, getActivity } from '../../api/reports'
    import { getLowStock } from '../../api/products'
    import type { SummaryReport, TopProduct, StockMovement, Product } from '../../types'
    import { useAuthStore } from '../../stores/auth'
    import { downloadStockReport } from '../../api/reports'
    import { useToast } from 'vue-toastification'

    const summary = ref<SummaryReport | null>(null)
    const topProducts = ref<TopProduct[]>([])
    const activity = ref<StockMovement[]>([])
    const lowStock = ref<Product[]>([])
    const auth = useAuthStore()
    const toast = useToast()

    const handleExportStock = async () => {
        try {
            await downloadStockReport()
            toast.success('Stock report downloaded!')
        } catch {
            toast.error('Failed to download report')
        }
    }

    const fmt = (n?: number) =>
        `$${(n ?? 0).toLocaleString('en', { minimumFractionDigits: 2, maximumFractionDigits: 2 })}`

    onMounted(async () => {
        const [s, tp, a, ls] = await Promise.allSettled([
            getSummary(),
            getTopProducts(5),
            getActivity(10),
            getLowStock()
        ])
        if (s.status === 'fulfilled') summary.value = s.value.data
        if (tp.status === 'fulfilled') topProducts.value = tp.value.data
        if (a.status === 'fulfilled') activity.value = a.value.data
        if (ls.status === 'fulfilled') lowStock.value = ls.value.data
    })
</script>