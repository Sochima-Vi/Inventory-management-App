import client from './client'
import type { InventoryItem, InventoryFilters, CreateItemPayload } from '../types'
import { ItemType } from '../types'

export const getItems = (filters: InventoryFilters = {}) => {
  const params: Record<string, string> = {}
  if (filters.type !== '' && filters.type !== undefined) {
    params.type = String(filters.type)
  }
  if (filters.comment) params.comment = filters.comment
  if (filters.userId) params.userId = filters.userId
  return client.get<InventoryItem[]>('/inventory', { params }).then(r => r.data)
}

export const createItem = (payload: CreateItemPayload) =>
  client.post<InventoryItem>('/inventory', payload).then(r => r.data)

export const softDeleteItem = (id: string) =>
  client.delete(`/inventory/${id}`)
