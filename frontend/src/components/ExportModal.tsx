import {
  Button,
  Dialog,
  DialogActions,
  DialogContent,
  DialogTitle,
  FormControlLabel,
  Radio,
  RadioGroup,
  Typography,
} from '@mui/material'
import PictureAsPdfIcon from '@mui/icons-material/PictureAsPdf'
import { useState } from 'react'
import type { InventoryFilters } from '../types'
import { downloadPdf } from '../api/export'

interface Props {
  open: boolean
  onClose: () => void
  filters: InventoryFilters
}

const templates = [
  {
    id: 1 as const,
    name: 'Table Layout',
    desc: 'All items in a structured table, sorted by type. Best for full overviews.',
  },
  {
    id: 2 as const,
    name: 'Grouped by User',
    desc: 'Items grouped under each assigned user. Better for per-person reports.',
  },
]

export default function ExportModal({ open, onClose, filters }: Props) {
  const [selected, setSelected] = useState<1 | 2>(1)

  const handleExport = () => {
    downloadPdf(selected, filters)
    onClose()
  }

  return (
    <Dialog open={open} onClose={onClose} maxWidth="xs" fullWidth>
      <DialogTitle>Export to PDF</DialogTitle>
      <DialogContent>
        <Typography variant="body2" color="text.secondary" mb={2}>
          Choose a template. The export will reflect your current filters and exclude deleted items.
        </Typography>
        <RadioGroup
          value={selected}
          onChange={(e) => setSelected(Number(e.target.value) as 1 | 2)}
        >
          {templates.map(t => (
            <FormControlLabel
              key={t.id}
              value={t.id}
              control={<Radio />}
              label={
                <Box>
                  <Typography variant="body2" fontWeight={600}>{t.name}</Typography>
                  <Typography variant="caption" color="text.secondary">{t.desc}</Typography>
                </Box>
              }
              sx={{ mb: 1, alignItems: 'flex-start', '& .MuiRadio-root': { mt: 0.3 } }}
            />
          ))}
        </RadioGroup>
      </DialogContent>
      <DialogActions>
        <Button onClick={onClose}>Cancel</Button>
        <Button
          variant="contained"
          startIcon={<PictureAsPdfIcon />}
          onClick={handleExport}
        >
          Export
        </Button>
      </DialogActions>
    </Dialog>
  )
}
