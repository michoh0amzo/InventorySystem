<template>
    <div class="p-4">
        <h4 class="fw-semibold mb-4">Inventory</h4>
        <RouterLink to="/receiving" class="btn btn-outline-dark btn-sm mb-3">Open Smart Receiving</RouterLink>

        <!-- Tabs -->
        <div class="d-flex gap-2 mb-4">
            <button v-for="tab in tabs"
                    :key="tab"
                    class="btn btn-sm"
                    :class="activeTab === tab ? 'btn-dark' : 'btn-outline-secondary'"
                    @click="activeTab = tab">
                {{ tab }}
            </button>
        </div>

        <!-- Stock Movements Tab -->
        <div v-if="activeTab === 'Stock Movements'">
            <div class="d-flex gap-2 mb-3">
                <select v-model="movementProductId" @change="loadMovements" class="form-select form-select-sm" style="max-width:250px;">
                    <option :value="undefined">All products</option>
                    <option v-for="p in products" :key="p.id" :value="p.id">{{ p.name }}</option>
                </select>
            </div>
            <div class="card border">
                <div class="table-responsive">
                    <table class="table table-hover mb-0">
                        <thead style="background:#f9f9f8;">
                            <tr>
                                <th style="font-size:12px; font-weight:500; color:#888;">DATE</th>
                                <th style="font-size:12px; font-weight:500; color:#888;">PRODUCT</th>
                                <th style="font-size:12px; font-weight:500; color:#888;">REASON</th>
                                <th style="font-size:12px; font-weight:500; color:#888;">CHANGE</th>
                            </tr>
                        </thead>
                        <tbody>
                            <tr v-if="!movements.length">
                                <td colspan="4" class="text-center text-muted py-4" style="font-size:13px;">No movements yet</td>
                            </tr>
                            <tr v-for="m in movements" :key="m.id">
                                <td style="font-size:13px;">{{ fmtDate(m.date) }}</td>
                                <td style="font-size:13px;">{{ m.product?.name }}</td>
                                <td style="font-size:13px;">{{ m.reason }}</td>
                                <td>
                                    <span class="fw-semibold"
                                          :class="m.quantityChanged > 0 ? 'text-success' : 'text-danger'"
                                          style="font-size:13px;">
                                        {{ m.quantityChanged > 0 ? '+' : '' }}{{ m.quantityChanged }}
                                    </span>
                                </td>
                            </tr>
                        </tbody>
                    </table>
                </div>
            </div>
        </div>

        <!-- Purchase Orders Tab -->
        <div v-if="activeTab === 'Purchase Orders'">
            <div class="d-flex justify-content-end mb-3">
                <button class="btn btn-dark btn-sm" @click="showPOForm = true">+ New Purchase Order</button>
            </div>
            <div class="card border">
                <div class="table-responsive">
                    <table class="table table-hover mb-0">
                        <thead style="background:#f9f9f8;">
                            <tr>
                                <th style="font-size:12px; font-weight:500; color:#888;">#</th>
                                <th style="font-size:12px; font-weight:500; color:#888;">SUPPLIER</th>
                                <th style="font-size:12px; font-weight:500; color:#888;">DATE</th>
                                <th style="font-size:12px; font-weight:500; color:#888;">ITEMS</th>
                                <th style="font-size:12px; font-weight:500; color:#888;">STATUS</th>
                                <th style="font-size:12px; font-weight:500; color:#888;">SUPPLIER RESPONSE</th>
                                <th style="font-size:12px; font-weight:500; color:#888;"></th>
                            </tr>
                        </thead>
                        <tbody>
                            <tr v-if="!purchaseOrders.length">
                                <td colspan="6" class="text-center text-muted py-4" style="font-size:13px;">No purchase orders yet</td>
                            </tr>
                            <tr v-for="po in purchaseOrders" :key="po.id">
                                <td style="font-size:13px; color:#888;">#{{ po.id }}</td>
                                <td style="font-size:13px;">{{ po.supplier?.name ?? '—' }}</td>
                                <td style="font-size:13px;">{{ fmtDate(po.orderDate) }}</td>
                                <td style="font-size:13px;">{{ po.items.length }} items</td>
                                <td>
                                    <span class="badge" :class="poStatusBadge(po.status)">{{ po.status }}</span>
                                </td>
                                <td style="font-size:13px;">
                                    <div v-if="po.supplierConfirmed === true">
                                        <span class="badge bg-success mb-1">✓ Confirmed</span>
                                        <p v-if="po.estimatedDeliveryDate" class="mb-0 text-muted" style="font-size:11px;">
                                            ETA: {{ new Date(po.estimatedDeliveryDate).toLocaleDateString() }}
                                        </p>
                                        <p v-if="po.supplierNotes" class="mb-0 text-muted" style="font-size:11px;">
                                            "{{ po.supplierNotes }}"
                                        </p>
                                    </div>
                                    <div v-else-if="po.supplierConfirmed === false">
                                        <span class="badge bg-danger">✗ Rejected</span>
                                        <p v-if="po.supplierNotes" class="mb-0 text-muted" style="font-size:11px;">
                                            "{{ po.supplierNotes }}"
                                        </p>
                                    </div>
                                    <span v-else class="text-muted" style="font-size:12px;">Awaiting response</span>
                                </td>
                                <td>
                                    <div class="d-flex gap-1 justify-content-end">
                                        <button v-if="po.status === 'Pending'"
                                                class="btn btn-sm btn-outline-success"
                                                @click="handleReceive(po.id)">
                                            Mark Received
                                        </button>
                                        <button v-if="po.status === 'Pending'"
                                                class="btn btn-sm btn-outline-danger"
                                                @click="handleCancelPO(po.id)">
                                            Cancel
                                        </button>
                                    </div>
                                </td>
                            </tr>
                        </tbody>
                    </table>
                </div>
            </div>
        </div>

        <!-- Returns Tab -->
        <div v-if="activeTab === 'Returns'">
            <div class="d-flex justify-content-end mb-3">
                <button class="btn btn-dark btn-sm" @click="showReturnForm = true">+ Process Return</button>
            </div>
            <div class="card border">
                <div class="table-responsive">
                    <table class="table table-hover mb-0">
                        <thead style="background:#f9f9f8;">
                            <tr>
                                <th style="font-size:12px; font-weight:500; color:#888;">DATE</th>
                                <th style="font-size:12px; font-weight:500; color:#888;">ORDER ITEM</th>
                                <th style="font-size:12px; font-weight:500; color:#888;">REASON</th>
                                <th style="font-size:12px; font-weight:500; color:#888;">REFUND</th>
                            </tr>
                        </thead>
                        <tbody>
                            <tr v-if="!returns.length">
                                <td colspan="4" class="text-center text-muted py-4" style="font-size:13px;">No returns yet</td>
                            </tr>
                            <tr v-for="r in returns" :key="r.id">
                                <td style="font-size:13px;">{{ fmtDate(r.date) }}</td>
                                <td style="font-size:13px;">
                                    {{ r.orderItem?.product?.name ?? `Item #${r.orderItemId}` }}
                                </td>
                                <td style="font-size:13px;">{{ r.reason }}</td>
                                <td style="font-size:13px; font-weight:500;">{{ fmtMoney(r.refundAmount) }}</td>
                            </tr>
                        </tbody>
                    </table>
                </div>
            </div>
        </div>

        <!-- Purchase Order Form Modal -->
        <div v-if="showPOForm" class="modal d-block" style="background:rgba(0,0,0,0.5);">
            <div class="modal-dialog modal-dialog-centered modal-lg">
                <div class="modal-content">
                    <div class="modal-header">
                        <h5 class="modal-title fw-semibold">New Purchase Order</h5>
                        <button class="btn-close" @click="showPOForm = false"></button>
                    </div>
                    <div class="modal-body">
                        <div class="mb-3">
                            <label class="form-label fw-medium" style="font-size:13px;">Supplier</label>
                            <select v-model="poForm.supplierId" class="form-select">
                                <option :value="undefined">No supplier</option>
                                <option v-for="s in suppliers" :key="s.id" :value="s.id">{{ s.name }}</option>
                            </select>
                        </div>
                        <div class="mb-3">
                            <label class="form-label fw-medium" style="font-size:13px;">Notes</label>
                            <input v-model="poForm.notes" type="text" class="form-control" placeholder="Optional notes" />
                        </div>

                        <!-- Add items -->
                        <div class="mb-3">
                            <label class="form-label fw-medium" style="font-size:13px;">Items</label>
                            <div class="d-flex gap-2 mb-2">
                                <select v-model="poSelectedProduct" class="form-select form-select-sm">
                                    <option :value="undefined">Select product...</option>
                                    <option v-for="p in products" :key="p.id" :value="p.id">{{ p.name }}</option>
                                </select>
                                <input v-model.number="poQty" type="number" min="1" class="form-control form-control-sm" style="max-width:80px;" placeholder="Qty" />
                                <input v-model.number="poCostPrice" type="number" min="0" step="0.01" class="form-control form-control-sm" style="max-width:100px;" placeholder="Cost $" />
                                <button class="btn btn-dark btn-sm" @click="addPOItem">Add</button>
                            </div>
                            <table v-if="poForm.items.length" class="table table-sm">
                                <thead>
                                    <tr>
                                        <th style="font-size:12px; color:#888;">PRODUCT</th>
                                        <th style="font-size:12px; color:#888;">QTY</th>
                                        <th style="font-size:12px; color:#888;">COST</th>
                                        <th></th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <tr v-for="(item, i) in poForm.items" :key="i">
                                        <td style="font-size:13px;">{{ getProductName(item.productId) }}</td>
                                        <td style="font-size:13px;">{{ item.quantity }}</td>
                                        <td style="font-size:13px;">{{ fmtMoney(item.costPrice) }}</td>
                                        <td>
                                            <button class="btn btn-sm btn-outline-danger" @click="poForm.items.splice(i, 1)">✕</button>
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                            <p v-else class="text-muted" style="font-size:13px;">No items added</p>
                        </div>
                    </div>
                    <div class="modal-footer">
                        <button class="btn btn-outline-secondary btn-sm" @click="showPOForm = false">Cancel</button>
                        <button class="btn btn-dark btn-sm"
                                @click="submitPO"
                                :disabled="!poForm.items.length || poLoading">
                            {{ poLoading ? 'Creating...' : 'Create Purchase Order' }}
                        </button>
                    </div>
                </div>
            </div>
        </div>

        <!-- Return Form Modal -->
        <div v-if="showReturnForm" class="modal d-block" style="background:rgba(0,0,0,0.5);">
            <div class="modal-dialog modal-dialog-centered">
                <div class="modal-content">
                    <div class="modal-header">
                        <h5 class="modal-title fw-semibold">Process Return</h5>
                        <button class="btn-close" @click="showReturnForm = false"></button>
                    </div>
                    <div class="modal-body">
                        <div class="mb-3">
                            <label class="form-label fw-medium" style="font-size:13px;">Order Item ID</label>
                            <input v-model.number="returnForm.orderItemId"
                                   type="number"
                                   class="form-control"
                                   placeholder="Enter order item ID" />
                            <small class="text-muted">Find the order item ID in the Orders page</small>
                        </div>
                        <div class="mb-3">
                            <label class="form-label fw-medium" style="font-size:13px;">Reason *</label>
                            <input v-model="returnForm.reason" type="text" class="form-control" placeholder="e.g. Defective, wrong item..." />
                        </div>
                        <div class="mb-3">
                            <label class="form-label fw-medium" style="font-size:13px;">Refund amount</label>
                            <input v-model.number="returnForm.refundAmount" type="number" min="0" step="0.01" class="form-control" />
                        </div>
                    </div>
                    <div class="modal-footer">
                        <button class="btn btn-outline-secondary btn-sm" @click="showReturnForm = false">Cancel</button>
                        <button class="btn btn-dark btn-sm" @click="submitReturn" :disabled="returnLoading">
                            {{ returnLoading ? 'Processing...' : 'Process Return' }}
                        </button>
                    </div>
                </div>
            </div>
        </div>

    </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useToast } from 'vue-toastification'
