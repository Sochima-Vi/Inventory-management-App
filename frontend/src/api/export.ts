import type { InventoryFilters } from '../types'

export const downloadPdf = (template: 1 | 2, filters: InventoryFilters = {}) => {
  const params = new URLSearchParams()
  params.set('template', String(template))
  if (filters.type !== '' && filters.type !== undefined) {
    params.set('type', String(filters.type))
  }
  if (filters.comment) params.set('comment', filters.comment)
  if (filters.userId) params.set('userId', filters.userId)

  const url = `/api/export/pdf?${params.toString()}`
  const a = document.createElement('a')
  a.href = url
  a.download = `inventory-template${template}.pdf`
  a.click()
}
