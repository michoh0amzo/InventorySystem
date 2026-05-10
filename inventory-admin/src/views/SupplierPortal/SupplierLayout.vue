<template>
    <div style="min-height:100vh; background:#f9f9f8;">
        <!-- Minimal header -->
        <nav style="background:#1a1a1a; padding:16px 24px; display:flex; align-items:center; justify-content:space-between;">
            <div>
                <span style="color:#fff; font-weight:600; font-size:16px;">Supplier Portal</span>
                <span class="badge ms-2" style="background:#2a2a2a; color:#888; font-size:10px;">
                    {{ auth.user?.username }}
                </span>
            </div>
            <button @click="handleLogout"
                    style="background:none; border:none; color:#888; cursor:pointer; font-size:13px;">
                Log out 🚪
            </button>
        </nav>

        <!-- Content -->
        <div class="p-4">
            <RouterView />
        </div>
    </div>
</template>

<script setup lang="ts">
import { useAuthStore } from '../../stores/auth'
import { useRouter } from 'vue-router'
import { useToast } from 'vue-toastification'

const auth = useAuthStore()
const router = useRouter()
const toast = useToast()

const handleLogout = () => {
  auth.logout()
  toast.success('Logged out')
  router.push('/login')
}
</script>