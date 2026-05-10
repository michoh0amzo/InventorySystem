<template>
    <div class="p-4">
        <!-- Header -->
        <div class="d-flex justify-content-between align-items-center mb-4">
            <div>
                <h4 class="fw-semibold mb-0">Promotions</h4>
                <p class="text-muted mb-0" style="font-size:13px;">
                    Manage sales events and special prices
                </p>
            </div>
            <button class="btn btn-dark btn-sm" @click="openCreate">+ New Promotion</button>
        </div>

        <!-- Status tabs -->
        <div class="d-flex gap-2 mb-3">
            <button v-for="tab in tabs"
                    :key="tab"
                    class="btn btn-sm"
                    :class="activeTab === tab ? 'btn-dark' : 'btn-outline-secondary'"
                    @click="activeTab = tab">
                {{ tab }}
            </button>
        </div>

        <!-- Table -->
        <div class="card border">
            <div class="table-responsive">
                <table class="table table-hover mb-0">
                    <thead style="background:#f9f9f8;">
                        <tr>
                            <th style="font-size:12px; font-weight:500; color:#888;">NAME</th>
                            <th style="font-size:12px; font-weight:500; color:#888;">DISCOUNT</th>
                            <th style="font-size:12px; font-weight:500; color:#888;">PERIOD</th>
                            <th style="font-size:12px; font-weight:500; color:#888;">TARGETS</th>
                            <th style="font-size:12px; font-weight:500; color:#888;">STATUS</th>
                            <th style="font-size:12px; font-weight:500; color:#888;"></th>
                        </tr>
                    </thead>
                    <tbody>
                        <tr v-if="loading">
                            <td colspan="6" class="text-center text-muted py-4" style="font-size:13px;">Loading...</td>
                        </tr>
                        <tr v-else-if="!filtered.length">
                            <td colspan="6" class="text-center text-muted py-4" style="font-size:13px;">No promotions found</td>
                        </tr>
                        <tr v-for="p in filtered" :key="p.id">
                            <td style="font-size:13px;">
                                <p class="mb-0 fw-medium">{{ p.name }}</p>
                                <p class="mb-0 text-muted" style="font-size:11px;">{{ p.description }}</p>
                            </td>
                            <td style="font-size:13px;">
                                <span class="badge bg-dark">
                                    {{ p.discountType === 'Percentage' ? p.discountValue + '%' : '$' + p.discountValue + ' off' }}
                                </span>
                            </td>
                            <td style="font-size:13px;">
                                <p class="mb-0">{{ fmtDate(p.startDate) }}</p>
                                <p class="mb-0 text-muted" style="font-size:11px;">to {{ fmtDate(p.endDate) }}</p>
                            </td>
                            <td style="font-size:13px;">
                                <div v-if="!p.targets.length" class="text-muted">All products</div>
                                <div v-for="t in p.targets" :key="t.id" style="font-size:11px;">
                                    <span v-if="t.productName">📦 {{ t.productName }}</span>
                                    <span v-if="t.categoryName">📂 {{ t.categoryName }}</span>
                                    <span v-if="t.brandName">🏷️ {{ t.brandName }}</span>
                                </div>
                            </td>
                            <td>
                                <span class="badge"
                                      :class="{
                                      'bg-success' : p.isCurrentlyActive,
                                      'bg-warning text-dark' : !p.isCurrentlyActive && new Date(p.endDate)>
                                    new Date(),
                                    'bg-secondary': new Date(p.endDate) <= new Date()
                                    }"
                                    style="font-size:11px;"
                                    >
                                    {{ p.isCurrentlyActive ? 'Active' : new Date(p.endDate) > new Date() ? 'Scheduled' : 'Expired' }}
                                </span>
                            </td>
                            <td>
                                <div class="d-flex gap-1 justify-content-end">
                                    <button class="btn btn-sm btn-outline-dark" @click="openEdit(p)">Edit</button>
                                    <button class="btn btn-sm btn-outline-danger" @click="handleDelete(p)">Delete</button>
                                </div>
                            </td>
                        </tr>
                    </tbody>
                </table>
            </div>
        </div>

        <!-- Create / Edit Modal -->
        <div v-if="showForm" class="modal d-block" style="background:rgba(0,0,0,0.5);">
            <div class="modal-dialog modal-dialog-centered modal-lg">
                <div class="modal-content">
                    <div class="modal-header">
                        <h5 class="modal-title fw-semibold">
                            {{ editingId ? 'Edit Promotion' : 'New Promotion' }}
                        </h5>
                        <button class="btn-close" @click="showForm = false"></button>
                    </div>
                    <div class="modal-body">
                        <div class="row g-3">
                            <div class="col-12">
                                <label class="form-label fw-medium" style="font-size:13px;">Name *</label>
                                <input v-model="form.name" type="text" class="form-control" placeholder="e.g. Christmas Sale 2026" />
                            </div>
                            <div class="col-12">
                                <label class="form-label fw-medium" style="font-size:13px;">Description</label>
                                <input v-model="form.description" type="text" class="form-control" placeholder="Optional description" />
                            </div>
                            <div class="col-md-6">
                                <label class="form-label fw-medium" style="font-size:13px;">Discount type *</label>
                                <select v-model="form.discountType" class="form-select">
                                    <option value="Percentage">Percentage (%)</option>
                                    <option value="FixedAmount">Fixed amount ($)</option>
                                </select>
                            </div>
                            <div class="col-md-6">
                                <label class="form-label fw-medium" style="font-size:13px;">
                                    Discount value * {{ form.discountType === 'Percentage' ? '(%)' : '($)' }}
                                </label>
                                <input v-model.number="form.discountValue" type="number" min="0.01" step="0.01" class="form-control" />
                            </div>
                            <div class="col-md-6">
                                <label class="form-label fw-medium" style="font-size:13px;">Start date *</label>
                                <input v-model="form.startDate" type="datetime-local" class="form-control" />
                            </div>
                            <div class="col-md-6">
                                <label class="form-label fw-medium" style="font-size:13px;">End date *</label>
                                <input v-model="form.endDate" type="datetime-local" class="form-control" />
                            </div>

                            <!-- Targets -->
                            <div class="col-12">
                                <label class="form-label fw-medium" style="font-size:13px;">
                                    Targets
                                    <span class="text-muted fw-normal">(leave empty to apply to all products)</span>
                                </label>
                                <div class="d-flex gap-2 mb-2">
                                    <select v-model="targetType" class="form-select form-select-sm" style="max-width:140px;">
                                        <option value="product">Product</option>
                                        <option value="category">Category</option>
                                        <option value="brand">Brand</option>
                                    </select>
                                    <select v-if="targetType === 'product'" v-model="targetValue" class="form-select form-select-sm">
                                        <option :value="undefined">Select product...</option>
                                        <option v-for="p in allProducts" :key="p.id" :value="p.id">{{ p.name }}</option>
                                    </select>
                                    <select v-if="targetType === 'category'" v-model="targetValue" class="form-select form-select-sm">
                                        <option :value="undefined">Select category...</option>
                                        <option v-for="c in allCategories" :key="c.id" :value="c.id">{{ c.name }}</option>
                                    </select>
                                    <select v-if="targetType === 'brand'" v-model="targetValue" class="form-select form-select-sm">
                                        <option :value="undefined">Select brand...</option>
                                        <option v-for="b in allBrands" :key="b.id" :value="b.id">{{ b.name }}</option>
                                    </select>
                                    <button class="btn btn-dark btn-sm" @click="addTarget">Add</button>
                                </div>

                                <!-- Target list -->
                                <div v-if="form.targets.length" class="d-flex flex-wrap gap-2">
                                    <span v-for="(t, i) in form.targets"
                                          :key="i"
                                          class="badge d-flex align-items-center gap-1"
                                          style="background:#f0f0f0; color:#333; font-size:12px; padding:6px 10px;">
                                        {{ targetLabel(t) }}
                                        <button @click="form.targets.splice(i, 1)"
                                                style="background:none; border:none; color:#999; cursor:pointer; padding:0; line-height:1;">
                                            ✕
                                        </button>
                                    </span>
                                </div>
                                <p v-else class="text-muted" style="font-size:12px;">No targets — applies to all products</p>
                            </div>
                        </div>
                    </div>
                    <div class="modal-footer">
                        <button class="btn btn-outline-secondary btn-sm" @click="showForm = false">Cancel</button>
                        <button class="btn btn-dark btn-sm" @click="submitForm" :disabled="formLoading">
                            {{ formLoading ? 'Saving...' : (editingId ? 'Save changes' : 'Create promotion') }}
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
import { getPromotions, createPromotion, updatePromotion, deletePromotion } from '../../api/promotions'
import { getProducts } from '../../api/products'
import { getCategories } from '../../api/categories'
import { getBrands } from '../../api/brands'
import type { Promotion } from '../../types'

