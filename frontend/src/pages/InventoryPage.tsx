import AddIcon from '@mui/icons-material/Add'
import FileDownloadIcon from '@mui/icons-material/FileDownload'
import DeleteOutlineIcon from '@mui/icons-material/DeleteOutlined'
import {
  Box,
  Button,
  Chip,
  FormControl,
  IconButton,
  InputLabel,
  MenuItem,
  Paper,
  Select,
  Stack,
  Table,
  TableBody,
  TableCell,
  TableContainer,
  TableHead,
  TableRow,
  TextField,
  Tooltip,
  Typography,
} from '@mui/material'
import { useEffect, useState } from 'react'
import { getItems, createItem, softDeleteItem } from '../api/inventory'
import { getUsers } from '../api/users'
import ExportModal from '../components/ExportModal'
import InventoryForm from '../components/InventoryForm'
import { ItemType, ItemTypeLabels } from '../types'
import type { CreateItemPayload, InventoryFilters, InventoryItem, User } from '../types'

const typeColors: Record<ItemType, 'default' | 'primary' | 'secondary' | 'success' | 'warning'> = {
  [ItemType.Laptop]: 'primary',
  [ItemType.Phone]: 'success',
  [ItemType.Tablet]: 'secondary',
  [ItemType.SimCard]: 'warning',
}

