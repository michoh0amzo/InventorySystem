<template>
    <div class="min-vh-100 d-flex align-items-center justify-content-center" style="background:#f5f5f5;">
        <div class="card shadow-sm border" style="width:100%; max-width:460px; border-radius:12px;">
            <div class="card-body p-4">

                <!-- Tabs -->
                <div class="d-flex gap-1 mb-4 p-1" style="background:#f0f0f0; border-radius:8px;">
                    <button v-for="tab in tabs"
                            :key="tab.key"
                            class="btn btn-sm flex-grow-1"
                            :style="{
              background: activeTab === tab.key ? '#1a1a1a' : 'transparent',
              color: activeTab === tab.key ? '#fff' : '#888',
              borderRadius: '6px',
              border: 'none',
              fontSize: '13px'
            }"
                            @click="activeTab = tab.key">
                        {{ tab.label }}
                    </button>
                </div>

                <!-- Sign In -->
                <div v-if="activeTab === 'login'">
                    <h5 class="fw-semibold mb-1">Sign in</h5>
                    <p class="text-muted mb-4" style="font-size:13px;">Access your account</p>
                    <form @submit.prevent="handleLogin">
                        <div class="mb-3">
                            <label class="form-label fw-medium" style="font-size:13px;">Email</label>
                            <input v-model="loginForm.email" type="email" class="form-control" required />
                        </div>
                        <div class="mb-3">
                            <label class="form-label fw-medium" style="font-size:13px;">Password</label>
                            <input v-model="loginForm.password" type="password" class="form-control" required />
                        </div>
                        <div class="d-flex justify-content-end mb-3">
                            <button type="button"
                                    class="btn btn-link btn-sm p-0"
                                    style="font-size:12px; color:#888;"
                                    @click="activeTab = 'forgot'">
                                Forgot password?
                            </button>
                        </div>
                        <button type="submit"
                                class="btn w-100 fw-medium"
                                style="background:#1a1a1a; color:#fff; border-radius:8px;"
                                :disabled="loading">
                            {{ loading ? 'Signing in...' : 'Sign in' }}
                        </button>
                    </form>
                </div>

                <!-- Register as Customer -->
                <div v-if="activeTab === 'customer'">
                    <h5 class="fw-semibold mb-1">Create account</h5>
                    <p class="text-muted mb-4" style="font-size:13px;">Register as a customer</p>
                    <form @submit.prevent="handleCustomerRegister">
                        <div class="mb-3">
                            <label class="form-label fw-medium" style="font-size:13px;">Full name *</label>
                            <input v-model="customerForm.name" type="text" class="form-control" required />
                        </div>
                        <div class="mb-3">
                            <label class="form-label fw-medium" style="font-size:13px;">Email *</label>
                            <input v-model="customerForm.email" type="email" class="form-control" required />
                        </div>
                        <div class="mb-3">
                            <label class="form-label fw-medium" style="font-size:13px;">Password *</label>
                            <input v-model="customerForm.password" type="password" class="form-control" required />
                        </div>
                        <div class="mb-3">
                            <label class="form-label fw-medium" style="font-size:13px;">Phone</label>
                            <input v-model="customerForm.phone" type="text" class="form-control" />
                        </div>
                        <div class="mb-4">
                            <label class="form-label fw-medium" style="font-size:13px;">Address</label>
                            <input v-model="customerForm.address" type="text" class="form-control" />
                        </div>
                        <button type="submit"
                                class="btn w-100 fw-medium"
                                style="background:#1a1a1a; color:#fff; border-radius:8px;"
                                :disabled="loading">
                            {{ loading ? 'Creating account...' : 'Create account' }}
                        </button>
                    </form>
                </div>

                <!-- Supplier Request -->
                <div v-if="activeTab === 'supplier'">
                    <h5 class="fw-semibold mb-1">Supplier access</h5>
                    <p class="text-muted mb-4" style="font-size:13px;">
                        Submit a request to become a supplier. We'll review and get back to you.
                    </p>
                    <form @submit.prevent="handleSupplierRequest">
                        <div class="mb-3">
                            <label class="form-label fw-medium" style="font-size:13px;">Company name *</label>
                            <input v-model="supplierForm.companyName" type="text" class="form-control" required />
                        </div>
                        <div class="mb-3">
                            <label class="form-label fw-medium" style="font-size:13px;">Contact person *</label>
                            <input v-model="supplierForm.contactPerson" type="text" class="form-control" required />
                        </div>
                        <div class="mb-3">
                            <label class="form-label fw-medium" style="font-size:13px;">Email *</label>
                            <input v-model="supplierForm.email" type="email" class="form-control" required />
                        </div>
                        <div class="mb-3">
                            <label class="form-label fw-medium" style="font-size:13px;">Phone</label>
                            <input v-model="supplierForm.phone" type="text" class="form-control" />
                        </div>
                        <div class="mb-3">
                            <label class="form-label fw-medium" style="font-size:13px;">Address</label>
                            <input v-model="supplierForm.address" type="text" class="form-control" />
                        </div>
                        <div class="mb-4">
                            <label class="form-label fw-medium" style="font-size:13px;">Message (optional)</label>
                            <textarea v-model="supplierForm.message"
                                      class="form-control"
                                      rows="2"
                                      placeholder="Tell us about your business..."></textarea>
                        </div>
                        <button type="submit"
                                class="btn w-100 fw-medium"
                                style="background:#1a1a1a; color:#fff; border-radius:8px;"
                                :disabled="loading">
                            {{ loading ? 'Submitting...' : 'Submit request' }}
                        </button>
                    </form>
                </div>

                <!-- Forgot Password -->
                <div v-if="activeTab === 'forgot'">
                    <h5 class="fw-semibold mb-1">Reset password</h5>
                    <p class="text-muted mb-4" style="font-size:13px;">
                        Enter your email to receive a reset token
                    </p>

                    <!-- Step 1: Enter email -->
                    <div v-if="!resetToken">
                        <form @submit.prevent="handleForgotPassword">
                            <div class="mb-4">
                                <label class="form-label fw-medium" style="font-size:13px;">Email</label>
                                <input v-model="forgotEmail" type="email" class="form-control" required />
                            </div>
                            <button type="submit"
                                    class="btn w-100 fw-medium"
                                    style="background:#1a1a1a; color:#fff; border-radius:8px;"
                                    :disabled="loading">
                                {{ loading ? 'Sending...' : 'Get reset token' }}
                            </button>
                        </form>
                    </div>

                    <!-- Step 2: Enter token and new password -->
                    <div v-else>
                        <div class="alert alert-success py-2 mb-3" style="font-size:12px;">
                            Token received! Enter it below with your new password.
                        </div>
                        <form @submit.prevent="handleResetPassword">
                            <div class="mb-3">
                                <label class="form-label fw-medium" style="font-size:13px;">Reset token</label>
                                <textarea v-model="resetToken" class="form-control" rows="3" style="font-size:11px;"></textarea>
                            </div>
                            <div class="mb-4">
                                <label class="form-label fw-medium" style="font-size:13px;">New password</label>
                                <input v-model="newPassword" type="password" class="form-control" required />
                            </div>
                            <button type="submit"
                                    class="btn w-100 fw-medium"
                                    style="background:#1a1a1a; color:#fff; border-radius:8px;"
                                    :disabled="loading">
                                {{ loading ? 'Resetting...' : 'Reset password' }}
                            </button>
                        </form>
                    </div>

                    <button class="btn btn-link btn-sm p-0 mt-3"
                            style="font-size:12px; color:#888;"
                            @click="activeTab = 'login'; resetToken = ''">
                        ← Back to sign in
                    </button>
                </div>

            </div>
        </div>
    </div>
