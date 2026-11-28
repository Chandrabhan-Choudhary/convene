import { BrowserRouter, Routes, Route, Link, Navigate } from 'react-router-dom';
import { AuthProvider, useAuth } from './context/AuthContext';
import EventsPage from './pages/EventsPage';
import AuthPage from './pages/AuthPage';
import MyBookingsPage from './pages/MyBookingsPage';
import OrganiserPage from './pages/OrganiserPage';
import AdminDashboardPage from './pages/AdminDashboardPage';
import './App.css';

function Navbar() {
  const { user, logout } = useAuth();
  return (
    <nav className="navbar">
      <Link to="/" className="brand">Convene</Link>
      <div className="nav-links">
        <Link to="/">Events</Link>
        {user && <Link to="/my-bookings">My Bookings</Link>}
        {(user?.role === 'EventOrganiser' || user?.role === 'SuperAdmin') && (
          <Link to="/organiser">Organiser</Link>
        )}
        {user?.role === 'SuperAdmin' && <Link to="/admin">Admin</Link>}
        {user ? (
          <button onClick={logout}>Logout ({user.fullName})</button>
        ) : (
          <>
            <Link to="/login">Login</Link>
            <Link to="/register">Register</Link>
          </>
        )}
      </div>
    </nav>
  );
}

export default function App() {
  return (
    <AuthProvider>
      <BrowserRouter>
        <Navbar />
        <main className="container">
          <Routes>
            <Route path="/" element={<EventsPage />} />
            <Route path="/login" element={<AuthPage mode="login" />} />
            <Route path="/register" element={<AuthPage mode="register" />} />
            <Route path="/my-bookings" element={<MyBookingsPage />} />
            <Route path="/organiser" element={<OrganiserPage />} />
            <Route path="/admin" element={<AdminDashboardPage />} />
            <Route path="*" element={<Navigate to="/" />} />
          </Routes>
        </main>
      </BrowserRouter>
    </AuthProvider>
  );
}