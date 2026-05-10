<template>
    <div class="p-4">
        <!-- Header -->
        <div class="d-flex justify-content-between align-items-center mb-4">
            <div>
                <h4 class="fw-semibold mb-0">Bundles</h4>
                <p class="text-muted mb-0" style="font-size:13px;">
                    Create product bundles sold at one price
                </p>
            </div>
            <button class="btn btn-dark btn-sm" @click="openCreate">+ New Bundle</button>
        </div>

        <!-- Bundle cards -->
        <div v-if="loading" class="text-center text-muted py-5">Loading...</div>
        <div v-else-if="!bundles.length" class="text-center text-muted py-5">
            No bundles yet — create one to get started
        </div>
        <div v-else class="row g-3 mb-4">
            <div v-for="b in bundles" :key="b.id" class="col-md-6 col-lg-4">
                <div class="card border h-100">
                    <div class="card-body">
                        <div class="d-flex justify-content-between align-items-start mb-2">
                            <div>
                                <h6 class="fw-semibold mb-0">{{ b.name }}</h6>
                                <p class="text-muted mb-0" style="font-size:12px;">{{ b.description }}</p>
                            </div>
                            <span class="badge"
                                  :class="b.isActive ? 'bg-success' : 'bg-secondary'"
                                  style="font-size:11px;">
                                {{ b.isActive ? 'Active' : 'Inactive' }}
                            </span>
                        </div>

                        <!-- Items -->
                        <div class="mb-3">
                            <div v-for="item in b.items"
                                 :key="item.id"
                                 class="d-flex justify-content-between py-1"
                                 style="border-bottom:1px solid #f5f5f5; font-size:13px;">
                                <span>{{ item.productName }}</span>
                                <span class="text-muted">x{{ item.quantity }}</span>
                            </div>
                        </div>

                        <!-- Pricing -->
                        <div class="d-flex justify-content-between align-items-center mb-3">
                            <div>
                                <p class="mb-0 text-muted" style="font-size:11px; text-decoration:line-through;">
                                    Originally ${{ b.originalTotal.toFixed(2) }}
                                </p>
                                <p class="mb-0 fw-semibold" style="font-size:16px;">
                                    ${{ b.bundlePrice.toFixed(2) }}
                                </p>
                            </div>
                            <span class="badge bg-success" style="font-size:12px;">
                                Save ${{ b.savings.toFixed(2) }}
                            </span>
                        </div>

                        <!-- Actions -->
                        <div class="d-flex gap-2">
                            <button class="btn btn-sm btn-outline-secondary flex-grow-1"
                                    @click="handleToggle(b)">
                                {{ b.isActive ? 'Deactivate' : 'Activate' }}
                            </button>
                            <button class="btn btn-sm btn-outline-dark" @click="openEdit(b)">Edit</button>
                            <button class="btn btn-sm btn-outline-danger" @click="handleDelete(b)">Delete</button>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <!-- Create / Edit Modal -->
        <div v-if="showForm" class="modal d-block" style="background:rgba(0,0,0,0.5);">
            <div class="modal-dialog modal-dialog-centered modal-lg">
                <div class="modal-content">
                    <div class="modal-header">
                        <h5 class="modal-title fw-semibold">
                            {{ editingId ? 'Edit Bundle' : 'New Bundle' }}
                        </h5>
                        <button class="btn-close" @click="showForm = false"></button>
                    </div>
                    <div class="modal-body">
                        <div class="row g-3">
                            <div class="col-md-8">
                                <label class="form-label fw-medium" style="font-size:13px;">Bundle name *</label>
                                <input v-model="form.name"
                                       type="text"
                                       class="form-control"
                                       placeholder="e.g. Tablet Starter Pack" />
                            </div>
                            <div class="col-md-4">
                                <label class="form-label fw-medium" style="font-size:13px;">Bundle price *</label>
                                <div class="input-group">
                                    <span class="input-group-text">$</span>
                                    <input v-model.number="form.bundlePrice"
                                           type="number"
                                           min="0.01"
                                           step="0.01"
                                           class="form-control" />
                                </div>
                            </div>
                            <div class="col-12">
                                <label class="form-label fw-medium" style="font-size:13px;">Description</label>
                                <input v-model="form.description"
                                       type="text"
                                       class="form-control"
                                       placeholder="Optional description" />
                            </div>

                            <!-- Add items -->
                            <div class="col-12">
                                <label class="form-label fw-medium" style="font-size:13px;">Products in bundle *</label>
                                <div class="d-flex gap-2 mb-2">
                                    <select v-model="selectedProductId" class="form-select form-select-sm">
                                        <option :value="undefined">Select product...</option>
                                        <option v-for="p in allProducts" :key="p.id" :value="p.id">
                                            {{ p.name }} — ${{ p.price.toFixed(2) }}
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

                                <!-- Items list -->
                                <div v-if="form.items.length">
                                    <div v-for="(item, i) in form.items"
                                         :key="i"
                                         class="d-flex justify-content-between align-items-center py-2"
                                         style="border-bottom:1px solid #f5f5f5; font-size:13px;">
                                        <span>{{ getProductName(item.productId) }}</span>
                                        <div class="d-flex align-items-center gap-2">
                                            <span class="text-muted">x{{ item.quantity }}</span>
                                            <span class="text-muted">
                                                ${{ (getProductPrice(item.productId) * item.quantity).toFixed(2) }}
                                            </span>
                                            <button class="btn btn-sm btn-outline-danger"
                                                    @click="form.items.splice(i, 1)">
                                                ✕
                                            </button>
                                        </div>
                                    </div>
                                    <div class="d-flex justify-content-between mt-2 fw-medium" style="font-size:13px;">
                                        <span>Original total</span>
                                        <span>${{ originalTotal.toFixed(2) }}</span>
                                    </div>
                                    <div v-if="form.bundlePrice > 0"
                                         class="d-flex justify-content-between text-success fw-medium"
                                         style="font-size:13px;">
                                        <span>Savings</span>
                                        <span>${{ (originalTotal - form.bundlePrice).toFixed(2) }}</span>
                                    </div>
                                </div>
                                <p v-else class="text-muted" style="font-size:13px;">No products added yet</p>
                            </div>
                        </div>
                    </div>
                    <div class="modal-footer">
                        <button class="btn btn-outline-secondary btn-sm" @click="showForm = false">Cancel</button>
                        <button class="btn btn-dark btn-sm"
                                @click="submitForm"
                                :disabled="formLoading || !form.items.length">
                            {{ formLoading ? 'Saving...' : (editingId ? 'Save changes' : 'Create bundle') }}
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
import {
  getBundles, createBundle, updateBundle,
  toggleBundle, deleteBundle
} from '../../api/bundles'
import { getProducts } from '../../api/products'
import type { Bundle } from '../../types'