import { getStockMovements } from '../../api/orders'
import { getProducts } from '../../api/products'
import { getSuppliers } from '../../api/suppliers'
import {
  getPurchaseOrders, createPurchaseOrder,
  receivePurchaseOrder, cancelPurchaseOrder
} from '../../api/purchaseOrders'
import client from '../../api/client'
import type { Product, Supplier, StockMovement, PurchaseOrder, Return } from '../../types'

const toast = useToast()
const tabs = ['Stock Movements', 'Purchase Orders', 'Returns']
const activeTab = ref('Stock Movements')

const movements = ref<StockMovement[]>([])
const purchaseOrders = ref<PurchaseOrder[]>([])
const returns = ref<Return[]>([])
const products = ref<Product[]>([])
const suppliers = ref<Supplier[]>([])
const movementProductId = ref<number | undefined>()

// PO form
const showPOForm = ref(false)
const poLoading = ref(false)
const poSelectedProduct = ref<number | undefined>()
const poQty = ref(1)
const poCostPrice = ref(0)
const poForm = ref<{
  supplierId?: number
  notes?: string
  items: { productId: number; quantity: number; costPrice: number }[]
}>({ items: [] })

// Return form
const showReturnForm = ref(false)
const returnLoading = ref(false)
const returnForm = ref({ orderItemId: 0, reason: '', refundAmount: 0 })

