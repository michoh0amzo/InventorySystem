export interface Product {
    id: number
    name: string
    description?: string
    price: number
    stock: number
    sku?: string
    barcode?: string
    lowStockThreshold: number
    categoryId?: number
    category?: Category
    supplierId?: number
    supplier?: Supplier
    departmentId?: number
    department?: { id: number; name: string }
    brandId?: number
    brand?: { id: number; name: string }
}

export interface Category {
    id: number
    name: string
    description?: string
}

export interface Supplier {
    id: number
    name: string
    contactPerson?: string
    phone?: string
    email?: string
    address?: string
    products?: Product[]
}

export interface Customer {
    id: number
    name: string
    phone?: string
    email?: string
    address?: string
}

export interface OrderItem {
    id: number
    productId: number
    product?: Product
    quantity: number
    unitPrice: number
    discountAmount: number
    promotionName?: string
    customPrice?: number
    customPriceNote?: string
}

export interface Order {
    id: number
    customerId?: number
    customer?: Customer
    customerName?: string
    orderDate: string
    status: 'Pending' | 'Fulfilled' | 'Cancelled'
    fulfilledDate?: string
    cancelledDate?: string
    orderItems: OrderItem[]
}

export interface StockMovement {
    id: number
    productId: number
    product?: Product
    quantityChanged: number
    date: string
    reason: string
}

export interface PurchaseOrder {
    id: number
    supplierId?: number
    supplier?: Supplier
    orderDate: string
    receivedDate?: string
    status: 'Pending' | 'Received' | 'Cancelled'
    notes?: string
    supplierConfirmed?: boolean
    supplierConfirmedAt?: string
    estimatedDeliveryDate?: string
    supplierNotes?: string
    items: PurchaseOrderItem[]
}

export interface PurchaseOrderItem {
    id: number
    productId: number
    product?: Product
    quantity: number
    costPrice: number
}

export interface Return {
    id: number
    orderItemId: number
    orderItem?: OrderItem
    reason: string
    refundAmount: number
    date: string
}

export interface PagedResult<T> {
    items: T[]
    totalCount: number
    page: number
    pageSize: number
    totalPages: number
    hasNext: boolean
    hasPrevious: boolean
}

export interface SummaryReport {
    totalOrders: number
    pendingOrders: number
    fulfilledOrders: number
    cancelledOrders: number
    totalRevenue: number
    totalUnitsSold: number
    revenueToday: number
    revenueThisWeek: number
    revenueThisMonth: number
    ordersToday: number
    ordersThisWeek: number
    ordersThisMonth: number
}

export interface TopProduct {
    productId: number
    productName: string
    category?: string
    totalUnitsSold: number
    totalRevenue: number
}

export interface AuthResponse {
    token: string
    username: string
    email: string
    role: string
    expiresAt: string
}

export interface BarcodeCheckResult {
    found: boolean
    product?: Product
    barcode?: string
}

export interface Notification {
    id: number
    type: string
    message: string
    productId?: number
    product?: Product
    isRead: boolean
    createdAt: string
}

export interface PromotionTarget {
    id: number
    productId?: number
    productName?: string
    categoryId?: number
    categoryName?: string
    brandId?: number
    brandName?: string
}

export interface Promotion {
    id: number
    name: string
    description?: string
    discountType: 'Percentage' | 'FixedAmount'
    discountValue: number
    startDate: string
    endDate: string
    isActive: boolean
    isCurrentlyActive: boolean
    targets: PromotionTarget[]
}
export interface BundleItem {
    id: number
    productId: number
    productName?: string
    productPrice: number
    quantity: number
}

export interface Bundle {
    id: number
    name: string
    description?: string
    bundlePrice: number
    isActive: boolean
    originalTotal: number
    savings: number
    items: BundleItem[]
}

export interface SupplierPurchaseOrderItem {
    productId: number
    productName?: string
    quantity: number
    costPrice: number
}

export interface SupplierPurchaseOrder {
    id: number
    orderDate: string
    status: string
    notes?: string
    supplierConfirmed?: boolean
    supplierConfirmedAt?: string
    estimatedDeliveryDate?: string
    supplierNotes?: string
    items: SupplierPurchaseOrderItem[]
}