export default function InventoryPage() {
  const [items, setItems] = useState<InventoryItem[]>([])
  const [users, setUsers] = useState<User[]>([])
  const [filters, setFilters] = useState<InventoryFilters>({ type: '', comment: '', userId: '' })
  const [formOpen, setFormOpen] = useState(false)
  const [exportOpen, setExportOpen] = useState(false)

  const load = (f = filters) => getItems(f).then(setItems)

  useEffect(() => {
    getUsers().then(setUsers)
  }, [])

  useEffect(() => {
    load()
  }, [filters])

  const handleCreate = async (payload: CreateItemPayload) => {
    await createItem(payload)
    await load()
  }

  const handleDelete = async (id: string) => {
    await softDeleteItem(id)
    await load()
  }

  const updateFilter = (key: keyof InventoryFilters, value: string | ItemType | '') => {
    setFilters(prev => ({ ...prev, [key]: value }))
  }

  const clearFilters = () => setFilters({ type: '', comment: '', userId: '' })

  const hasFilters = filters.type !== '' || !!filters.comment || !!filters.userId

  return (
    <Box>
      <Box display="flex" alignItems="center" justifyContent="space-between" mb={3}>
        <Box>
          <Typography variant="h5" fontWeight={700}>Inventory</Typography>
          <Typography variant="body2" color="text.secondary">
            {items.length} item{items.length !== 1 ? 's' : ''}
            {hasFilters ? ' (filtered)' : ''}
          </Typography>
        </Box>
        <Stack direction="row" spacing={1.5}>
          <Button
            variant="outlined"
            startIcon={<FileDownloadIcon />}
            onClick={() => setExportOpen(true)}
          >
            Export PDF
          </Button>
          <Button
            variant="contained"
            startIcon={<AddIcon />}
            onClick={() => setFormOpen(true)}
          >
            Add Item
          </Button>
        </Stack>
      </Box>

      {/* Filters */}
      <Paper
        elevation={0}
        sx={{ p: 2, mb: 2, border: '1px solid', borderColor: 'divider', bgcolor: 'grey.50' }}
      >
        <Stack direction={{ xs: 'column', sm: 'row' }} spacing={2} alignItems="center">
          <FormControl size="small" sx={{ minWidth: 140 }}>
            <InputLabel>Type</InputLabel>
            <Select
              value={filters.type ?? ''}
              label="Type"
              onChange={e => updateFilter('type', e.target.value as ItemType | '')}
            >
              <MenuItem value="">All</MenuItem>
              {[ItemType.Tablet, ItemType.Phone, ItemType.SimCard, ItemType.Laptop].map(t => (
                <MenuItem key={t} value={t}>{ItemTypeLabels[t]}</MenuItem>
              ))}
            </Select>
          </FormControl>

          <TextField
            label="Comment"
            size="small"
            value={filters.comment ?? ''}
            onChange={e => updateFilter('comment', e.target.value)}
            sx={{ minWidth: 180 }}
          />

          <FormControl size="small" sx={{ minWidth: 180 }}>
            <InputLabel>User</InputLabel>
            <Select
              value={filters.userId ?? ''}
              label="User"
              onChange={e => updateFilter('userId', e.target.value)}
            >
              <MenuItem value="">All</MenuItem>
              {users.map(u => (
                <MenuItem key={u.id} value={u.id}>
                  {u.firstName} {u.lastName}
                </MenuItem>
              ))}
            </Select>
          </FormControl>

          {hasFilters && (
            <Button size="small" onClick={clearFilters} sx={{ whiteSpace: 'nowrap' }}>
              Clear filters
            </Button>
          )}
        </Stack>
      </Paper>

      {/* Table */}
      <Paper elevation={0} sx={{ border: '1px solid', borderColor: 'divider' }}>
        <TableContainer>
          <Table>
            <TableHead>
              <TableRow sx={{ bgcolor: 'grey.50' }}>
                <TableCell sx={{ fontWeight: 600 }}>Type</TableCell>
                <TableCell sx={{ fontWeight: 600 }}>ID</TableCell>
                <TableCell sx={{ fontWeight: 600 }}>Comment</TableCell>
                <TableCell sx={{ fontWeight: 600 }}>Assigned User</TableCell>
                <TableCell sx={{ fontWeight: 600 }}>Purchase Date</TableCell>
                <TableCell align="right" sx={{ fontWeight: 600 }}>Actions</TableCell>
              </TableRow>
            </TableHead>
            <TableBody>
              {items.length === 0 && (
                <TableRow>
                  <TableCell colSpan={6} align="center" sx={{ py: 6, color: 'text.secondary' }}>
                    No items found
                  </TableCell>
                </TableRow>
              )}
              {items.map(item => (
                <TableRow
                  key={item.id}
                  hover
                  sx={item.isDeleted ? { opacity: 0.4, bgcolor: 'grey.100' } : undefined}
                >
                  <TableCell>
                    <Chip
                      label={item.typeLabel}
                      size="small"
                      color={typeColors[item.type]}
                      variant="outlined"
                    />
                  </TableCell>
                  <TableCell>
                    <Typography variant="caption" fontFamily="monospace">
                      {item.id.split('-')[0].toUpperCase()}
                    </Typography>
                  </TableCell>
                  <TableCell>
                    <Typography variant="body2" sx={{ maxWidth: 260 }} noWrap title={item.comment}>
                      {item.comment}
                    </Typography>
                  </TableCell>
                  <TableCell>
                    <Typography variant="body2">
                      {item.userFullName ?? <span style={{ color: '#aaa' }}>—</span>}
                    </Typography>
                  </TableCell>
                  <TableCell>
                    <Typography variant="body2">
                      {new Date(item.purchaseDate).toLocaleDateString()}
                    </Typography>
                  </TableCell>
                  <TableCell align="right">
                    {!item.isDeleted && (
                      <Tooltip title="Soft delete">
                        <IconButton
                          size="small"
                          color="error"
                          onClick={() => handleDelete(item.id)}
                        >
                          <DeleteOutlineIcon fontSize="small" />
                        </IconButton>
                      </Tooltip>
                    )}
                    {item.isDeleted && (
                      <Chip label="Deleted" size="small" color="default" />
                    )}
                  </TableCell>
                </TableRow>
              ))}
            </TableBody>
          </Table>
        </TableContainer>
      </Paper>

      <InventoryForm
        open={formOpen}
        onClose={() => setFormOpen(false)}
        onSubmit={handleCreate}
        users={users}
      />

      <ExportModal
        open={exportOpen}
        onClose={() => setExportOpen(false)}
        filters={filters}
      />
    </Box>
  )
}
