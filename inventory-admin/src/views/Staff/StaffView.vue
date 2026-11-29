<template>
    <div class="p-4">
        <div class="d-flex justify-content-between align-items-center mb-4">
            <div>
                <h4 class="fw-semibold mb-0">Staff & Access</h4>
                <p class="text-muted mb-0" style="font-size:13px;">
                    Manage staff accounts and supplier requests
                </p>
            </div>
        </div>

        <!-- Tabs -->
        <div class="d-flex gap-2 mb-4">
            <button v-for="tab in tabs"
                    :key="tab"
                    class="btn btn-sm"
                    :class="activeTab === tab ? 'btn-dark' : 'btn-outline-secondary'"
                    @click="activeTab = tab">
                {{ tab }}
                <span v-if="tab === 'Supplier Requests' && pendingCount > 0"
                      class="badge bg-danger ms-1"
                      style="font-size:10px;">
                    {{ pendingCount }}
                </span>
            </button>
        </div>

        <!-- Create Staff Tab -->
        <div v-if="activeTab === 'Create Staff'">
            <div class="card border" style="max-width:500px;">
                <div class="card-body">
                    <h6 class="fw-semibold mb-3">Create staff account</h6>
                    <div class="mb-3">
                        <label class="form-label fw-medium" style="font-size:13px;">Username *</label>
                        <input v-model="staffForm.username" type="text" class="form-control" />
                    </div>
                    <div class="mb-3">
                        <label class="form-label fw-medium" style="font-size:13px;">Email *</label>
                        <input v-model="staffForm.email" type="email" class="form-control" />
                    </div>
                    <div class="mb-3">
                        <label class="form-label fw-medium" style="font-size:13px;">Password *</label>
                        <input v-model="staffForm.password" type="password" class="form-control" />
                    </div>
                    <div class="mb-4">
                        <label class="form-label fw-medium" style="font-size:13px;">Role *</label>
                        <select v-model="staffForm.role" class="form-select">
                            <option value="Staff">Staff — can create orders and view stock</option>
                            <option value="Viewer">Viewer — read only</option>
                            <option value="Admin">Admin — full access</option>
                        </select>
                    </div>
                    <button class="btn btn-dark btn-sm w-100"
                            @click="handleCreateStaff"
                            :disabled="staffLoading">
                        {{ staffLoading ? 'Creating...' : 'Create account' }}
                    </button>
                </div>
            </div>
        </div>

        <!-- Change Password Tab -->
        <div v-if="activeTab === 'Change Password'">
            <div class="card border" style="max-width:500px;">
                <div class="card-body">
                    <h6 class="fw-semibold mb-3">Change your password</h6>
                    <div class="mb-3">
                        <label class="form-label fw-medium" style="font-size:13px;">Current password *</label>
                        <input v-model="passwordForm.currentPassword" type="password" class="form-control" />
                    </div>
                    <div class="mb-4">
                        <label class="form-label fw-medium" style="font-size:13px;">New password *</label>
                        <input v-model="passwordForm.newPassword" type="password" class="form-control" />
                    </div>
                    <button class="btn btn-dark btn-sm w-100"
                            @click="handleChangePassword"
                            :disabled="passwordLoading">
                        {{ passwordLoading ? 'Changing...' : 'Change password' }}
                    </button>
                </div>
            </div>
        </div>

        <!-- Administrator-assisted password reset -->
        <div v-if="activeTab === 'Reset Account'" class="card p-3" style="max-width:500px;">
            <h6>Reset staff or supplier password</h6>
            <p class="small text-muted">Verify your own password and set a unique password for the account.</p>
            <form @submit.prevent="resetAccount">
                <label class="form-label">Account email</label>
                <input v-model="resetForm.email" type="email" class="form-control mb-3" required />
                <label class="form-label">New account password</label>
                <input v-model="resetForm.newPassword" type="password" minlength="12" autocomplete="new-password" class="form-control mb-3" required />
                <label class="form-label">Your administrator password</label>
                <input v-model="resetForm.currentAdminPassword" type="password" autocomplete="current-password" class="form-control mb-3" required />
                <button class="btn btn-dark" :disabled="resetBusy">Reset password</button>
            </form>
        </div>

        <!-- Supplier Requests Tab -->
        <div v-if="activeTab === 'Supplier Requests'">
            <div class="card border">
                <div class="table-responsive">
                    <table class="table table-hover mb-0">
                        <thead style="background:#f9f9f8;">
                            <tr>
                                <th style="font-size:12px; font-weight:500; color:#888;">COMPANY</th>
                                <th style="font-size:12px; font-weight:500; color:#888;">CONTACT</th>
                                <th style="font-size:12px; font-weight:500; color:#888;">EMAIL</th>
                                <th style="font-size:12px; font-weight:500; color:#888;">DATE</th>
                                <th style="font-size:12px; font-weight:500; color:#888;">STATUS</th>
                                <th style="font-size:12px; font-weight:500; color:#888;"></th>
                            </tr>
                        </thead>
                        <tbody>
                            <tr v-if="!requests.length">
                                <td colspan="6" class="text-center text-muted py-4" style="font-size:13px;">
                                    No supplier requests yet
                                </td>
                            </tr>
                            <tr v-for="r in requests" :key="r.id">
                                <td style="font-size:13px; font-weight:500;">{{ r.companyName }}</td>
                                <td style="font-size:13px;">{{ r.contactPerson }}</td>
                                <td style="font-size:13px;">{{ r.email }}</td>
                                <td style="font-size:13px;">{{ new Date(r.createdAt).toLocaleDateString() }}</td>
                                <td>
                                    <span class="badge" :class="{
                    'bg-warning text-dark': r.status === 'Pending',
                    'bg-success': r.status === 'Approved',
                    'bg-danger': r.status === 'Rejected'
                  }">{{ r.status }}</span>
                                </td>
                                <td>
                                    <button v-if="r.status === 'Pending'"
                                            class="btn btn-sm btn-outline-dark"
                                            @click="openReview(r)">
                                        Review
                                    </button>
                                    <span v-else class="text-muted" style="font-size:12px;">
                                        {{ r.reviewNotes ?? '—' }}
                                    </span>
                                </td>
                            </tr>
                        </tbody>
                    </table>
                </div>
            </div>
        </div>

        <!-- Review Modal -->
        <div v-if="showReview" class="modal d-block" style="background:rgba(0,0,0,0.5);">
            <div class="modal-dialog modal-dialog-centered">
                <div class="modal-content">
                    <div class="modal-header">
                        <h5 class="modal-title fw-semibold">Review Request</h5>
                        <button class="btn-close" @click="showReview = false"></button>
                    </div>
                    <div class="modal-body" v-if="selectedRequest">
                        <div class="mb-3 p-3" style="background:#f9f9f8; border-radius:8px; font-size:13px;">
                            <p class="mb-1"><strong>Company:</strong> {{ selectedRequest.companyName }}</p>
                            <p class="mb-1"><strong>Contact:</strong> {{ selectedRequest.contactPerson }}</p>
                            <p class="mb-1"><strong>Email:</strong> {{ selectedRequest.email }}</p>
                            <p class="mb-1"><strong>Phone:</strong> {{ selectedRequest.phone ?? '—' }}</p>
                            <p class="mb-0" v-if="selectedRequest.message">
                                <strong>Message:</strong> {{ selectedRequest.message }}
                            </p>
                        </div>
                        <div class="mb-3">
                            <label class="form-label fw-medium" style="font-size:13px;">Review notes</label>
                            <input v-model="reviewForm.reviewNotes"
                                   type="text"
                                   class="form-control"
                                   placeholder="Optional notes" />
                        </div>
                        <div class="mb-3" >
                            <label class="form-label fw-medium" style="font-size:13px;">
                                Portal password (required for approval, minimum 12 characters)
                            </label>
                            <input v-model="reviewForm.portalPassword"
                                   type="password"
                                   autocomplete="new-password"
                                   class="form-control"
                                   placeholder="Unique strong password" />
                        </div>
                    </div>
                    <div class="modal-footer">
                        <button class="btn btn-outline-danger btn-sm"
                                @click="handleReview(false)"
                                :disabled="reviewLoading">
                            Reject
                        </button>
                        <button class="btn btn-success btn-sm"
                                @click="handleReview(true)"
                                :disabled="reviewLoading">
                            {{ reviewLoading ? 'Processing...' : 'Approve & create account' }}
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
import client from '../../api/client'
import {
  createStaff,
  changePassword,
  getSupplierRequests,
  reviewSupplierRequest
} from '../../api/registration'

