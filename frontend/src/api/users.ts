import client from './client'
import type { User, CreateUserPayload } from '../types'

export const getUsers = () => client.get<User[]>('/users').then(r => r.data)

export const createUser = (payload: CreateUserPayload) =>
  client.post<User>('/users', payload).then(r => r.data)

export const deleteUser = (id: string) =>
  client.delete(`/users/${id}`)