const toast = useToast()
const tabs = ['All', 'Active', 'Scheduled', 'Expired']
const activeTab = ref('All')
const promotions = ref<Promotion[]>([])
const loading = ref(false)
const showForm = ref(false)
const formLoading = ref(false)
const editingId = ref<number | null>(null)
const allProducts = ref<any[]>([])
const allCategories = ref<any[]>([])
const allBrands = ref<any[]>([])
const targetType = ref<'product' | 'category' | 'brand'>('product')
const targetValue = ref<number | undefined>()

const form = ref<{
  name: string
  description: string
  discountType: 'Percentage' | 'FixedAmount'
  discountValue: number
  startDate: string
  endDate: string
  targets: { productId?: number; categoryId?: number; brandId?: number; label: string }[]
}>({
  name: '',
  description: '',
  discountType: 'Percentage',
  discountValue: 10,
  startDate: '',
  endDate: '',
  targets: []
})

const filtered = computed(() => {
  const now = new Date()
  return promotions.value.filter(p => {
    if (activeTab.value === 'All') return true
    if (activeTab.value === 'Active') return p.isCurrentlyActive
    if (activeTab.value === 'Scheduled') return !p.isCurrentlyActive && new Date(p.endDate) > now
    if (activeTab.value === 'Expired') return new Date(p.endDate) <= now
    return true
  })
})

