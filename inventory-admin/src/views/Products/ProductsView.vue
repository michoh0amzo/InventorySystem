<template>
    <div class="p-4">
        <!-- Header -->
        <div class="d-flex justify-content-between align-items-center mb-4">
            <h4 class="fw-semibold mb-0">Products</h4>
            <div class="d-flex gap-2">
                <button class="btn btn-outline-secondary btn-sm" @click="showScanner = true">
                    📷 Scan Barcode
                </button>
                <button class="btn btn-dark btn-sm" @click="openCreate">
                    + Add Product
                </button>
            </div>
        </div>

        <!-- Filters -->
        <div class="row g-2 mb-3">
            <div class="col-md-4">
                <input v-model="search"
                       @input="onSearch"
                       type="text"
                       class="form-control form-control-sm"
                       placeholder="Search name, SKU, barcode..." />
            </div>
            <div class="col-md-3">
                <select v-model="filterCategory" @change="loadProducts" class="form-select form-select-sm">
                    <option :value="undefined">All categories</option>
                    <option v-for="c in categories" :key="c.id" :value="c.id">{{ c.name }}</option>
                </select>
            </div>
            <div class="col-md-3">
                <select v-model="filterSupplier" @change="loadProducts" class="form-select form-select-sm">
                    <option :value="undefined">All suppliers</option>
                    <option v-for="s in suppliers" :key="s.id" :value="s.id">{{ s.name }}</option>
                </select>
            </div>
        </div>

        <!-- Table -->
        <div class="card border">
            <div class="table-responsive">
                <table class="table table-hover mb-0">
                    <thead style="background:#f9f9f8;">
                        <tr>
                            <th style="font-size:12px; font-weight:500; color:#888;">NAME</th>
                            <th style="font-size:12px; font-weight:500; color:#888;">CATEGORY</th>
                            <th style="font-size:12px; font-weight:500; color:#888;">SKU</th>
                            <th style="font-size:12px; font-weight:500; color:#888;">PRICE</th>
                            <th style="font-size:12px; font-weight:500; color:#888;">STOCK</th>
                            <th style="font-size:12px; font-weight:500; color:#888;">SUPPLIER</th>
                            <th style="font-size:12px; font-weight:500; color:#888;"></th>
                        </tr>
                    </thead>
                    <tbody>
                        <tr v-if="loading">
                            <td colspan="7" class="text-center text-muted py-4" style="font-size:13px;">Loading...</td>
                        </tr>
                        <tr v-else-if="!products.length">
                            <td colspan="7" class="text-center text-muted py-4" style="font-size:13px;">No products found</td>
                        </tr>
                        <tr v-for="p in products" :key="p.id">
                            <td style="font-size:13px;">
                                <p class="mb-0 fw-medium">{{ p.name }}</p>
                                <p class="mb-0 text-muted" style="font-size:11px;">{{ p.barcode ?? '—' }}</p>
                            </td>
                            <td style="font-size:13px;">{{ p.category?.name ?? '—' }}</td>
                            <td style="font-size:13px;">{{ p.sku ?? '—' }}</td>
                            <td style="font-size:13px;">${{ p.price.toFixed(2) }}</td>
                            <td>
                                <span class="badge"
                                      :class="stockBadge(p)"
                                      style="font-size:12px;">
                                    {{ p.stock }}
                                </span>
                            </td>
                            <td style="font-size:13px;">{{ p.supplier?.name ?? '—' }}</td>
                            <td>
                                <div class="d-flex gap-1 justify-content-end">
                                    <button class="btn btn-sm btn-outline-secondary" @click="openQuickRestock(p)">
                                        +Stock
                                    </button>
                                    <button class="btn btn-sm btn-outline-dark" @click="openEdit(p)">
                                        Edit
                                    </button>
                                    <button v-if="auth.isAdmin"
                                            class="btn btn-sm btn-outline-danger"
                                            @click="confirmDelete(p)">
                                        Delete
                                    </button>
                                </div>
                            </td>
                        </tr>
                    </tbody>
                </table>
            </div>

            <!-- Pagination -->
            <div class="card-footer bg-white d-flex justify-content-between align-items-center py-2">
                <span class="text-muted" style="font-size:12px;">
                    {{ pagedResult?.totalCount ?? 0 }} products total
                </span>
                <div class="d-flex gap-1">
                    <button class="btn btn-sm btn-outline-secondary"
                            :disabled="page === 1"
                            @click="page--; loadProducts()">
                        ←
                    </button>
                    <span class="btn btn-sm disabled" style="font-size:12px;">
                        {{ page }} / {{ pagedResult?.totalPages ?? 1 }}
                    </span>
                    <button class="btn btn-sm btn-outline-secondary"
                            :disabled="!pagedResult?.hasNext"
                            @click="page++; loadProducts()">
                        →
                    </button>
                </div>
            </div>
        </div>

        <!-- Barcode Scanner Modal -->
        <div v-if="showScanner" class="modal d-block" style="background:rgba(0,0,0,0.5);">
            <div class="modal-dialog modal-dialog-centered">
                <div class="modal-content">
                    <div class="modal-header">
                        <h5 class="modal-title fw-semibold">Scan Barcode</h5>
                        <button class="btn-close" @click="closeScanner"></button>
                    </div>
                    <div class="modal-body">
                        <p class="text-muted mb-3" style="font-size:13px;">
                            Use a barcode scanner gun or type the barcode manually
                        </p>
                        <div class="input-group mb-3">
                            <input v-model="barcodeInput"
                                   ref="barcodeInputRef"
                                   type="text"
                                   class="form-control"
                                   placeholder="Scan or type barcode..."
                                   @keyup.enter="handleBarcodeCheck"
                                   autofocus />
                            <button class="btn btn-dark" @click="handleBarcodeCheck" :disabled="scanLoading">
                                {{ scanLoading ? '...' : 'Check' }}
                            </button>
                        </div>

                        <!-- Found result -->
                        <div v-if="scanResult?.found" class="alert alert-success p-3">
                            <p class="fw-medium mb-1">✅ Product found!</p>
                            <p class="mb-1" style="font-size:13px;"><strong>{{ scanResult.product?.name }}</strong></p>
                            <p class="mb-1" style="font-size:13px;">Price: ${{ scanResult.product?.price.toFixed(2) }}</p>
                            <p class="mb-2" style="font-size:13px;">Stock: {{ scanResult.product?.stock }}</p>
                            <div class="d-flex gap-2">
                                <button class="btn btn-sm btn-success" @click="openQuickRestockFromScan">
                                    + Quick Restock
                                </button>
                                <button class="btn btn-sm btn-outline-secondary" @click="openEditFromScan">
                                    Edit Product
                                </button>
                            </div>
                        </div>

                        <!-- Not found result -->
                        <div v-if="scanResult && !scanResult.found" class="alert alert-warning p-3">
                            <p class="fw-medium mb-1">⚠️ Product not found</p>
                            <p class="mb-2" style="font-size:13px;">
                                Barcode <strong>{{ scanResult.barcode }}</strong> is not registered yet.
                            </p>
                            <button class="btn btn-sm btn-dark" @click="openRegisterFromScan">
                                Register this product
                            </button>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <!-- Quick Restock Modal -->
        <div v-if="showQuickRestock" class="modal d-block" style="background:rgba(0,0,0,0.5);">
            <div class="modal-dialog modal-dialog-centered">
                <div class="modal-content">
                    <div class="modal-header">
                        <h5 class="modal-title fw-semibold">Quick Restock</h5>
                        <button class="btn-close" @click="showQuickRestock = false"></button>
                    </div>
                    <div class="modal-body">
                        <p class="text-muted mb-3" style="font-size:13px;">
                            Adding stock to <strong>{{ quickRestockProduct?.name }}</strong>
                            (current stock: {{ quickRestockProduct?.stock }})
                        </p>
                        <div class="mb-3">
                            <label class="form-label fw-medium" style="font-size:13px;">Units received</label>
                            <input v-model.number="quickRestockQty"
                                   type="number"
                                   min="1"
                                   class="form-control"
                                   placeholder="e.g. 10" />
                        </div>
                        <div class="mb-3">
                            <label class="form-label fw-medium" style="font-size:13px;">Reason (optional)</label>
                            <input v-model="quickRestockReason"
                                   type="text"
                                   class="form-control"
                                   placeholder="e.g. Supplier delivery" />
                        </div>
                    </div>
                    <div class="modal-footer">
                        <button class="btn btn-outline-secondary btn-sm" @click="showQuickRestock = false">Cancel</button>
                        <button class="btn btn-dark btn-sm" @click="submitQuickRestock" :disabled="quickRestockLoading">
                            {{ quickRestockLoading ? 'Saving...' : 'Add Stock' }}
                        </button>
                    </div>
                </div>
            </div>
        </div>

        <!-- Add / Edit Product Modal -->
        <div v-if="showForm" class="modal d-block" style="background:rgba(0,0,0,0.5);">
            <div class="modal-dialog modal-dialog-centered modal-lg">
                <div class="modal-content">
                    <div class="modal-header">
                        <h5 class="modal-title fw-semibold">{{ editingProduct ? 'Edit Product' : 'Add Product' }}</h5>
                        <button class="btn-close" @click="showForm = false"></button>
                    </div>
                    <div class="modal-body">
                        <div class="row g-3">
                            <div class="col-md-6">
                                <label class="form-label fw-medium" style="font-size:13px;">Name *</label>
                                <input v-model="form.name" type="text" class="form-control" />
                            </div>
                            <div class="col-md-6">
                                <label class="form-label fw-medium" style="font-size:13px;">Price *</label>
                                <input v-model.number="form.price" type="number" min="0" step="0.01" class="form-control" />
                            </div>
                            <div class="col-md-6">
                                <label class="form-label fw-medium" style="font-size:13px;">SKU</label>
                                <input v-model="form.sku" type="text" class="form-control" />
                            </div>
                            <div class="col-md-6">
                                <label class="form-label fw-medium" style="font-size:13px;">Barcode</label>
                                <input v-model="form.barcode" type="text" class="form-control" />
                            </div>
                            <div class="col-md-6">
                                <label class="form-label fw-medium" style="font-size:13px;">Category</label>
                                <select v-model="form.categoryId" class="form-select">
                                    <option :value="undefined">None</option>
                                    <option v-for="c in categories" :key="c.id" :value="c.id">{{ c.name }}</option>
                                </select>
                            </div>
                            <div class="col-md-6">
                                <label class="form-label fw-medium" style="font-size:13px;">Supplier</label>
                                <select v-model="form.supplierId" class="form-select">
                                    <option :value="undefined">None</option>
                                    <option v-for="s in suppliers" :key="s.id" :value="s.id">{{ s.name }}</option>
                                </select>
                            </div>
                            <div class="col-md-6">
                                <label class="form-label fw-medium" style="font-size:13px;">Department</label>
                                <select v-model="form.departmentId" class="form-select">
                                    <option :value="undefined">None</option>
                                    <option v-for="d in departments" :key="d.id" :value="d.id">{{ d.name }}</option>
                                </select>
                            </div>
                            <div class="col-md-6">
                                <label class="form-label fw-medium" style="font-size:13px;">Brand</label>
                                <select v-model="form.brandId" class="form-select">
                                    <option :value="undefined">None</option>
                                    <option v-for="b in brands" :key="b.id" :value="b.id">{{ b.name }}</option>
                                </select>
                            </div>
                            <div class="col-md-6">
                                <label class="form-label fw-medium" style="font-size:13px;">Stock</label>
                                <input v-model.number="form.stock" type="number" min="0" class="form-control" />
                            </div>
                            <div class="col-md-6">
                                <label class="form-label fw-medium" style="font-size:13px;">Low stock threshold</label>
                                <input v-model.number="form.lowStockThreshold" type="number" min="0" class="form-control" />
                            </div>
                            <div class="col-12">
                                <label class="form-label fw-medium" style="font-size:13px;">Description</label>
                                <textarea v-model="form.description" class="form-control" rows="2"></textarea>
                            </div>
                        </div>
                    </div>
                    <div class="modal-footer">
                        <button class="btn btn-outline-secondary btn-sm" @click="showForm = false">Cancel</button>
                        <button class="btn btn-dark btn-sm" @click="submitForm" :disabled="formLoading">
                            {{ formLoading ? 'Saving...' : (editingProduct ? 'Save changes' : 'Create product') }}
                        </button>
                    </div>
                </div>
            </div>
        </div>

        <!-- Barcode Register Modal -->
        <div v-if="showRegisterForm" class="modal d-block" style="background:rgba(0,0,0,0.5);">
            <div class="modal-dialog modal-dialog-centered modal-lg">
                <div class="modal-content">
                    <div class="modal-header">
                        <h5 class="modal-title fw-semibold">Register New Product</h5>
                        <button class="btn-close" @click="showRegisterForm = false"></button>
                    </div>
                    <div class="modal-body">
                        <div class="alert alert-info py-2 mb-3" style="font-size:13px;">
                            Barcode <strong>{{ registerForm.barcode }}</strong> pre-filled from scan
                        </div>
                        <div class="row g-3">
                            <div class="col-md-6">
                                <label class="form-label fw-medium" style="font-size:13px;">Barcode</label>
                                <input v-model="registerForm.barcode" type="text" class="form-control" readonly />
                            </div>
                            <div class="col-md-6">
                                <label class="form-label fw-medium" style="font-size:13px;">Name *</label>
                                <input v-model="registerForm.name" type="text" class="form-control" />
                            </div>
                            <div class="col-md-6">
                                <label class="form-label fw-medium" style="font-size:13px;">Price *</label>
                                <input v-model.number="registerForm.price" type="number" min="0" step="0.01" class="form-control" />
                            </div>
                            <div class="col-md-6">
                                <label class="form-label fw-medium" style="font-size:13px;">Initial stock</label>
                                <input v-model.number="registerForm.initialStock" type="number" min="0" class="form-control" />
                            </div>
                            <div class="col-md-6">
                                <label class="form-label fw-medium" style="font-size:13px;">Low stock threshold</label>
                                <input v-model.number="registerForm.lowStockThreshold" type="number" min="0" class="form-control" />
                            </div>
                            <div class="col-md-6">
                                <label class="form-label fw-medium" style="font-size:13px;">SKU</label>
                                <input v-model="registerForm.sku" type="text" class="form-control" />
                            </div>
                            <div class="col-md-6">
                                <label class="form-label fw-medium" style="font-size:13px;">Category</label>
                                <select v-model="registerForm.categoryId" class="form-select">
                                    <option :value="undefined">None</option>
                                    <option v-for="c in categories" :key="c.id" :value="c.id">{{ c.name }}</option>
                                </select>
                            </div>
                            <div class="col-md-6">
                                <label class="form-label fw-medium" style="font-size:13px;">Supplier</label>
                                <select v-model="registerForm.supplierId" class="form-select">
                                    <option :value="undefined">None</option>
                                    <option v-for="s in suppliers" :key="s.id" :value="s.id">{{ s.name }}</option>
                                </select>
                            </div>
                            <div class="col-md-6">
                                <label class="form-label fw-medium" style="font-size:13px;">Department</label>
                                <select v-model="registerForm.departmentId" class="form-select">
                                    <option :value="undefined">None</option>
                                    <option v-for="d in departments" :key="d.id" :value="d.id">{{ d.name }}</option>
                                </select>
                            </div>
                            <div class="col-md-6">
                                <label class="form-label fw-medium" style="font-size:13px;">Brand</label>
                                <select v-model="registerForm.brandId" class="form-select">
                                    <option :value="undefined">None</option>
                                    <option v-for="b in brands" :key="b.id" :value="b.id">{{ b.name }}</option>
                                </select>
                            </div>
                            <div class="col-12">
                                <label class="form-label fw-medium" style="font-size:13px;">Description</label>
                                <textarea v-model="registerForm.description" class="form-control" rows="2"></textarea>
                            </div>
                        </div>
                    </div>
                    <div class="modal-footer">
                        <button class="btn btn-outline-secondary btn-sm" @click="showRegisterForm = false">Cancel</button>
                        <button class="btn btn-dark btn-sm" @click="submitRegister" :disabled="registerLoading">
                            {{ registerLoading ? 'Registering...' : 'Register product' }}
                        </button>
                    </div>
                </div>
            </div>
        </div>

    </div>