const fmtDate = (d: string) => new Date(d).toLocaleDateString()
const fmtMoney = (n: number) =>
  `$${n.toLocaleString('en', { minimumFractionDigits: 2, maximumFractionDigits: 2 })}`

const poStatusBadge = (s: string) => ({
  'Pending': 'bg-warning text-dark',
  'Received': 'bg-success',
  'Cancelled': 'bg-secondary'
}[s] ?? 'bg-light')

const getProductName = (id: number) =>
  products.value.find(p => p.id === id)?.name ?? '—'

const loadMovements = async () => {
  try {
    const res = await getStockMovements(movementProductId.value)
    movements.value = res.data
  } catch {
    toast.error('Failed to load movements')
  }
}

const loadPurchaseOrders = async () => {
  try {
    const res = await getPurchaseOrders()
    purchaseOrders.value = res.data
  } catch {
    toast.error('Failed to load purchase orders')
  }
}

const loadReturns = async () => {
  try {
    const res = await client.get('/returns')
    returns.value = res.data
  } catch {
    toast.error('Failed to load returns')
  }
}

onMounted(async () => {
  const [prods, sups] = await Promise.allSettled([
    getProducts({ pageSize: 100 }),
    getSuppliers()
  ])
  if (prods.status === 'fulfilled') products.value = prods.value.data.items
  if (sups.status === 'fulfilled') suppliers.value = sups.value.data

  await Promise.allSettled([loadMovements(), loadPurchaseOrders(), loadReturns()])
})

