import { BrowserRouter, Routes, Route, Navigate } from 'react-router-dom';
import { Toaster } from 'react-hot-toast';
import { useAuth } from './hooks/useAuth';
import Navbar from './components/Navbar';
import LoginPage from './pages/LoginPage';
import RegisterPage from './pages/RegisterPage';
import TasksPage from './pages/TasksPage';
import './App.css';

function PrivateRoute({ children }: { children: React.ReactNode }) {
  const { isAuthenticated } = useAuth();
  return isAuthenticated ? <>{children}</> : <Navigate to="/login" replace />;
}

export default function App() {
  const { user, isAuthenticated, saveAuth, logout } = useAuth();

  return (
    <BrowserRouter>
      <Toaster position="top-right" toastOptions={{ duration: 3000 }} />
      {isAuthenticated && user && <Navbar user={user} onLogout={logout} />}
      <main className={isAuthenticated ? 'main-authenticated' : ''}>
        <Routes>
          <Route path="/login" element={
            isAuthenticated ? <Navigate to="/tasks" replace /> : <LoginPage onLogin={saveAuth} />
          } />
          <Route path="/register" element={
            isAuthenticated ? <Navigate to="/tasks" replace /> : <RegisterPage onLogin={saveAuth} />
          } />
          <Route path="/tasks" element={
            <PrivateRoute><TasksPage /></PrivateRoute>
          } />
          <Route path="*" element={<Navigate to={isAuthenticated ? '/tasks' : '/login'} replace />} />
        </Routes>
      </main>
    </BrowserRouter>
  );
}
