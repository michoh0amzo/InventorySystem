<template>
  <section class="card p-3 mb-4">
    <h5>Smart Receiving</h5>
    <p class="text-muted">Scan a product barcode or shipment QR. Review the delivery before adding stock.</p>
    <form @submit.prevent="scan">
      <label for="receiving-code" class="form-label">Scanner input</label>
      <input id="receiving-code" ref="scanner" v-model="code" class="form-control" autocomplete="off"
        placeholder="Scan a label or paste its contents" :disabled="busy" @input="clearPreview" />
      <button class="btn btn-dark mt-2" :disabled="busy || !code.trim()">Scan / Preview</button>
    </form>
    <div v-if="error" class="alert alert-danger mt-3" role="alert">{{ error }}</div>
    <div v-if="received" class="alert alert-success mt-3" role="status">Stock received and movement recorded.</div>
    <div v-if="preview.length" class="table-responsive mt-3">
      <table class="table table-sm">
        <thead><tr><th>Product</th><th>Barcode</th><th>Price</th><th>Current</th><th>Incoming</th><th>After</th></tr></thead>
        <tbody><tr v-for="item in preview" :key="item.barcode">
          <td>{{ item.name }} <span v-if="item.isNew" class="badge bg-info text-dark">New</span></td>
          <td>{{ item.barcode }}</td><td>{{ item.price }}</td><td>{{ item.currentStock }}</td>
          <td>+{{ item.quantity }}</td><td>{{ item.resultingStock }}</td>
        </tr></tbody>
      </table>
      <button class="btn btn-success" :disabled="busy" @click="confirm">Confirm receipt</button>
      <button class="btn btn-outline-secondary ms-2" :disabled="busy" @click="reset">Cancel</button>
    </div>
  </section>
</template>

<script setup lang="ts">
import { nextTick, ref } from 'vue'
import axios from 'axios'
import client from '../../api/client'

interface ReceivingLine {
  name: string
  barcode: string
  price: number
  currentStock: number
  quantity: number
  resultingStock: number
  isNew: boolean
}

const emit = defineEmits<{ received: [] }>()
const scanner = ref<HTMLInputElement | null>(null)
const code = ref('')
const preview = ref<ReceivingLine[]>([])
const scannedCode = ref('')
const busy = ref(false)
const error = ref('')
const received = ref(false)

// Clear stale results when a different label is scanned.
function clearPreview() {
  preview.value = []
  scannedCode.value = ''
  error.value = ''
  received.value = false
}

function reset() {
  code.value = ''
  clearPreview()
  void nextTick(() => scanner.value?.focus())
}

async function submit(confirmReceipt: boolean) {
  if (busy.value) return
  busy.value = true
  error.value = ''
  try {
    const result = await client.post<{ items: ReceivingLine[] }>('/receiving/scan', {
      code: confirmReceipt ? scannedCode.value : code.value,
      confirm: confirmReceipt
    })
    if (confirmReceipt) {
      reset()
      received.value = true
      emit('received')
    } else {
      preview.value = result.data.items
      scannedCode.value = code.value
    }
  } catch (e) {
    error.value = axios.isAxiosError(e) && typeof e.response?.data === 'string'
      ? e.response.data : 'Unable to process scan. Check the connection and try again.'
    preview.value = []
    scannedCode.value = ''
  } finally {
    busy.value = false
    if (received.value) void nextTick(() => scanner.value?.focus())
  }
}

function scan() { return submit(false) }
function confirm() { return submit(true) }
</script>
