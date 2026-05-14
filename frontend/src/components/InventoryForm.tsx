import {
  Button,
  Dialog,
  DialogActions,
  DialogContent,
  DialogTitle,
  FormControl,
  InputLabel,
  MenuItem,
  Select,
  TextField,
} from '@mui/material'
import { useState } from 'react'
import { ItemType, ItemTypeLabels } from '../types'
import type { CreateItemPayload, User } from '../types'

interface Props {
  open: boolean
  onClose: () => void
  onSubmit: (payload: CreateItemPayload) => Promise<void>
  users: User[]
}

const itemTypes = [ItemType.Tablet, ItemType.Phone, ItemType.SimCard, ItemType.Laptop]

export default function InventoryForm({ open, onClose, onSubmit, users }: Props) {
  const [type, setType] = useState<ItemType>(ItemType.Laptop)
  const [comment, setComment] = useState('')
  const [purchaseDate, setPurchaseDate] = useState('')
  const [userId, setUserId] = useState<string>('')
  const [loading, setLoading] = useState(false)

  const reset = () => {
    setType(ItemType.Laptop)
    setComment('')
    setPurchaseDate('')
    setUserId('')
  }

  const handleClose = () => {
    reset()
    onClose()
  }

  const handleSubmit = async () => {
    if (!comment.trim() || !purchaseDate) return
    setLoading(true)
    try {
      await onSubmit({
        type,
        comment: comment.trim(),
        purchaseDate: new Date(purchaseDate).toISOString(),
        userId: userId || null,
      })
      reset()
      onClose()
    } finally {
      setLoading(false)
    }
  }

  return (
    <Dialog open={open} onClose={handleClose} maxWidth="xs" fullWidth>
      <DialogTitle>Add Inventory Item</DialogTitle>
      <DialogContent sx={{ display: 'flex', flexDirection: 'column', gap: 2, pt: '16px !important' }}>
        <FormControl size="small" fullWidth>
          <InputLabel>Type</InputLabel>
          <Select
            value={type}
            label="Type"
            onChange={e => setType(e.target.value as ItemType)}
          >
            {itemTypes.map(t => (
              <MenuItem key={t} value={t}>{ItemTypeLabels[t]}</MenuItem>
            ))}
          </Select>
        </FormControl>

        <TextField
          label="Comment"
          value={comment}
          onChange={e => setComment(e.target.value)}
          size="small"
          multiline
          rows={2}
          autoFocus
        />

        <TextField
          label="Purchase Date"
          type="date"
          value={purchaseDate}
          onChange={e => setPurchaseDate(e.target.value)}
          size="small"
          InputLabelProps={{ shrink: true }}
        />

        <FormControl size="small" fullWidth>
          <InputLabel>Assigned User (optional)</InputLabel>
          <Select
            value={userId}
            label="Assigned User (optional)"
            onChange={e => setUserId(e.target.value)}
          >
            <MenuItem value="">— None —</MenuItem>
            {users.map(u => (
              <MenuItem key={u.id} value={u.id}>
                {u.firstName} {u.lastName}
              </MenuItem>
            ))}
          </Select>
        </FormControl>
      </DialogContent>
      <DialogActions>
        <Button onClick={handleClose}>Cancel</Button>
        <Button
          variant="contained"
          onClick={handleSubmit}
          disabled={loading || !comment.trim() || !purchaseDate}
        >
          Add
        </Button>
      </DialogActions>
    </Dialog>
  )
}
