<template>
    <div class="p-4">
        <!-- Header -->
        <div class="d-flex justify-content-between align-items-center mb-4">
            <h4 class="fw-semibold mb-0">Orders</h4>
            <button class="btn btn-dark btn-sm" @click="openCreate">+ New Order</button>
        </div>

        <!-- Status filter tabs -->
        <div class="d-flex gap-2 mb-3">
            <button v-for="s in statuses"
                    :key="s"
                    class="btn btn-sm"
                    :class="filterStatus === s ? 'btn-dark' : 'btn-outline-secondary'"
                    @click="filterStatus = s; loadOrders()">
                {{ s }}
            </button>
        </div>

        <!-- Orders table -->
        <div class="card border">
            <div class="table-responsive">
                <table class="table table-hover mb-0">
                    <thead style="background:#f9f9f8;">
                        <tr>
                            <th style="font-size:12px; font-weight:500; color:#888;">#</th>
                            <th style="font-size:12px; font-weight:500; color:#888;">CUSTOMER</th>
                            <th style="font-size:12px; font-weight:500; color:#888;">DATE</th>
                            <th style="font-size:12px; font-weight:500; color:#888;">ITEMS</th>
                            <th style="font-size:12px; font-weight:500; color:#888;">TOTAL</th>
                            <th style="font-size:12px; font-weight:500; color:#888;">STATUS</th>
                            <th style="font-size:12px; font-weight:500; color:#888;"></th>
                        </tr>
                    </thead>
                    <tbody>
                        <tr v-if="loading">
                            <td colspan="7" class="text-center text-muted py-4" style="font-size:13px;">Loading...</td>
                        </tr>
                        <tr v-else-if="!filtered.length">
                            <td colspan="7" class="text-center text-muted py-4" style="font-size:13px;">No orders found</td>
                        </tr>
                        <tr v-for="o in filtered" :key="o.id" style="cursor:pointer;" @click="openDetail(o)">
                            <td style="font-size:13px; color:#888;">#{{ o.id }}</td>
                            <td style="font-size:13px;">{{ o.customer?.name ?? o.customerName ?? 'Walk-in' }}</td>
                            <td style="font-size:13px;">{{ fmtDate(o.orderDate) }}</td>
                            <td style="font-size:13px;">{{ o.orderItems.length }} items</td>
                            <td style="font-size:13px; font-weight:500;">{{ fmtMoney(orderTotal(o)) }}</td>
                            <td>
                                <span class="badge" :class="statusBadge(o.status)">{{ o.status }}</span>
                            </td>
                            <td @click.stop>
                                <div class="d-flex gap-1 justify-content-end">
                                    <button v-if="o.status === 'Pending'"
                                            class="btn btn-sm btn-outline-success"
                                            @click="handleFulfil(o)">
                                        Fulfil
                                    </button>
                                    <button v-if="o.status === 'Pending' && auth.isAdmin"
                                            class="btn btn-sm btn-outline-danger"
                                            @click="handleCancel(o)">
                                        Cancel
                                    </button>
                                </div>
                            </td>
                        </tr>
                    </tbody>
                </table>
            </div>
        </div>

        <!-- Order detail modal -->
        <div v-if="selectedOrder" class="modal d-block" style="background:rgba(0,0,0,0.5);">
            <div class="modal-dialog modal-dialog-centered modal-lg">
                <div class="modal-content">
                    <div class="modal-header">
                        <div>
                            <h5 class="modal-title fw-semibold mb-0">Order #{{ selectedOrder.id }}</h5>
                            <small class="text-muted">{{ fmtDate(selectedOrder.orderDate) }}</small>
                        </div>
                        <button class="btn-close" @click="selectedOrder = null"></button>
                    </div>
                    <div class="modal-body">
                        <div class="row mb-3">
                            <div class="col-md-6">
                                <p class="mb-1" style="font-size:13px;">
                                    <span class="text-muted">Customer:</span>
                                    <strong class="ms-1">{{ selectedOrder.customer?.name ?? selectedOrder.customerName ?? 'Walk-in' }}</strong>
                                </p>
                                <p class="mb-1" style="font-size:13px;">
                                    <span class="text-muted">Status:</span>
                                    <span class="badge ms-1" :class="statusBadge(selectedOrder.status)">
                                        {{ selectedOrder.status }}
                                    </span>
                                </p>
                            </div>
                            <div class="col-md-6 text-md-end">
                                <p class="mb-1" style="font-size:13px;" v-if="selectedOrder.fulfilledDate">
                                    <span class="text-muted">Fulfilled:</span>
                                    <strong class="ms-1">{{ fmtDate(selectedOrder.fulfilledDate) }}</strong>
                                </p>
                                <p class="mb-1" style="font-size:13px;" v-if="selectedOrder.cancelledDate">
                                    <span class="text-muted">Cancelled:</span>
                                    <strong class="ms-1">{{ fmtDate(selectedOrder.cancelledDate) }}</strong>
                                </p>
                            </div>
                        </div>

                        <table class="table table-sm">
                            <thead>
                                <tr>
                                    <th style="font-size:12px; color:#888;">PRODUCT</th>
                                    <th style="font-size:12px; color:#888;">QTY</th>
                                    <th style="font-size:12px; color:#888;">UNIT PRICE</th>
                                    <th style="font-size:12px; color:#888;">DISCOUNT</th>
                                    <th style="font-size:12px; color:#888;" class="text-end">SUBTOTAL</th>
                                </tr>
                            </thead>
                            <tbody>
                                <tr v-for="item in selectedOrder.orderItems" :key="item.id">
                                    <td style="font-size:13px;">
                                        <p class="mb-0">{{ item.product?.name }}</p>
                                        <p v-if="item.promotionName" class="mb-0 text-success" style="font-size:11px;">
                                            🎯 {{ item.promotionName }}
                                        </p>
                                        <p v-if="item.customPriceNote" class="mb-0 text-info" style="font-size:11px;">
                                            💬 {{ item.customPriceNote }}
                                        </p>
                                    </td>
                                    <td style="font-size:13px;">{{ item.quantity }}</td>
                                    <td style="font-size:13px;">{{ fmtMoney(item.unitPrice) }}</td>
                                    <td style="font-size:13px;">
                                        <span v-if="item.discountAmount > 0" class="text-success">
                                            -{{ fmtMoney(item.discountAmount) }}
                                        </span>
                                        <span v-else class="text-muted">—</span>
                                    </td>
                                    <td style="font-size:13px;" class="text-end fw-medium">
                                        {{ fmtMoney(item.quantity * (item.unitPrice - item.discountAmount)) }}
                                    </td>
                                </tr>
                            </tbody>
                            <tfoot>
                                <tr>
                                    <td colspan="3" class="text-end fw-semibold" style="font-size:13px;">Total</td>
                                    <td></td>
                                    <td class="text-end fw-semibold" style="font-size:14px;">
                                        {{ fmtMoney(orderTotal(selectedOrder)) }}
                                    </td>
                                </tr>
                            </tfoot>
                        </table>
                    </div>
                    <div class="modal-footer">
                        <button class="btn btn-outline-secondary btn-sm"
                                @click="handleDownloadInvoice(selectedOrder)">
                            📄 Download Invoice
                        </button>
                        <button v-if="auth.isAdmin"
                                class="btn btn-outline-danger btn-sm"
                                @click="handleCancel(selectedOrder); selectedOrder = null">
                            Cancel Order
                        </button>
                        <button v-if="selectedOrder.status === 'Pending'"
                                class="btn btn-success btn-sm"
                                @click="handleFulfil(selectedOrder); selectedOrder = null">
                            Mark as Fulfilled
                        </button>
                    </div>
                </div>
            </div>
        </div>

        <!-- New Order Modal -->
        <div v-if="showCreate" class="modal d-block" style="background:rgba(0,0,0,0.5);">
            <div class="modal-dialog modal-dialog-centered modal-lg">
                <div class="modal-content">
                    <div class="modal-header">
                        <h5 class="modal-title fw-semibold">New Order</h5>
                        <button class="btn-close" @click="showCreate = false"></button>
                    </div>
                    <div class="modal-body">
                        <!-- Customer -->
                        <div class="mb-3">
                            <label class="form-label fw-medium" style="font-size:13px;">Customer</label>
                            <select v-model="newOrder.customerId" class="form-select mb-2">
                                <option :value="undefined">Walk-in (no account)</option>
                                <option v-for="c in customers" :key="c.id" :value="c.id">{{ c.name }}</option>
                            </select>
                            <input v-if="!newOrder.customerId"
                                   v-model="newOrder.customerName"
                                   type="text"
                                   class="form-control"
                                   placeholder="Walk-in customer name (optional)" />
                        </div>

                        <!-- Add items -->
                        <div class="mb-3">
                            <label class="form-label fw-medium" style="font-size:13px;">Add items</label>

                            <!-- Tabs: Products / Bundles -->
                            <div class="d-flex gap-2 mb-2">
                                <button class="btn btn-sm"
                                        :class="addMode === 'product' ? 'btn-dark' : 'btn-outline-secondary'"
                                        @click="addMode = 'product'">
                                    Products
                                </button>
                                <button class="btn btn-sm"
                                        :class="addMode === 'bundle' ? 'btn-dark' : 'btn-outline-secondary'"
                                        @click="addMode = 'bundle'">
                                    Bundles 🎁
                                </button>
                            </div>

                            <!-- Product add row -->
                            <div v-if="addMode === 'product'" class="d-flex gap-2 mb-2">
                                <select v-model="selectedProductId" class="form-select form-select-sm">
                                    <option :value="undefined">Select product...</option>
                                    <option v-for="p in allProducts" :key="p.id" :value="p.id">
                                        {{ p.name }} (stock: {{ p.stock }}) — ${{ p.price.toFixed(2) }}
                                    </option>
                                </select>
                                <input v-model.number="selectedQty"
                                       type="number"
                                       min="1"
                                       class="form-control form-control-sm"
                                       style="max-width:80px;"
                                       placeholder="Qty" />
                                <button class="btn btn-dark btn-sm" @click="addItem">Add</button>
                            </div>

                            <!-- Bundle add row -->
                            <div v-if="addMode === 'bundle'" class="d-flex gap-2 mb-2">
                                <select v-model="selectedBundleId" class="form-select form-select-sm">
                                    <option :value="undefined">Select bundle...</option>
                                    <option v-for="b in activeBundles" :key="b.id" :value="b.id">
                                        {{ b.name }} — ${{ b.bundlePrice.toFixed(2) }}
                                        (saves ${{ b.savings.toFixed(2) }})
                                    </option>
                                </select>
                                <button class="btn btn-dark btn-sm" @click="addBundle">Add Bundle</button>
                            </div>

                            <!-- Order items list -->
                            <table v-if="newOrder.items.length" class="table table-sm mb-0">
                                <thead>
                                    <tr>
                                        <th style="font-size:12px; color:#888;">PRODUCT</th>
                                        <th style="font-size:12px; color:#888;">QTY</th>
                                        <th style="font-size:12px; color:#888;">PRICE</th>
                                        <th style="font-size:12px; color:#888;"></th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <tr v-for="(item, i) in newOrder.items" :key="i">
                                        <td style="font-size:13px;">
                                            {{ getProductName(item.productId) }}
                                            <span v-if="item.bundleName" class="badge bg-dark ms-1" style="font-size:10px;">
                                                🎁 {{ item.bundleName }}
                                            </span>
                                        </td>
                                        <td style="font-size:13px;">{{ item.quantity }}</td>
                                        <td style="font-size:13px;">
                                            <!-- Normal price display -->
                                            <div v-if="!item.editingPrice" class="d-flex align-items-center gap-1">
                                                <span :class="item.customPrice ? 'text-decoration-line-through text-muted' : ''">
                                                    {{ fmtMoney(getProductPrice(item.productId)) }}
                                                </span>
                                                <span v-if="item.customPrice" class="text-success fw-medium">
                                                    {{ fmtMoney(item.customPrice) }}
                                                </span>
                                                <button @click="item.editingPrice = true"
                                                        style="background:none; border:none; cursor:pointer; padding:0 4px; color:#aaa; font-size:12px;"
                                                        title="Set custom price">
                                                    ✏️
                                                </button>
                                            </div>

                                            <!-- Inline price editor -->
                                            <div v-else>
                                                <div class="d-flex gap-1 mb-1">
                                                    <input v-model.number="item.customPrice"
                                                           type="number"
                                                           min="0"
                                                           step="0.01"
                                                           class="form-control form-control-sm"
                                                           style="max-width:90px;"
                                                           :placeholder="getProductPrice(item.productId).toString()" />
                                                    <button class="btn btn-sm btn-success"
                                                            @click="item.editingPrice = false">
                                                        ✓
                                                    </button>
                                                    <button class="btn btn-sm btn-outline-secondary"
                                                            @click="item.customPrice = undefined; item.editingPrice = false">
                                                        ✕
                                                    </button>
                                                </div>
                                                <input v-model="item.customPriceNote"
                                                       type="text"
                                                       class="form-control form-control-sm"
                                                       placeholder="Reason (e.g. friend discount)"
                                                       style="font-size:11px;" />
                                            </div>
                                        </td>
                                        <td style="font-size:13px;">
                                            {{ fmtMoney((item.customPrice ?? getProductPrice(item.productId)) * item.quantity) }}
                                        </td>
                                        <td>
                                            <button class="btn btn-sm btn-outline-danger" @click="newOrder.value.items.splice(i, 1)">✕</button>
                                        </td>
                                    </tr>
                                </tbody>
                                <tfoot>
                                    <tr>
                                        <td colspan="2" class="fw-semibold text-end" style="font-size:13px;">Total</td>
                                        <td class="fw-semibold" style="font-size:14px;">{{ fmtMoney(newOrderTotal) }}</td>
                                        <td></td>
                                    </tr>
                                </tfoot>
                            </table>
                            <p v-else class="text-muted" style="font-size:13px;">No items added yet</p>
                        </div>
                    </div>
                    <div class="modal-footer">
                        <button class="btn btn-outline-secondary btn-sm" @click="showCreate = false">Cancel</button>
                        <button class="btn btn-dark btn-sm"
                                @click="submitOrder"
                                :disabled="!newOrder.items.length || createLoading">
                            {{ createLoading ? 'Creating...' : 'Create Order' }}
                        </button>
                    </div>
                </div>
            </div>
        </div>

    </div>