</template>

<script setup lang="ts">
    import { ref } from 'vue'
    import { useRouter } from 'vue-router'
    import { useToast } from 'vue-toastification'
    import { login } from '../../api/auth'
    import {
        registerCustomer,
        submitSupplierRequest,
        forgotPassword,
        resetPassword
    } from '../../api/registration'
    import { useAuthStore } from '../../stores/auth'

    const router = useRouter()
    const toast = useToast()
    const auth = useAuthStore()
    const loading = ref(false)

    const tabs = [
        { key: 'login', label: 'Sign in' },
        { key: 'customer', label: 'Register' },
        { key: 'supplier', label: 'Supplier' },
    ]
    const activeTab = ref('login')

    // Login form
    const loginForm = ref({ email: '', password: '' })

    // Customer form
    const customerForm = ref({
        name: '', email: '', password: '', phone: '', address: ''
    })

    // Supplier form
    const supplierForm = ref({
        companyName: '', contactPerson: '', email: '',
        phone: '', address: '', message: ''
    })

    // Forgot password
    const forgotEmail = ref('')
    const resetToken = ref('')
    const newPassword = ref('')

    const handleLogin = async () => {
        loading.value = true
        try {
            const res = await login(loginForm.value.email, loginForm.value.password)
            auth.setUser(res.data)
            toast.success(`Welcome back, ${res.data.username}!`)
            router.push(res.data.role === 'Supplier' ? '/supplier' : '/')
        } catch {
            toast.error('Invalid email or password')
        } finally {
            loading.value = false
        }
    }

    const handleCustomerRegister = async () => {
        loading.value = true
        try {
            await registerCustomer(customerForm.value)
            toast.success('Account created! You can now sign in.')
            activeTab.value = 'login'
            loginForm.value.email = customerForm.value.email
            customerForm.value = { name: '', email: '', password: '', phone: '', address: '' }
        } catch (e: any) {
            toast.error(e.response?.data ?? 'Registration failed')
        } finally {
            loading.value = false
        }
    }

    const handleSupplierRequest = async () => {
        loading.value = true
        try {
            await submitSupplierRequest(supplierForm.value)
            toast.success('Request submitted! We will review it and contact you.')
            supplierForm.value = {
                companyName: '', contactPerson: '', email: '',
                phone: '', address: '', message: ''
            }
        } catch (e: any) {
            toast.error(e.response?.data ?? 'Failed to submit request')
        } finally {
            loading.value = false
        }
    }

    const handleForgotPassword = async () => {
        loading.value = true
        try {
            const res = await forgotPassword(forgotEmail.value)
            resetToken.value = res.data.token ?? ''
            if (!resetToken.value) {
                toast.success('If this email exists a reset token has been sent.')
            }
        } catch {
            toast.error('Failed to process request')
        } finally {
            loading.value = false
        }
    }

    const handleResetPassword = async () => {
        loading.value = true
        try {
            await resetPassword({
                email: forgotEmail.value,
                token: resetToken.value,
                newPassword: newPassword.value
            })
            toast.success('Password reset! You can now sign in.')
            activeTab.value = 'login'
            resetToken.value = ''
            newPassword.value = ''
            forgotEmail.value = ''
        } catch (e: any) {
            toast.error(e.response?.data ?? 'Failed to reset password')
        } finally {
            loading.value = false
        }
    }
</script>