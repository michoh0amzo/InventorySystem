<template>
    <div style="max-width:800px; margin:0 auto;">
        <div class="d-flex justify-content-between align-items-center mb-4">
            <div>
                <h4 class="fw-semibold mb-0">My Purchase Orders</h4>
                <p class="text-muted mb-0" style="font-size:13px;">
                    Review and confirm orders from the store
                </p>
            </div>
        </div>

        <div v-if="loading" class="text-center text-muted py-5">Loading...</div>
        <div v-else-if="!orders.length" class="text-center text-muted py-5">
            No purchase orders yet
        </div>

        <div v-else class="d-flex flex-column gap-3">
            <div v-for="po in orders"
                 :key="po.id"
                 class="card border">
                <div class="card-body">
                    <!-- Header -->
                    <div class="d-flex justify-content-between align-items-start mb-3">
                        <div>
                            <h6 class="fw-semibold mb-0">Purchase Order #{{ po.id }}</h6>
                            <p class="text-muted mb-0" style="font-size:12px;">
                                Ordered: {{ fmtDate(po.orderDate) }}
                            </p>
                        </div>
                        <div class="d-flex gap-2 align-items-center">
                            <span class="badge" :class="statusBadge(po.status)">{{ po.status }}</span>
                            <span v-if="po.supplierConfirmed !== null && po.supplierConfirmed !== undefined"
                                  class="badge"
                                  :class="po.supplierConfirmed ? 'bg-success' : 'bg-danger'">
                                {{ po.supplierConfirmed ? '✓ Confirmed' : '✗ Rejected' }}
                            </span>
                        </div>
                    </div>

                    <!-- Items -->
                    <table class="table table-sm mb-3">
                        <thead>
                            <tr>
                                <th style="font-size:12px; color:#888;">PRODUCT</th>
                                <th style="font-size:12px; color:#888;">QTY</th>
                                <th style="font-size:12px; color:#888;">UNIT COST</th>
                                <th style="font-size:12px; color:#888;" class="text-end">TOTAL</th>
                            </tr>
                        </thead>
                        <tbody>
                            <tr v-for="item in po.items" :key="item.productId">
                                <td style="font-size:13px;">{{ item.productName }}</td>
                                <td style="font-size:13px;">{{ item.quantity }}</td>
                                <td style="font-size:13px;">${{ item.costPrice.toFixed(2) }}</td>
                                <td style="font-size:13px;" class="text-end">
                                    ${{ (item.quantity * item.costPrice).toFixed(2) }}
                                </td>
                            </tr>
                        </tbody>
                        <tfoot>
                            <tr>
                                <td colspan="3" class="text-end fw-semibold" style="font-size:13px;">Total</td>
                                <td class="text-end fw-semibold" style="font-size:14px;">
                                    ${{ orderTotal(po).toFixed(2) }}
                                </td>
                            </tr>
                        </tfoot>
                    </table>

                    <!-- Store notes -->
                    <div v-if="po.notes" class="alert alert-light py-2 mb-3" style="font-size:13px;">
                        <strong>Store notes:</strong> {{ po.notes }}
                    </div>

                    <!-- ETA and supplier notes if confirmed -->
                    <div v-if="po.supplierConfirmed" class="mb-3">
                        <p class="mb-1" style="font-size:13px;">
                            <strong>Your ETA:</strong>
                            {{ po.estimatedDeliveryDate ? fmtDate(po.estimatedDeliveryDate) : 'Not set' }}
                        </p>
                        <p v-if="po.supplierNotes" class="mb-0" style="font-size:13px;">
                            <strong>Your notes:</strong> {{ po.supplierNotes }}
                        </p>
                    </div>

                    <!-- Shipment label for confirmed orders -->
                    <div v-if="po.status === 'Pending' && po.supplierConfirmed === true" class="border-top pt-3 mb-3">
                        <button class="btn btn-dark btn-sm" @click="printLabel(po)">Print shipment QR</button>
                        <button class="btn btn-outline-secondary btn-sm ms-2" @click="copyLabel(po.id)">Copy shipment reference</button>
                    </div>

                    <!-- Confirm / Reject form (only for pending unconfirmed POs) -->
                    <div v-if="po.status === 'Pending' && (po.supplierConfirmed === null || po.supplierConfirmed === undefined)"
                         class="border-top pt-3">
                        <p class="fw-medium mb-2" style="font-size:13px;">Respond to this order:</p>
                        <div class="row g-2 mb-2">
                            <div class="col-md-6">
                                <label class="form-label" style="font-size:12px;">Expected delivery date</label>
                                <input v-model="etaInputs[po.id]"
                                       type="date"
                                       class="form-control form-control-sm" />
                            </div>
                            <div class="col-md-6">
                                <label class="form-label" style="font-size:12px;">Notes to store (optional)</label>
                                <input v-model="notesInputs[po.id]"
                                       type="text"
                                       class="form-control form-control-sm"
                                       placeholder="e.g. Will ship Monday" />
                            </div>
                        </div>
                        <div class="d-flex gap-2">
                            <button class="btn btn-success btn-sm"
                                    @click="handleConfirm(po.id, true)"
                                    :disabled="confirming === po.id">
                                ✓ Confirm order
                            </button>
                            <button class="btn btn-outline-danger btn-sm"
                                    @click="handleConfirm(po.id, false)"
                                    :disabled="confirming === po.id">
                                ✗ Reject order
                            </button>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</template>