</template>

<script setup lang="ts">
    import { ref, computed, onMounted } from 'vue'
    import { useToast } from 'vue-toastification'
    import { getOrders, createOrder, fulfilOrder, cancelOrder, downloadInvoice } from '../../api/orders'
    import { getProducts } from '../../api/products'
    import { getCustomers } from '../../api/customers'
    import type { Order, Product, Customer } from '../../types'
    import { getActiveBundles } from '../../api/bundles'
    import type { Bundle } from '../../types'
    import { useAuthStore } from '../../stores/auth'


    const toast = useToast()
    const auth = useAuthStore()
    const orders = ref<Order[]>([])
    const allProducts = ref<Product[]>([])
    const customers = ref<Customer[]>([])
    const activeBundles = ref<Bundle[]>([])
    const loading = ref(false)
    const filterStatus = ref('All')
    const statuses = ['All', 'Pending', 'Fulfilled', 'Cancelled']
    const selectedOrder = ref<Order | null>(null)
    const showCreate = ref(false)
    const createLoading = ref(false)
    const selectedProductId = ref<number | undefined>()
    const selectedQty = ref(1)
    const addMode = ref<'product' | 'bundle'>('product')
    const selectedBundleId = ref<number | undefined>()

    const newOrder = ref<{
        customerId?: number
        customerName?: string
        items: {
            productId: number
            quantity: number
            bundleName?: string
            bundlePrice?: number
            customPrice?: number
            customPriceNote?: string
            editingPrice?: boolean
        }[]
    }>({ items: [] })

    const filtered = computed(() =>
        filterStatus.value === 'All'
            ? orders.value
            : orders.value.filter(o => o.status === filterStatus.value)
    )

    const newOrderTotal = computed(() => {
        let total = 0
        const bundleSeen = new Set<string>()

        newOrder.value.items.forEach(item => {
            if (item.bundleName && item.bundlePrice !== undefined) {
                if (!bundleSeen.has(item.bundleName)) {
                    bundleSeen.add(item.bundleName)
                    total += item.bundlePrice
                }
            } else {
                const price = item.customPrice ?? getProductPrice(item.productId)
                total += price * item.quantity
            }
        })
        return total
    })

    const handleDownloadInvoice = async (o: Order) => {
        try {
            await downloadInvoice(o.id)
            toast.success('Invoice downloaded!')
        } catch {
            toast.error('Failed to download invoice')
        }
    }

    const orderTotal = (o: Order) =>
        o.orderItems.reduce((sum, i) => sum + i.quantity * (i.unitPrice - (i.discountAmount ?? 0)), 0)

    const fmtMoney = (n: number) =>
        `$${n.toLocaleString('en', { minimumFractionDigits: 2, maximumFractionDigits: 2 })}`

    const fmtDate = (d: string) => new Date(d).toLocaleDateString()

    const statusBadge = (s: string) => ({
        'Pending': 'bg-warning text-dark',
        'Fulfilled': 'bg-success',
        'Cancelled': 'bg-secondary'
    }[s] ?? 'bg-light text-dark')

    const getProductName = (id: number) =>
        allProducts.value.find(p => p.id === id)?.name ?? '—'

    const getProductPrice = (id: number) =>
        allProducts.value.find(p => p.id === id)?.price ?? 0

    const loadOrders = async () => {
        loading.value = true
        try {
            const res = await getOrders()
            orders.value = res.data
        } catch {
            toast.error('Failed to load orders')
        } finally {
            loading.value = false
        }
    }

    onMounted(async () => {
        await loadOrders()
        const [prods, custs, bndls] = await Promise.allSettled([
            getProducts({ pageSize: 100 }),
            getCustomers(),
            getActiveBundles()
        ])
        if (prods.status === 'fulfilled') allProducts.value = prods.value.data.items
        if (custs.status === 'fulfilled') customers.value = custs.value.data
        if (bndls.status === 'fulfilled') activeBundles.value = bndls.value.data
    })

    const openDetail = (o: Order) => { selectedOrder.value = o }

    const openCreate = () => {
        newOrder.value = { items: [] }
        selectedProductId.value = undefined
        selectedQty.value = 1
        selectedBundleId.value = undefined
        addMode.value = 'product'
        showCreate.value = true
    }

    const addItem = () => {
        if (!selectedProductId.value || selectedQty.value < 1) return
        const existing = newOrder.value.items.find(i => i.productId === selectedProductId.value)
        if (existing) {
            existing.quantity += selectedQty.value
        } else {
            newOrder.value.items.push({ productId: selectedProductId.value, quantity: selectedQty.value })
        }
        selectedProductId.value = undefined
        selectedQty.value = 1
    }
    const addBundle = () => {
        if (!selectedBundleId.value) return
        const bundle = activeBundles.value.find(b => b.id === selectedBundleId.value)
        if (!bundle) return

        // Remove any existing items from this bundle first
        newOrder.value.items = newOrder.value.items.filter(i => i.bundleName !== bundle.name)

        // Add each product in the bundle
        bundle.items.forEach(item => {
            newOrder.value.items.push({
                productId: item.productId,
                quantity: item.quantity,
                bundleName: bundle.name,
                bundlePrice: bundle.bundlePrice
            })
        })

        selectedBundleId.value = undefined
        addMode.value = 'product'
    }

    const submitOrder = async () => {
        createLoading.value = true
        try {
            await createOrder({
                customerId: newOrder.value.customerId,
                customerName: newOrder.value.customerName,
                items: newOrder.value.items.map(item => ({
                    productId: item.productId,
                    quantity: item.quantity,
                    customPrice: item.customPrice,
                    customPriceNote: item.customPriceNote
                }))
            })
            toast.success('Order created!')
            showCreate.value = false
            await loadOrders()
        } catch (e: any) {
            toast.error(e.response?.data ?? 'Failed to create order')
        } finally {
            createLoading.value = false
        }
    }

    const handleFulfil = async (o: Order) => {
        try {
            await fulfilOrder(o.id)
            toast.success(`Order #${o.id} marked as fulfilled`)
            await loadOrders()
        } catch {
            toast.error('Failed to fulfil order')
        }
    }

    const handleCancel = async (o: Order) => {
        if (!confirm(`Cancel order #${o.id}? Stock will be restored.`)) return
        try {
            await cancelOrder(o.id)
            toast.success(`Order #${o.id} cancelled — stock restored`)
            await loadOrders()
        } catch {
            toast.error('Failed to cancel order')
        }
    }
</script>