const toast = useToast()
const tabs = ['Create Staff', 'Change Password', 'Reset Account', 'Supplier Requests']
const activeTab = ref('Create Staff')
const requests = ref<any[]>([])
const showReview = ref(false)
const selectedRequest = ref<any>(null)
const reviewLoading = ref(false)
const staffLoading = ref(false)
const passwordLoading = ref(false)

const staffForm = ref({
  username: '', email: '', password: '', role: 'Staff'
})

const passwordForm = ref({
  currentPassword: '', newPassword: ''
})

const reviewForm = ref({
  reviewNotes: '', portalPassword: ''
})

const resetForm = ref({ email: '', newPassword: '', currentAdminPassword: '' })
const resetBusy = ref(false)

const resetAccount = async () => {
  if (resetBusy.value) return
  resetBusy.value = true
  try {
    await client.post('/registration/admin-reset-password', resetForm.value)
    toast.success('Account password reset')
    resetForm.value = { email: '', newPassword: '', currentAdminPassword: '' }
  } catch (e: any) {
    toast.error(typeof e.response?.data === 'string' ? e.response.data : 'Reset failed. Check your administrator password.')
  } finally {
    resetForm.value.currentAdminPassword = ''
    resetBusy.value = false
  }
}

const pendingCount = computed(() =>
  requests.value.filter(r => r.status === 'Pending').length
)

