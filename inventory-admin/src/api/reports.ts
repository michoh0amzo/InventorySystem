import client from './client'
import type { SummaryReport, TopProduct, StockMovement } from '../types'

export const getSummary = () =>
    client.get<SummaryReport>('/reports/summary')

export const getTopProducts = (top = 10) =>
    client.get<TopProduct[]>('/reports/top-products', { params: { top } })

export const getStockValue = () =>
    client.get('/reports/stock-value')

export const getActivity = (count = 20) =>
    client.get<StockMovement[]>('/reports/activity', { params: { count } })

export const downloadStockReport = async () => {
    const token = localStorage.getItem('token')
    const res = await fetch('https://localhost:7219/api/reports/stock-export', {
        headers: { 'Authorization': `Bearer ${token}` }
    })
    const blob = await res.blob()
    const url = URL.createObjectURL(blob)
    const a = document.createElement('a')
    a.href = url
    a.download = `StockReport-${new Date().toISOString().slice(0, 10)}.xlsx`
    a.click()
    URL.revokeObjectURL(url)
}