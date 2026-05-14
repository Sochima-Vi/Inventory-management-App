import { AppBar, Box, Container, Tab, Tabs, Toolbar, Typography } from '@mui/material'
import InventoryIcon from '@mui/icons-material/Inventory2'
import { useLocation, useNavigate } from 'react-router-dom'

const routes = [
  { label: 'Users', path: '/users' },
  { label: 'Inventory', path: '/inventory' },
]

export default function Layout({ children }: { children: React.ReactNode }) {
  const location = useLocation()
  const navigate = useNavigate()

  const current = routes.findIndex(r => location.pathname.startsWith(r.path))

  return (
    <Box sx={{ minHeight: '100vh', bgcolor: 'grey.50' }}>
      <AppBar position="static" elevation={1}>
        <Toolbar>
          <InventoryIcon sx={{ mr: 1.5 }} />
          <Typography variant="h6" fontWeight={700} sx={{ flexGrow: 1 }}>
            IDT Inventory
          </Typography>
          <Tabs
            value={current === -1 ? 0 : current}
            onChange={(_, i) => navigate(routes[i].path)}
            textColor="inherit"
            TabIndicatorProps={{ style: { backgroundColor: '#fff' } }}
          >
            {routes.map(r => (
              <Tab key={r.path} label={r.label} sx={{ color: 'rgba(255,255,255,0.85)' }} />
            ))}
          </Tabs>
        </Toolbar>
      </AppBar>
      <Container maxWidth="xl" sx={{ py: 4 }}>
        {children}
      </Container>
    </Box>
  )
}