const loadRequests = async () => {
  try {
    const res = await getSupplierRequests()
    requests.value = res.data
  } catch {
    toast.error('Failed to load requests')
  }
}

onMounted(loadRequests)

const handleCreateStaff = async () => {
  if (!staffForm.value.username || !staffForm.value.email || !staffForm.value.password) {
    toast.error('All fields are required')
    return
  }
  staffLoading.value = true
  try {
    await createStaff(staffForm.value)
    toast.success('Staff account created successfully!')
    staffForm.value = { username: '', email: '', password: '', role: 'Staff' }
  } catch (e: any) {
    toast.error(e.response?.data ?? 'Failed to create account')
  } finally {
    staffLoading.value = false
  }
}

const handleChangePassword = async () => {
  if (!passwordForm.value.currentPassword || !passwordForm.value.newPassword) {
    toast.error('Both fields are required')
    return
  }
  passwordLoading.value = true
  try {
    await changePassword(passwordForm.value)
    toast.success('Password changed successfully!')
    passwordForm.value = { currentPassword: '', newPassword: '' }
  } catch (e: any) {
    toast.error(e.response?.data ?? 'Failed to change password')
  } finally {
    passwordLoading.value = false
  }
}

const openReview = (r: any) => {
  selectedRequest.value = r
  reviewForm.value = { reviewNotes: '', portalPassword: '' }
  showReview.value = true
}

const handleReview = async (approved: boolean) => {
  if (approved && reviewForm.value.portalPassword.length < 12) {
    toast.error('Enter a unique portal password of at least 12 characters')
    return
  }
  reviewLoading.value = true
  try {
    await reviewSupplierRequest(selectedRequest.value.id, {
      approved,
      reviewNotes: reviewForm.value.reviewNotes || undefined,
      portalPassword: reviewForm.value.portalPassword || undefined
    })
    toast.success(approved
      ? 'Supplier approved! Portal account created.'
      : 'Request rejected.'
    )
    showReview.value = false
    await loadRequests()
  } catch (e: any) {
    toast.error(e.response?.data ?? 'Failed to process review')
  } finally {
    reviewLoading.value = false
  }
}
</script>