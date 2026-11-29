<template>
  <main class="container-fluid p-4">
    <div class="d-flex flex-wrap align-items-center justify-content-between gap-3 mb-4">
      <div>
        <small class="text-muted text-uppercase fw-semibold">Warehouse operations</small>
        <h2 class="fw-semibold mt-1 mb-1">Smart Receiving</h2>
        <p class="text-muted mb-0">Receive products and supplier shipments in seconds.</p>
      </div>
      <RouterLink to="/inventory" class="btn btn-outline-dark">Stock movements</RouterLink>
    </div>
    <div class="row g-3 mb-4">
      <div v-for="step in steps" :key="step.number" class="col-md-4">
        <div class="card h-100 p-3">
          <small class="text-success fw-semibold">STEP {{ step.number }}</small>
          <h6 class="mt-2">{{ step.title }}</h6>
          <p class="small text-muted mb-0">{{ step.description }}</p>
        </div>
      </div>
    </div>
    <SmartReceiving />
    <aside class="card p-3">
      <h6>Supported labels</h6>
      <p class="small mb-1"><strong>Product barcode:</strong> receive one unit of a registered product.</p>
      <p class="small mb-1"><strong>Shipment QR:</strong> receive multiple products using a structured delivery label.</p>
      <p class="small mb-0"><strong>Purchase order QR:</strong> retrieve a confirmed supplier order using its reference.</p>
    </aside>
  </main>
</template>

<script setup lang="ts">
import SmartReceiving from './SmartReceiving.vue'

const steps = [
  { number: '01', title: 'Scan', description: 'Focus the scanner field and scan a label, or paste its contents.' },
  { number: '02', title: 'Review', description: 'Check the products and incoming quantities against the delivery.' },
  { number: '03', title: 'Receive', description: 'Confirm the delivery to update stock and record movements.' }
]
</script>
