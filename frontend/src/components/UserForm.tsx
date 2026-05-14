import {
  Button,
  Dialog,
  DialogActions,
  DialogContent,
  DialogTitle,
  TextField,
} from '@mui/material'
import { useState } from 'react'
import type { CreateUserPayload } from '../types'

interface Props {
  open: boolean
  onClose: () => void
  onSubmit: (payload: CreateUserPayload) => Promise<void>
}

export default function UserForm({ open, onClose, onSubmit }: Props) {
  const [firstName, setFirstName] = useState('')
  const [lastName, setLastName] = useState('')
  const [loading, setLoading] = useState(false)

  const reset = () => {
    setFirstName('')
    setLastName('')
  }

  const handleClose = () => {
    reset()
    onClose()
  }

  const handleSubmit = async () => {
    if (!firstName.trim() || !lastName.trim()) return
    setLoading(true)
    try {
      await onSubmit({ firstName: firstName.trim(), lastName: lastName.trim() })
      reset()
      onClose()
    } finally {
      setLoading(false)
    }
  }

  return (
    <Dialog open={open} onClose={handleClose} maxWidth="xs" fullWidth>
      <DialogTitle>Add User</DialogTitle>
      <DialogContent sx={{ display: 'flex', flexDirection: 'column', gap: 2, pt: '16px !important' }}>
        <TextField
          label="First Name"
          value={firstName}
          onChange={e => setFirstName(e.target.value)}
          size="small"
          autoFocus
        />
        <TextField
          label="Last Name"
          value={lastName}
          onChange={e => setLastName(e.target.value)}
          size="small"
        />
      </DialogContent>
      <DialogActions>
        <Button onClick={handleClose}>Cancel</Button>
        <Button
          variant="contained"
          onClick={handleSubmit}
          disabled={loading || !firstName.trim() || !lastName.trim()}
        >
          Add
        </Button>
      </DialogActions>
    </Dialog>
  )
}
