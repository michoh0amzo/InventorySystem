<template>
    <div class="p-4">
        <div class="d-flex justify-content-between align-items-center mb-4">
            <h4 class="fw-semibold mb-0">Customers</h4>
            <button class="btn btn-dark btn-sm" @click="openCreate">+ Add Customer</button>
        </div>

        <!-- Search -->
        <div class="mb-3">
            <input v-model="search"
                   type="text"
                   class="form-control form-control-sm"
                   style="max-width:300px;"
                   placeholder="Search customers..." />
        </div>

        <div class="card border">
            <div class="table-responsive">
                <table class="table table-hover mb-0">
                    <thead style="background:#f9f9f8;">
                        <tr>
                            <th style="font-size:12px; font-weight:500; color:#888;">NAME</th>
                            <th style="font-size:12px; font-weight:500; color:#888;">PHONE</th>
                            <th style="font-size:12px; font-weight:500; color:#888;">EMAIL</th>
                            <th style="font-size:12px; font-weight:500; color:#888;">ADDRESS</th>
                            <th style="font-size:12px; font-weight:500; color:#888;"></th>
                        </tr>
                    </thead>
                    <tbody>
                        <tr v-if="!filtered.length">
                            <td colspan="5" class="text-center text-muted py-4" style="font-size:13px;">No customers yet</td>
                        </tr>
                        <tr v-for="c in filtered" :key="c.id">
                            <td style="font-size:13px; font-weight:500;">{{ c.name }}</td>
                            <td style="font-size:13px;">{{ c.phone ?? '—' }}</td>
                            <td style="font-size:13px;">{{ c.email ?? '—' }}</td>
                            <td style="font-size:13px;">{{ c.address ?? '—' }}</td>
                            <td>
                                <div class="d-flex gap-1 justify-content-end">
                                    <button class="btn btn-sm btn-outline-dark" @click="openEdit(c)">Edit</button>
                                    <button class="btn btn-sm btn-outline-secondary" @click="viewOrders(c)">Orders</button>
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
                        <h5 class="modal-title fw-semibold">{{ editing ? 'Edit Customer' : 'Add Customer' }}</h5>
                        <button class="btn-close" @click="showForm = false"></button>
                    </div>
                    <div class="modal-body">
                        <div class="mb-3">
                            <label class="form-label fw-medium" style="font-size:13px;">Name *</label>
                            <input v-model="form.name" type="text" class="form-control" />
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
                            {{ loading ? 'Saving...' : (editing ? 'Save changes' : 'Add customer') }}
                        </button>
                    </div>
                </div>
            </div>
        </div>

        <!-- Order history Modal -->
        <div v-if="showOrders" class="modal d-block" style="background:rgba(0,0,0,0.5);">
            <div class="modal-dialog modal-dialog-centered modal-lg">
                <div class="modal-content">
                    <div class="modal-header">
                        <h5 class="modal-title fw-semibold">{{ selectedCustomer?.name }} — Order History</h5>
                        <button class="btn-close" @click="showOrders = false"></button>
                    </div>
                    <div class="modal-body">
                        <div v-if="!customerOrders.length" class="text-muted" style="font-size:13px;">
                            No orders found for this customer
                        </div>
                        <table v-else class="table table-sm">
                            <thead>
                                <tr>
                                    <th style="font-size:12px; color:#888;">#</th>
                                    <th style="font-size:12px; color:#888;">DATE</th>
                                    <th style="font-size:12px; color:#888;">ITEMS</th>
                                    <th style="font-size:12px; color:#888;">TOTAL</th>
                                    <th style="font-size:12px; color:#888;">STATUS</th>
                                </tr>
                            </thead>
                            <tbody>
                                <tr v-for="o in customerOrders" :key="o.id">
                                    <td style="font-size:13px; color:#888;">#{{ o.id }}</td>
                                    <td style="font-size:13px;">{{ new Date(o.orderDate).toLocaleDateString() }}</td>
                                    <td style="font-size:13px;">{{ o.orderItems.length }}</td>
                                    <td style="font-size:13px; font-weight:500;">
                                        ${{ o.orderItems.reduce((s, i) => s + i.quantity * i.unitPrice, 0).toFixed(2) }}
                                    </td>
                                    <td>
                                        <span class="badge" :class="{
                      'bg-warning text-dark': o.status === 'Pending',
                      'bg-success': o.status === 'Fulfilled',
                      'bg-secondary': o.status === 'Cancelled'
                    }">{{ o.status }}</span>
                                    </td>
                                </tr>
                            </tbody>
                        </table>
                    </div>
                </div>
            </div>
        </div>
    </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { useToast } from 'vue-toastification'
import { getCustomers, createCustomer, updateCustomer, getCustomerOrders } from '../../api/customers'
import type { Customer, Order } from '../../types'

const toast = useToast()
const customers = ref<Customer[]>([])
const search = ref('')
const showForm = ref(false)
const loading = ref(false)
const editing = ref<Customer | null>(null)
const showOrders = ref(false)
const selectedCustomer = ref<Customer | null>(null)
const customerOrders = ref<Order[]>([])

const form = ref({ name: '', phone: '', email: '', address: '' })

// Match customer details using a trimmed, case-insensitive query.
const filtered = computed(() => {
  const term = search.value.trim().toLowerCase()
  return customers.value.filter(c =>
    [c.name, c.email, c.phone, c.address].some(value => (value ?? '').toLowerCase().includes(term))
  )
})

onMounted(async () => {
  try {
    const res = await getCustomers()
    customers.value = res.data
  } catch {
    toast.error('Failed to load customers')
  }
})

const openCreate = () => {
  editing.value = null
  form.value = { name: '', phone: '', email: '', address: '' }
  showForm.value = true
}

const openEdit = (c: Customer) => {
  editing.value = c
  form.value = { name: c.name, phone: c.phone ?? '', email: c.email ?? '', address: c.address ?? '' }
  showForm.value = true
}

const submitForm = async () => {
  if (!form.value.name) { toast.error('Name is required'); return }
  loading.value = true
  try {
    if (editing.value) {
      await updateCustomer(editing.value.id, { ...form.value, id: editing.value.id })
      toast.success('Customer updated')
    } else {
      await createCustomer(form.value)
      toast.success('Customer added')
    }
    showForm.value = false
    const res = await getCustomers()
    customers.value = res.data
  } catch {
    toast.error('Failed to save customer')
  } finally {
    loading.value = false
  }
}

const viewOrders = async (c: Customer) => {
  selectedCustomer.value = c
  try {
    const res = await getCustomerOrders(c.id)
    customerOrders.value = res.data
  } catch {
    customerOrders.value = []
  }
  showOrders.value = true
}
</script>