<script setup lang="ts">
    import { ref, onMounted } from 'vue'
    import { useToast } from 'vue-toastification'
    import { getMyOrders, confirmOrder } from '../../api/supplierPortal'
    import type { SupplierPurchaseOrder } from '../../types'

    const toast = useToast()
    const orders = ref<SupplierPurchaseOrder[]>([])
    const loading = ref(false)
    const confirming = ref<number | null>(null)
    const etaInputs = ref<Record<number, string>>({})
    const notesInputs = ref<Record<number, string>>({})

    const fmtDate = (d: string) => new Date(d).toLocaleDateString()

    const statusBadge = (s: string) => ({
        'Pending': 'bg-warning text-dark',
        'Received': 'bg-success',
        'Cancelled': 'bg-secondary'
    }[s] ?? 'bg-light text-dark')

    const orderTotal = (po: SupplierPurchaseOrder) =>
        po.items.reduce((sum, i) => sum + i.quantity * i.costPrice, 0)

    const loadOrders = async () => {
        loading.value = true
        try {
            const res = await getMyOrders()
            orders.value = res.data
        } catch {
            toast.error('Failed to load orders')
        } finally {
            loading.value = false
        }
    }

    const handleConfirm = async (poId: number, confirmed: boolean) => {
        confirming.value = poId
        try {
            await confirmOrder(poId, {
                confirmed,
                estimatedDeliveryDate: etaInputs.value[poId]
                    ? new Date(etaInputs.value[poId]).toISOString()
                    : undefined,
                supplierNotes: notesInputs.value[poId] || undefined
            })
            toast.success(confirmed ? 'Order confirmed!' : 'Order rejected')
            await loadOrders()
        } catch {
            toast.error('Failed to respond to order')
        } finally {
            confirming.value = null
        }
    }

    // Generate labels locally; no shipment data is sent to an external QR service.
    const copyLabel = async (id: number) => {
        try {
            await navigator.clipboard.writeText(`INV-PO:${id}`)
            toast.success('Shipment reference copied')
        } catch {
            toast.error('Clipboard unavailable')
        }
    }

    const printLabel = async (po: SupplierPurchaseOrder) => {
        const popup = window.open('', '_blank', 'width=600,height=500')
        if (!popup) { toast.error('Allow popups to print labels'); return }
        try {
            const { shipmentQrSvg } = await import('../../utils/shipmentQr')
            const doc = popup.document
            doc.title = 'Shipment PO-' + po.id
            const heading = doc.createElement('h1')
            heading.textContent = 'InventorySystem | PO #' + po.id
            const qr = doc.createElement('div')
            qr.innerHTML = shipmentQrSvg('INV-PO:' + po.id)
            const details = doc.createElement('p')
            details.textContent = 'Total units: ' + po.items.reduce((sum, item) => sum + item.quantity, 0)
            doc.body.style.cssText = 'font-family:Arial,sans-serif;text-align:center;padding:24px'
            doc.body.append(heading, qr, details)
            popup.focus()
            popup.print()
        } catch {
            popup.close()
            toast.error('Unable to create label')
        }
    }

    onMounted(loadOrders)
</script>