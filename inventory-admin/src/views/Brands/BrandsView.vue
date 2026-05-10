<template>
    <div class="p-4">
        <!-- Header -->
        <div class="d-flex align-items-center justify-content-between mb-4">
            <div>
                <h4 class="mb-0 fw-semibold">Brands</h4>
                <p class="text-muted mb-0" style="font-size:13px;">Manage product brands</p>
            </div>
            <button class="btn btn-dark btn-sm px-3" @click="openCreate">+ New Brand</button>
        </div>

        <!-- Table -->
        <div class="card border-0 shadow-sm">
            <div class="card-body p-0">
                <div v-if="loading" class="text-center py-5 text-muted">Loading...</div>
                <div v-else-if="brands.length === 0" class="text-center py-5 text-muted">
                    No brands yet. Create one to get started.
                </div>
                <table v-else class="table mb-0 align-middle">
                    <thead style="background:#f5f5f5;">
                        <tr>
                            <th class="px-4 py-3 fw-semibold" style="font-size:13px;">Name</th>
                            <th class="px-4 py-3 fw-semibold" style="font-size:13px;">Description</th>
                            <th class="px-4 py-3 fw-semibold" style="font-size:13px;">Products</th>
                            <th class="px-4 py-3 fw-semibold" style="font-size:13px;">Actions</th>
                        </tr>
                    </thead>
                    <tbody>
                        <tr v-for="brand in brands" :key="brand.id" style="border-top:1px solid #f0f0f0;">
                            <td class="px-4 py-3 fw-medium">{{ brand.name }}</td>
                            <td class="px-4 py-3 text-muted" style="font-size:13px;">{{ brand.description || '—' }}</td>
                            <td class="px-4 py-3">
                                <span class="badge" style="background:#f0f0f0; color:#333;">{{ brand.productCount }}</span>
                            </td>
                            <td class="px-4 py-3">
                                <button class="btn btn-sm btn-outline-secondary me-2" @click="openEdit(brand)">Edit</button>
                                <button class="btn btn-sm btn-outline-danger" @click="confirmDelete(brand)">Delete</button>
                            </td>
                        </tr>
                    </tbody>
                </table>
            </div>
        </div>

        <!-- Modal -->
        <div v-if="showModal" class="modal-backdrop-custom" @click.self="closeModal">
            <div class="modal-box">
                <h6 class="fw-semibold mb-3">{{ editingId ? 'Edit Brand' : 'New Brand' }}</h6>
                <div class="mb-3">
                    <label class="form-label" style="font-size:13px;">Name *</label>
                    <input v-model="form.name" type="text" class="form-control form-control-sm" placeholder="e.g. Apple" />
                </div>
                <div class="mb-4">
                    <label class="form-label" style="font-size:13px;">Description</label>
                    <textarea v-model="form.description" class="form-control form-control-sm" rows="2"
                              placeholder="Optional description" />
                </div>
                <div class="d-flex justify-content-end gap-2">
                    <button class="btn btn-sm btn-outline-secondary" @click="closeModal">Cancel</button>
                    <button class="btn btn-sm btn-dark px-3" @click="save" :disabled="saving">
                        {{ saving ? 'Saving...' : 'Save' }}
                    </button>
                </div>
            </div>
        </div>
    </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useToast } from 'vue-toastification'
import api from '../../api'

const toast = useToast()

interface Brand {
  id: number
  name: string
  description?: string
  productCount: number
}

const brands = ref<Brand[]>([])
const loading = ref(true)
const showModal = ref(false)
const saving = ref(false)
const editingId = ref<number | null>(null)
const form = ref({ name: '', description: '' })

const fetchBrands = async () => {
  try {
    loading.value = true
    const res = await api.get('/brands')
    brands.value = res.data
  } catch {
    toast.error('Failed to load brands')
  } finally {
    loading.value = false
  }
}

const openCreate = () => {
  editingId.value = null
  form.value = { name: '', description: '' }
  showModal.value = true
}

const openEdit = (brand: Brand) => {
  editingId.value = brand.id
  form.value = { name: brand.name, description: brand.description || '' }
  showModal.value = true
}

const closeModal = () => {
  showModal.value = false
}

const save = async () => {
  if (!form.value.name.trim()) {
    toast.error('Name is required')
    return
  }
  try {
    saving.value = true
    if (editingId.value) {
      await api.put(`/brands/${editingId.value}`, form.value)
      toast.success('Brand updated')
    } else {
      await api.post('/brands', form.value)
      toast.success('Brand created')
    }
    closeModal()
    await fetchBrands()
  } catch {
    toast.error('Failed to save brand')
  } finally {
    saving.value = false
  }
}

const confirmDelete = async (brand: Brand) => {
  if (!confirm(`Delete "${brand.name}"? Products with this brand will be unassigned.`)) return
  try {
    await api.delete(`/brands/${brand.id}`)
    toast.success('Brand deleted')
    await fetchBrands()
  } catch {
    toast.error('Failed to delete brand')
  }
}

onMounted(fetchBrands)
</script>

<style scoped>
    .modal-backdrop-custom {
        position: fixed;
        inset: 0;
        background: rgba(0,0,0,0.4);
        display: flex;
        align-items: center;
        justify-content: center;
        z-index: 1050;
    }

    .modal-box {
        background: #fff;
        border-radius: 10px;
        padding: 24px;
        width: 100%;
        max-width: 420px;
        box-shadow: 0 8px 32px rgba(0,0,0,0.12);
    }
</style>