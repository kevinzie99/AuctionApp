import { BrowserRouter, Routes, Route } from 'react-router-dom'
import AuctionsPage from './pages/AuctionsPage'
import LoginPage from './pages/LoginPage'
import RegisterPage from './pages/RegisterPage'
import AuctionDetailPage from './pages/AuctionDetailPage'
import './App.css'

function App() {
  return (
    <BrowserRouter>
      <Routes>
        <Route path="/" element={<LoginPage />} />
        <Route path="/auctions" element={<AuctionsPage />} />
        <Route path="/register" element={<RegisterPage />} />
        <Route path="/auctions/:id" element={<AuctionDetailPage />} />
      </Routes>
    </BrowserRouter>
  )
}

export default App