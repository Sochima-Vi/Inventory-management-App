import { CssBaseline, ThemeProvider, createTheme } from '@mui/material'
import { Navigate, Route, Routes } from 'react-router-dom'
import Layout from './components/Layout'
import InventoryPage from './pages/InventoryPage'
import UsersPage from './pages/UsersPage'

const theme = createTheme({
  palette: {
    primary: { main: '#1565c0' },
    background: { default: '#f5f6fa' },
  },
  shape: { borderRadius: 8 },
})

export default function App() {
  return (
    <ThemeProvider theme={theme}>
      <CssBaseline />
      <Layout>
        <Routes>
          <Route path="/" element={<Navigate to="/users" replace />} />
          <Route path="/users" element={<UsersPage />} />
          <Route path="/inventory" element={<InventoryPage />} />
        </Routes>
      </Layout>
    </ThemeProvider>
  )
}
