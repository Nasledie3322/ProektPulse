import React from 'react';
import { Routes, Route, Navigate } from 'react-router-dom';
import { useAuth } from './context/AuthContext';
import { Login } from './pages/Login';
import { Dashboard } from './pages/Dashboard';
import { Catalog } from './pages/Catalog';
import { Sidebar } from './components/Sidebar';
import { Orders } from './pages/Orders';
import { AIChat } from './pages/AIChat';

import { WarehouseProvider } from './context/WarehouseContext';

const ProtectedRoute = ({ children }: { children: React.ReactNode }) => {
  const { isAuthenticated } = useAuth();
  if (!isAuthenticated) return <Navigate to="/login" replace />;
  return (
    <WarehouseProvider>
        <div className="app-layout">
          <Sidebar />
          {children}
        </div>
    </WarehouseProvider>
  );
};

export const App = () => {
  return (
    <Routes>
      <Route path="/login" element={<Login />} />
      <Route path="/" element={<ProtectedRoute><Dashboard /></ProtectedRoute>} />
      <Route path="/catalog" element={<ProtectedRoute><Catalog /></ProtectedRoute>} />
      <Route path="/orders" element={<ProtectedRoute><Orders /></ProtectedRoute>} />
      <Route path="/ai" element={<ProtectedRoute><AIChat /></ProtectedRoute>} />
    </Routes>
  );
};

export default App;
