<template>
    <div class="p-4">
        <!-- Header -->
        <div class="d-flex align-items-center justify-content-between mb-4">
            <div>
                <h4 class="mb-0 fw-semibold">Departments</h4>
                <p class="text-muted mb-0" style="font-size:13px;">Organise products into departments</p>
            </div>
            <button class="btn btn-dark btn-sm px-3" @click="openCreate">+ New Department</button>
        </div>

        <!-- Table -->
        <div class="card border-0 shadow-sm">
            <div class="card-body p-0">
                <div v-if="loading" class="text-center py-5 text-muted">Loading...</div>
                <div v-else-if="departments.length === 0" class="text-center py-5 text-muted">
                    No departments yet. Create one to get started.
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
                        <tr v-for="dept in departments" :key="dept.id" style="border-top:1px solid #f0f0f0;">
                            <td class="px-4 py-3 fw-medium">{{ dept.name }}</td>
                            <td class="px-4 py-3 text-muted" style="font-size:13px;">{{ dept.description || '—' }}</td>
                            <td class="px-4 py-3">
                                <span class="badge" style="background:#f0f0f0; color:#333;">{{ dept.productCount }}</span>
                            </td>
                            <td class="px-4 py-3">
                                <button class="btn btn-sm btn-outline-secondary me-2" @click="openEdit(dept)">Edit</button>
                                <button class="btn btn-sm btn-outline-danger" @click="confirmDelete(dept)">Delete</button>
                            </td>
                        </tr>
                    </tbody>
                </table>
            </div>
        </div>

        <!-- Modal -->
        <div v-if="showModal" class="modal-backdrop-custom" @click.self="closeModal">
            <div class="modal-box">
                <h6 class="fw-semibold mb-3">{{ editingId ? 'Edit Department' : 'New Department' }}</h6>
                <div class="mb-3">
                    <label class="form-label" style="font-size:13px;">Name *</label>
                    <input v-model="form.name" type="text" class="form-control form-control-sm" placeholder="e.g. Electronics" />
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

    interface Department {
        id: number
        name: string
        description?: string
        productCount: number
    }

    const departments = ref<Department[]>([])
    const loading = ref(true)
    const showModal = ref(false)
    const saving = ref(false)
    const editingId = ref<number | null>(null)
    const form = ref({ name: '', description: '' })

    const fetchDepartments = async () => {
        try {
            loading.value = true
            const res = await api.get('/departments')
            departments.value = res.data
        } catch {
            toast.error('Failed to load departments')
        } finally {
            loading.value = false
        }
    }

    const openCreate = () => {
        editingId.value = null
        form.value = { name: '', description: '' }
        showModal.value = true
    }

    const openEdit = (dept: Department) => {
        editingId.value = dept.id
        form.value = { name: dept.name, description: dept.description || '' }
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
                await api.put(`/departments/${editingId.value}`, form.value)
                toast.success('Department updated')
            } else {
                await api.post('/departments', form.value)
                toast.success('Department created')
            }
            closeModal()
            await fetchDepartments()
        } catch {
            toast.error('Failed to save department')
        } finally {
            saving.value = false
        }
    }

    const confirmDelete = async (dept: Department) => {
        if (!confirm(`Delete "${dept.name}"? Products in this department will be unassigned.`)) return
        try {
            await api.delete(`/departments/${dept.id}`)
            toast.success('Department deleted')
            await fetchDepartments()
        } catch {
            toast.error('Failed to delete department')
        }
    }

    onMounted(fetchDepartments)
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