</template>

<script setup lang="ts">
    import { ref, onMounted, nextTick } from 'vue'
    import { useToast } from 'vue-toastification'
    import {
        getProducts, createProduct, updateProduct,
        deleteProduct, checkBarcode, registerByBarcode
    } from '../../api/products'
    import { getCategories } from '../../api/categories'
    import { getSuppliers } from '../../api/suppliers'
    import { getDepartments } from '../../api/departments'
    import { getBrands } from '../../api/brands'
    import client from '../../api/client'
    import type { Product, Category, Supplier, PagedResult, BarcodeCheckResult } from '../../types'
    import { useAuthStore } from '../../stores/auth'

    const toast = useToast()
    const auth = useAuthStore()
    // Data
    const products = ref<Product[]>([])
    const categories = ref<Category[]>([])
    const suppliers = ref<Supplier[]>([])
    const departments = ref<{ id: number, name: string }[]>([])
    const brands = ref<{ id: number, name: string }[]>([])
    const pagedResult = ref<PagedResult<Product> | null>(null)
    const loading = ref(false)
    const page = ref(1)
    const search = ref('')
    const filterCategory = ref<number | undefined>()
    const filterSupplier = ref<number | undefined>()
    let searchTimeout: ReturnType<typeof setTimeout>
    let productRequestId = 0

    // Scanner
    const showScanner = ref(false)
    const barcodeInput = ref('')
    const barcodeInputRef = ref<HTMLInputElement | null>(null)
    const scanLoading = ref(false)
    const scanResult = ref<BarcodeCheckResult | null>(null)

    // Quick restock
    const showQuickRestock = ref(false)
    const quickRestockProduct = ref<Product | null>(null)
    const quickRestockQty = ref(1)
    const quickRestockReason = ref('')
    const quickRestockLoading = ref(false)

    // Product form
    const showForm = ref(false)
    const editingProduct = ref<Product | null>(null)
    const formLoading = ref(false)
    const form = ref({
        name: '', description: '', price: 0, stock: 0,
        sku: '', barcode: '', lowStockThreshold: 5,
        categoryId: undefined as number | undefined,
        supplierId: undefined as number | undefined,
        departmentId: undefined as number | undefined,
        brandId: undefined as number | undefined
    })

    // Register form
    const showRegisterForm = ref(false)
    const registerLoading = ref(false)
    const registerForm = ref({
        barcode: '', name: '', description: '',
        price: 0, initialStock: 0, lowStockThreshold: 5,
        sku: '',
        categoryId: undefined as number | undefined,
        supplierId: undefined as number | undefined,
        departmentId: undefined as number | undefined,
        brandId: undefined as number | undefined
    })

    // Helpers
    const stockBadge = (p: Product) => {
        if (p.stock === 0) return 'bg-danger'
        if (p.stock <= p.lowStockThreshold) return 'bg-warning text-dark'
        return 'bg-success'
    }

    const onSearch = () => {
        clearTimeout(searchTimeout)
        // Ignore responses from searches that are no longer current.
        productRequestId++
        searchTimeout = setTimeout(() => { page.value = 1; loadProducts() }, 400)
    }

    // Load data
    const loadProducts = async () => {
        const requestId = ++productRequestId
        loading.value = true
        try {
            const res = await getProducts({
                search: search.value.trim() || undefined,
                categoryId: filterCategory.value,
                supplierId: filterSupplier.value,
                page: page.value,
                pageSize: 15
            })
            if (requestId !== productRequestId) return
            pagedResult.value = res.data
            products.value = res.data.items
        } catch {
            if (requestId === productRequestId) toast.error('Failed to load products')
        } finally {
            if (requestId === productRequestId) loading.value = false
        }
    }

    onMounted(async () => {
        await loadProducts()
        const [cats, sups, depts, brnds] = await Promise.allSettled([
            getCategories(),
            getSuppliers(),
            getDepartments(),
            getBrands()
        ])
        if (cats.status === 'fulfilled') categories.value = cats.value.data
        if (sups.status === 'fulfilled') suppliers.value = sups.value.data
        if (depts.status === 'fulfilled') departments.value = depts.value.data
        if (brnds.status === 'fulfilled') brands.value = brnds.value.data
    })

    // Scanner
    const closeScanner = () => {
        showScanner.value = false
        barcodeInput.value = ''
        scanResult.value = null
    }

    const handleBarcodeCheck = async () => {
        if (!barcodeInput.value.trim()) return
        scanLoading.value = true
        try {
            const res = await checkBarcode(barcodeInput.value.trim())
            scanResult.value = res.data
        } catch {
            toast.error('Failed to check barcode')
        } finally {
            scanLoading.value = false
        }
    }

    const openQuickRestockFromScan = () => {
        quickRestockProduct.value = scanResult.value?.product ?? null
        quickRestockQty.value = 1
        quickRestockReason.value = ''
        closeScanner()
        showQuickRestock.value = true
    }

    const openEditFromScan = () => {
        if (scanResult.value?.product) openEdit(scanResult.value.product)
        closeScanner()
    }

    const openRegisterFromScan = () => {
        registerForm.value = {
            barcode: scanResult.value?.barcode ?? '',
            name: '', description: '', price: 0,
            initialStock: 0, lowStockThreshold: 5, sku: '',
            categoryId: undefined, supplierId: undefined, departmentId: undefined, brandId: undefined
        }
        closeScanner()
        showRegisterForm.value = true
    }

    // Quick restock
    const openQuickRestock = (p: Product) => {
        quickRestockProduct.value = p
        quickRestockQty.value = 1
        quickRestockReason.value = ''
        showQuickRestock.value = true
    }

    const submitQuickRestock = async () => {
        if (!quickRestockProduct.value || quickRestockQty.value < 1) return
        quickRestockLoading.value = true
        try {
            // Create a stock movement directly via purchase order receive flow
            // We update the product stock directly for quick restock
            const updated = {
                ...quickRestockProduct.value,
                stock: quickRestockProduct.value.stock + quickRestockQty.value
            }
            await updateProduct(quickRestockProduct.value.id, updated)
            toast.success(`Added ${quickRestockQty.value} units to ${quickRestockProduct.value.name}`)
            showQuickRestock.value = false
            await loadProducts()
        } catch {
            toast.error('Failed to update stock')
        } finally {
            quickRestockLoading.value = false
        }
    }

    // Product form
    const openCreate = () => {
        editingProduct.value = null
        form.value = {
            name: '', description: '', price: 0, stock: 0,
            sku: '', barcode: '', lowStockThreshold: 5,
            categoryId: undefined, supplierId: undefined,
            departmentId: undefined, brandId: undefined
        }
        showForm.value = true
    }

    const openEdit = (p: Product) => {
        editingProduct.value = p
        form.value = {
            name: p.name, description: p.description ?? '',
            price: p.price, stock: p.stock,
            sku: p.sku ?? '', barcode: p.barcode ?? '',
            lowStockThreshold: p.lowStockThreshold,
            categoryId: p.categoryId, supplierId: p.supplierId,
            departmentId: p.departmentId, brandId: p.brandId
        }
        showForm.value = true
    }

    const submitForm = async () => {
        if (!form.value.name || form.value.price <= 0) {
            toast.error('Name and price are required')
            return
        }
        formLoading.value = true
        try {
            if (editingProduct.value) {
                await updateProduct(editingProduct.value.id, { ...form.value, id: editingProduct.value.id })
                toast.success('Product updated')
            } else {
                await createProduct(form.value)
                toast.success('Product created')
            }
            showForm.value = false
            await loadProducts()
        } catch {
            toast.error('Failed to save product')
        } finally {
            formLoading.value = false
        }
    }

    const confirmDelete = async (p: Product) => {
        if (!confirm(`Delete "${p.name}"? This cannot be undone.`)) return
        try {
            await deleteProduct(p.id)
            toast.success('Product deleted')
            await loadProducts()
        } catch {
            toast.error('Failed to delete product')
        }
    }

    // Register by barcode
    const submitRegister = async () => {
        if (!registerForm.value.name || registerForm.value.price <= 0) {
            toast.error('Name and price are required')
            return
        }
        registerLoading.value = true
        try {
            await registerByBarcode(registerForm.value)
            toast.success('Product registered successfully!')
            showRegisterForm.value = false
            await loadProducts()
        } catch {
            toast.error('Failed to register product')
        } finally {
            registerLoading.value = false
        }
    }
</script>