const addPOItem = () => {
  if (!poSelectedProduct.value || poQty.value < 1) return
  poForm.value.items.push({
    productId: poSelectedProduct.value,
    quantity: poQty.value,
    costPrice: poCostPrice.value
  })
  poSelectedProduct.value = undefined
  poQty.value = 1
  poCostPrice.value = 0
}

const submitPO = async () => {
  poLoading.value = true
  try {
    await createPurchaseOrder(poForm.value)
    toast.success('Purchase order created')
    showPOForm.value = false
    poForm.value = { items: [] }
    await loadPurchaseOrders()
  } catch {
    toast.error('Failed to create purchase order')
  } finally {
    poLoading.value = false
  }
}

const handleReceive = async (id: number) => {
  try {
    await receivePurchaseOrder(id)
    toast.success('Stock received and updated!')
    await loadPurchaseOrders()
    await loadMovements()
  } catch {
    toast.error('Failed to receive purchase order')
  }
}

const handleCancelPO = async (id: number) => {
  if (!confirm('Cancel this purchase order?')) return
  try {
    await cancelPurchaseOrder(id)
    toast.success('Purchase order cancelled')
    await loadPurchaseOrders()
  } catch {
    toast.error('Failed to cancel purchase order')
  }
}

const submitReturn = async () => {
  if (!returnForm.value.reason) {
    toast.error('Reason is required')
    return
  }
  returnLoading.value = true
  try {
    await client.post('/returns', returnForm.value)
    toast.success('Return processed — stock restored')
    showReturnForm.value = false
    returnForm.value = { orderItemId: 0, reason: '', refundAmount: 0 }
    await loadReturns()
    await loadMovements()
  } catch (e: any) {
    toast.error(e.response?.data ?? 'Failed to process return')
  } finally {
    returnLoading.value = false
  }
}
</script>