const fmtDate = (d: string) => new Date(d).toLocaleDateString()

const targetLabel = (t: any) => {
  if (t.productId) return `📦 ${allProducts.value.find(p => p.id === t.productId)?.name ?? 'Product'}`
  if (t.categoryId) return `📂 ${allCategories.value.find(c => c.id === t.categoryId)?.name ?? 'Category'}`
  if (t.brandId) return `🏷️ ${allBrands.value.find(b => b.id === t.brandId)?.name ?? 'Brand'}`
  return '?'
}

const addTarget = () => {
  if (!targetValue.value) return
  const existing = form.value.targets.find(t =>
    (targetType.value === 'product' && t.productId === targetValue.value) ||
    (targetType.value === 'category' && t.categoryId === targetValue.value) ||
    (targetType.value === 'brand' && t.brandId === targetValue.value)
  )
  if (existing) return

  form.value.targets.push({
    productId: targetType.value === 'product' ? targetValue.value : undefined,
    categoryId: targetType.value === 'category' ? targetValue.value : undefined,
    brandId: targetType.value === 'brand' ? targetValue.value : undefined,
    label: ''
  })
  targetValue.value = undefined
}

const loadPromotions = async () => {
  loading.value = true
  try {
    const res = await getPromotions()
    promotions.value = res.data
  } catch {
    toast.error('Failed to load promotions')
  } finally {
    loading.value = false
  }
}

onMounted(async () => {
  await loadPromotions()
  const [prods, cats, brnds] = await Promise.allSettled([
    getProducts({ pageSize: 100 }),
    getCategories(),
    getBrands()
  ])
  if (prods.status === 'fulfilled') allProducts.value = prods.value.data.items
  if (cats.status === 'fulfilled') allCategories.value = cats.value.data
  if (brnds.status === 'fulfilled') allBrands.value = brnds.value.data
})

const resetForm = () => {
  form.value = {
    name: '', description: '', discountType: 'Percentage',
    discountValue: 10, startDate: '', endDate: '', targets: []
  }
  editingId.value = null
  targetType.value = 'product'
  targetValue.value = undefined
}

const openCreate = () => {
  resetForm()
  showForm.value = true
}

const openEdit = (p: Promotion) => {
  editingId.value = p.id
  form.value = {
    name: p.name,
    description: p.description ?? '',
    discountType: p.discountType,
    discountValue: p.discountValue,
    startDate: p.startDate.slice(0, 16),
    endDate: p.endDate.slice(0, 16),
    targets: p.targets.map(t => ({
      productId: t.productId,
      categoryId: t.categoryId,
      brandId: t.brandId,
      label: t.productName ?? t.categoryName ?? t.brandName ?? ''
    }))
  }
  showForm.value = true
}

const submitForm = async () => {
  if (!form.value.name || !form.value.startDate || !form.value.endDate) {
    toast.error('Name, start date and end date are required')
    return
  }
  formLoading.value = true
  try {
    const payload = {
      name: form.value.name,
      description: form.value.description,
      discountType: form.value.discountType,
      discountValue: form.value.discountValue,
      startDate: new Date(form.value.startDate).toISOString(),
      endDate: new Date(form.value.endDate).toISOString(),
      targets: form.value.targets.map(t => ({
        productId: t.productId,
        categoryId: t.categoryId,
        brandId: t.brandId
      }))
    }
    if (editingId.value) {
      await updatePromotion(editingId.value, payload)
      toast.success('Promotion updated')
    } else {
      await createPromotion(payload)
      toast.success('Promotion created')
    }
    showForm.value = false
    await loadPromotions()
  } catch {
    toast.error('Failed to save promotion')
  } finally {
    formLoading.value = false
  }
}

const handleDelete = async (p: Promotion) => {
  if (!confirm(`Delete "${p.name}"?`)) return
  try {
    await deletePromotion(p.id)
    toast.success('Promotion deleted')
    await loadPromotions()
  } catch {
    toast.error('Failed to delete promotion')
  }
}
</script>