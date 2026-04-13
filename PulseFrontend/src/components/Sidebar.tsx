import React, { useState, useRef, useEffect } from 'react';
import { NavLink } from 'react-router-dom';
import { LayoutDashboard, Package, LogOut, FileText, UserCircle, MapPin, Sparkles, ChevronDown, Check } from 'lucide-react';
import { useAuth } from '../context/AuthContext';
import { useWarehouse } from '../context/WarehouseContext';

export const Sidebar: React.FC = () => {
  const { user, logout } = useAuth();
  const { warehouses, selectedWarehouseId, setSelectedWarehouseId } = useWarehouse();
  
  const [isWarehouseOpen, setIsWarehouseOpen] = useState(false);
  const dropdownRef = useRef<HTMLDivElement>(null);

  useEffect(() => {
    const handleClickOutside = (event: MouseEvent) => {
      if (dropdownRef.current && !dropdownRef.current.contains(event.target as Node)) {
        setIsWarehouseOpen(false);
      }
    };
    document.addEventListener('mousedown', handleClickOutside);
    return () => document.removeEventListener('mousedown', handleClickOutside);
  }, []);

  const links = [
    { to: '/', icon: <LayoutDashboard size={20} />, label: 'Дашборд' },
    { to: '/catalog', icon: <Package size={20} />, label: 'Каталог товаров' },
    { to: '/orders', icon: <FileText size={20} />, label: 'Заказы' },
    { to: '/ai', icon: <Sparkles size={20} />, label: 'AI Помощник' },
  ];

  return (
    <div className="glass-panel" style={{ width: '280px', margin: '16px', display: 'flex', flexDirection: 'column', overflow: 'hidden' }}>
      <div style={{ padding: '24px', borderBottom: '1px solid var(--glass-border)', display: 'flex', alignItems: 'center', gap: '12px' }}>
        <img src="/favicon.svg" alt="Pulse Logo" style={{ width: '32px', height: '32px' }} />
        <div>
          <h2 style={{ fontSize: '1.5rem', fontWeight: 700, background: 'linear-gradient(90deg, #3b82f6, #10b981)', WebkitBackgroundClip: 'text', WebkitTextFillColor: 'transparent', margin: 0, lineHeight: 1.2 }}>
            Pulse
          </h2>
        </div>
      </div>

      <div style={{ padding: '16px 24px', borderBottom: '1px solid var(--glass-border)' }}>
        <div style={{ color: 'var(--text-secondary)', fontSize: '0.75rem', fontWeight: 600, marginBottom: '8px', textTransform: 'uppercase', letterSpacing: '0.05em' }}>Филиал</div>
        
        <div ref={dropdownRef} style={{ position: 'relative' }}>
          <button 
            onClick={() => setIsWarehouseOpen(!isWarehouseOpen)}
            style={{ 
              width: '100%', 
              display: 'flex', 
              alignItems: 'center', 
              justifyContent: 'space-between',
              padding: '10px 12px', 
              background: 'rgba(255, 255, 255, 0.03)', 
              border: '1px solid var(--glass-border)',
              borderRadius: '12px',
              color: 'var(--text-primary)',
              cursor: 'pointer',
              transition: 'all 0.2s ease',
            }}
            onMouseEnter={(e) => e.currentTarget.style.background = 'rgba(255, 255, 255, 0.08)'}
            onMouseLeave={(e) => e.currentTarget.style.background = 'rgba(255, 255, 255, 0.03)'}
          >
            <div style={{ display: 'flex', alignItems: 'center', gap: '12px' }}>
              <div style={{ background: 'rgba(59, 130, 246, 0.1)', padding: '8px', borderRadius: '8px', color: 'var(--accent-color)' }}>
                <MapPin size={18} />
              </div>
              <div style={{ textAlign: 'left' }}>
                <div style={{ fontSize: '0.7rem', color: 'var(--text-secondary)', marginBottom: '2px' }}>Склад</div>
                <div style={{ fontSize: '0.9rem', fontWeight: 600, whiteSpace: 'nowrap', overflow: 'hidden', textOverflow: 'ellipsis', maxWidth: '120px' }}>
                  {selectedWarehouseId ? warehouses.find(w => w.id === selectedWarehouseId)?.name : 'Выберите склад'}
                </div>
              </div>
            </div>
            <ChevronDown size={18} style={{ color: 'var(--text-secondary)', transform: isWarehouseOpen ? 'rotate(180deg)' : 'none', transition: 'transform 0.2s' }} />
          </button>

          {isWarehouseOpen && (
            <div style={{ 
              position: 'absolute', 
              top: 'calc(100% + 8px)', 
              left: 0, 
              width: '100%', 
              background: '#1e293b', 
              border: '1px solid var(--glass-border)',
              borderRadius: '12px',
              padding: '8px',
              zIndex: 50,
              boxShadow: '0 10px 25px -5px rgba(0, 0, 0, 0.5), 0 8px 10px -6px rgba(0, 0, 0, 0.1)',
              maxHeight: '200px',
              overflowY: 'auto'
            }}>
              {warehouses.length === 0 ? (
                <div style={{ padding: '8px 12px', fontSize: '0.85rem', color: 'var(--text-secondary)', textAlign: 'center' }}>Нет складов</div>
              ) : (
                warehouses.map(w => (
                  <button
                    key={w.id}
                    onClick={() => {
                      setSelectedWarehouseId(w.id);
                      setIsWarehouseOpen(false);
                    }}
                    style={{
                      width: '100%',
                      display: 'flex',
                      alignItems: 'center',
                      justifyContent: 'space-between',
                      padding: '10px 12px',
                      background: selectedWarehouseId === w.id ? 'rgba(59, 130, 246, 0.15)' : 'transparent',
                      border: 'none',
                      borderRadius: '8px',
                      color: selectedWarehouseId === w.id ? 'var(--accent-color)' : 'var(--text-primary)',
                      fontSize: '0.9rem',
                      fontWeight: selectedWarehouseId === w.id ? 600 : 400,
                      cursor: 'pointer',
                      transition: 'all 0.15s ease',
                      textAlign: 'left'
                    }}
                    onMouseEnter={(e) => { if (selectedWarehouseId !== w.id) e.currentTarget.style.background = 'rgba(255, 255, 255, 0.05)'; }}
                    onMouseLeave={(e) => { if (selectedWarehouseId !== w.id) e.currentTarget.style.background = 'transparent'; }}
                  >
                    <span style={{ overflow: 'hidden', textOverflow: 'ellipsis', whiteSpace: 'nowrap' }}>{w.name}</span>
                    {selectedWarehouseId === w.id && <Check size={16} />}
                  </button>
                ))
              )}
            </div>
          )}
        </div>
      </div>

      <div style={{ flex: 1, padding: '24px 16px', display: 'flex', flexDirection: 'column', gap: '8px' }}>
        {links.map((link) => (
          <NavLink 
            key={link.to} 
            to={link.to}
            style={({ isActive }) => ({
              display: 'flex',
              alignItems: 'center',
              gap: '12px',
              padding: '12px 16px',
              borderRadius: '8px',
              color: isActive ? 'var(--text-primary)' : 'var(--text-secondary)',
              background: isActive ? 'rgba(59, 130, 246, 0.15)' : 'transparent',
              textDecoration: 'none',
              transition: 'all 0.2s ease',
              borderLeft: isActive ? '3px solid var(--accent-color)' : '3px solid transparent'
            })}
          >
            {link.icon}
            <span style={{ fontWeight: 500 }}>{link.label}</span>
          </NavLink>
        ))}
      </div>

      <div style={{ padding: '24px', borderTop: '1px solid var(--glass-border)' }}>
        <div style={{ display: 'flex', alignItems: 'center', gap: '12px', marginBottom: '16px' }}>
          <div style={{ width: '40px', height: '40px', borderRadius: '50%', background: 'var(--accent-color)', display: 'flex', alignItems: 'center', justifyContent: 'center' }}>
            <UserCircle size={24} color="white" />
          </div>
          <div>
            <p style={{ fontSize: '0.9rem', fontWeight: 600 }}>{user?.fullName || 'Пользователь'}</p>
            <p style={{ fontSize: '0.75rem', color: 'var(--text-secondary)' }}>{user?.roles?.join(', ') || 'user'}</p>
          </div>
        </div>
        <button onClick={logout} style={{ width: '100%', display: 'flex', alignItems: 'center', gap: '8px', padding: '10px', background: 'transparent', border: '1px solid rgba(239, 68, 68, 0.3)', color: 'var(--danger-color)', borderRadius: '8px', cursor: 'pointer', transition: 'all 0.2s', justifyContent: 'center' }}>
          <LogOut size={18} />
          Выйти
        </button>
      </div>
    </div>
  );
};
