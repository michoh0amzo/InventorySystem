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