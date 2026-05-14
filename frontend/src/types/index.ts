export enum ItemType {
  Tablet = 0,
  Phone = 1,
  SimCard = 2,
  Laptop = 3,
}

export const ItemTypeLabels: Record<ItemType, string> = {
  [ItemType.Tablet]: 'Tablet',
  [ItemType.Phone]: 'Phone',
  [ItemType.SimCard]: 'SIM Card',
  [ItemType.Laptop]: 'Laptop',
}

export interface User {
  id: string
  firstName: string
  lastName: string
}

export interface InventoryItem {
  id: string
  type: ItemType
  typeLabel: string
  comment: string
  purchaseDate: string
  userId: string | null
  userFullName: string | null
  isDeleted: boolean
}

export interface InventoryFilters {
  type?: ItemType | ''
  comment?: string
  userId?: string
}

export interface CreateUserPayload {
  firstName: string
  lastName: string
}

export interface CreateItemPayload {
  type: ItemType
  comment: string
  purchaseDate: string
  userId: string | null
}
