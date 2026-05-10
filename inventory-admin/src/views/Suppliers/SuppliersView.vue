<template>
    <div class="p-4">
        <div class="d-flex justify-content-between align-items-center mb-4">
            <h4 class="fw-semibold mb-0">Suppliers</h4>
            <button class="btn btn-dark btn-sm" @click="openCreate">+ Add Supplier</button>
        </div>

        <div class="card border">
            <div class="table-responsive">
                <table class="table table-hover mb-0">
                    <thead style="background:#f9f9f8;">
                        <tr>
                            <th style="font-size:12px; font-weight:500; color:#888;">NAME</th>
                            <th style="font-size:12px; font-weight:500; color:#888;">CONTACT</th>
                            <th style="font-size:12px; font-weight:500; color:#888;">PHONE</th>
                            <th style="font-size:12px; font-weight:500; color:#888;">EMAIL</th>
                            <th style="font-size:12px; font-weight:500; color:#888;">PRODUCTS</th>
                            <th style="font-size:12px; font-weight:500; color:#888;"></th>
                        </tr>
                    </thead>
                    <tbody>
                        <tr v-if="!suppliers.length">
                            <td colspan="6" class="text-center text-muted py-4" style="font-size:13px;">No suppliers yet</td>
                        </tr>
                        <tr v-for="s in suppliers" :key="s.id">
                            <td style="font-size:13px; font-weight:500;">{{ s.name }}</td>
                            <td style="font-size:13px;">{{ s.contactPerson ?? '—' }}</td>
                            <td style="font-size:13px;">{{ s.phone ?? '—' }}</td>
                            <td style="font-size:13px;">{{ s.email ?? '—' }}</td>
                            <td style="font-size:13px;">{{ s.products?.length ?? 0 }} products</td>
                            <td>
                                <div class="d-flex gap-1 justify-content-end">
                                    <button class="btn btn-sm btn-outline-dark" @click="openEdit(s)">Edit</button>
                                    <button class="btn btn-sm btn-outline-danger" @click="handleDelete(s)">Delete</button>
                                </div>
                            </td>
                        </tr>
                    </tbody>
                </table>
            </div>
        </div>

        <!-- Add / Edit Modal -->
        <div v-if="showForm" class="modal d-block" style="background:rgba(0,0,0,0.5);">
            <div class="modal-dialog modal-dialog-centered">
                <div class="modal-content">
                    <div class="modal-header">
                        <h5 class="modal-title fw-semibold">{{ editing ? 'Edit Supplier' : 'Add Supplier' }}</h5>
                        <button class="btn-close" @click="showForm = false"></button>
                    </div>
                    <div class="modal-body">
                        <div class="mb-3">
                            <label class="form-label fw-medium" style="font-size:13px;">Name *</label>
                            <input v-model="form.name" type="text" class="form-control" />
                        </div>
                        <div class="mb-3">
                            <label class="form-label fw-medium" style="font-size:13px;">Contact person</label>
                            <input v-model="form.contactPerson" type="text" class="form-control" />
                        </div>
                        <div class="mb-3">
                            <label class="form-label fw-medium" style="font-size:13px;">Phone</label>
                            <input v-model="form.phone" type="text" class="form-control" />
                        </div>
                        <div class="mb-3">
                            <label class="form-label fw-medium" style="font-size:13px;">Email</label>
                            <input v-model="form.email" type="email" class="form-control" />
                        </div>
                        <div class="mb-3">
                            <label class="form-label fw-medium" style="font-size:13px;">Address</label>
                            <input v-model="form.address" type="text" class="form-control" />
                        </div>
                    </div>
                    <div class="modal-footer">
                        <button class="btn btn-outline-secondary btn-sm" @click="showForm = false">Cancel</button>
                        <button class="btn btn-dark btn-sm" @click="submitForm" :disabled="loading">
                            {{ loading ? 'Saving...' : (editing ? 'Save changes' : 'Add supplier') }}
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
import { getSuppliers, createSupplier, updateSupplier, deleteSupplier } from '../../api/suppliers'
import type { Supplier } from '../../types'

const toast = useToast()
const suppliers = ref<Supplier[]>([])
const showForm = ref(false)
const loading = ref(false)
const editing = ref<Supplier | null>(null)

const form = ref({
  name: '', contactPerson: '', phone: '', email: '', address: ''
})

const loadSuppliers = async () => {
  try {
    const res = await getSuppliers()
    suppliers.value = res.data
  } catch {
    toast.error('Failed to load suppliers')
  }
}

onMounted(loadSuppliers)

const openCreate = () => {
  editing.value = null
  form.value = { name: '', contactPerson: '', phone: '', email: '', address: '' }
  showForm.value = true
}

const openEdit = (s: Supplier) => {
  editing.value = s
  form.value = {
    name: s.name,
    contactPerson: s.contactPerson ?? '',
    phone: s.phone ?? '',
    email: s.email ?? '',
    address: s.address ?? ''
  }
  showForm.value = true
}

const submitForm = async () => {
  if (!form.value.name) { toast.error('Name is required'); return }
  loading.value = true
  try {
    if (editing.value) {
      await updateSupplier(editing.value.id, { ...form.value, id: editing.value.id })
      toast.success('Supplier updated')
    } else {
      await createSupplier(form.value)
      toast.success('Supplier added')
    }
    showForm.value = false
    await loadSuppliers()
  } catch {
    toast.error('Failed to save supplier')
  } finally {
    loading.value = false
  }
}

const handleDelete = async (s: Supplier) => {
  if (!confirm(`Delete "${s.name}"?`)) return
  try {
    await deleteSupplier(s.id)
    toast.success('Supplier deleted')
    await loadSuppliers()
  } catch {
    toast.error('Failed to delete supplier — they may have products assigned')
  }
}
</script>