const toast = useToast()
const bundles = ref<Bundle[]>([])
const loading = ref(false)
const showForm = ref(false)
const formLoading = ref(false)
const editingId = ref<number | null>(null)
const allProducts = ref<any[]>([])
const selectedProductId = ref<number | undefined>()
const selectedQty = ref(1)

const form = ref<{
  name: string
  description: string
  bundlePrice: number
  items: { productId: number; quantity: number }[]
}>({
  name: '',
  description: '',
  bundlePrice: 0,
  items: []
})

const originalTotal = computed(() =>
  form.value.items.reduce((sum, item) => {
    const p = allProducts.value.find(x => x.id === item.productId)
    return sum + (p?.price ?? 0) * item.quantity
  }, 0)
)

const getProductName = (id: number) =>
  allProducts.value.find(p => p.id === id)?.name ?? '—'

const getProductPrice = (id: number) =>
  allProducts.value.find(p => p.id === id)?.price ?? 0

const loadBundles = async () => {
  loading.value = true
  try {
    const res = await getBundles()
    bundles.value = res.data
  } catch {
    toast.error('Failed to load bundles')
  } finally {
    loading.value = false
  }
}

onMounted(async () => {
  await loadBundles()
  const res = await getProducts({ pageSize: 100 })
  allProducts.value = res.data.items
})

const addItem = () => {
  if (!selectedProductId.value || selectedQty.value < 1) return
  const existing = form.value.items.find(i => i.productId === selectedProductId.value)
  if (existing) {
    existing.quantity += selectedQty.value
  } else {
    form.value.items.push({
      productId: selectedProductId.value,
      quantity: selectedQty.value
    })
  }
  selectedProductId.value = undefined
  selectedQty.value = 1
}

const openCreate = () => {
  editingId.value = null
  form.value = { name: '', description: '', bundlePrice: 0, items: [] }
  selectedProductId.value = undefined
  selectedQty.value = 1
  showForm.value = true
}

const openEdit = (b: Bundle) => {
  editingId.value = b.id
  form.value = {
    name: b.name,
    description: b.description ?? '',
    bundlePrice: b.bundlePrice,
    items: b.items.map(i => ({ productId: i.productId, quantity: i.quantity }))
  }
  showForm.value = true
}

const submitForm = async () => {
  if (!form.value.name || form.value.bundlePrice <= 0) {
    toast.error('Name and bundle price are required')
    return
  }
  formLoading.value = true
  try {
    if (editingId.value) {
      await updateBundle(editingId.value, form.value)
      toast.success('Bundle updated')
    } else {
      await createBundle(form.value)
      toast.success('Bundle created')
    }
    showForm.value = false
    await loadBundles()
  } catch {
    toast.error('Failed to save bundle')
  } finally {
    formLoading.value = false
  }
}

const handleToggle = async (b: Bundle) => {
  try {
    await toggleBundle(b.id)
    toast.success(`Bundle ${b.isActive ? 'deactivated' : 'activated'}`)
    await loadBundles()
  } catch {
    toast.error('Failed to toggle bundle')
  }
}

const handleDelete = async (b: Bundle) => {
  if (!confirm(`Delete "${b.name}"?`)) return
  try {
    await deleteBundle(b.id)
    toast.success('Bundle deleted')
    await loadBundles()
  } catch {
    toast.error('Failed to delete bundle')
  }
}
</script>