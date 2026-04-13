import React, { useEffect, useState } from 'react';
import { apiClient } from '../api/axios';
import { Plus, Loader2, X, XCircle, ShoppingCart } from 'lucide-react';

interface OrderItem {
  productId: number;
  productName?: string;
  quantity: number;
  price: number;
}

interface Order {
  id: number;
  userId: string;
  orderDate: string;
  totalAmount: number;
  status: string;
  items: OrderItem[];
}

interface Product {
  id: number;
  name: string;
  price: number;
  stockQuantity: number;
}

export const Orders: React.FC = () => {
  const [orders, setOrders] = useState<Order[]>([]);
  const [loading, setLoading] = useState(true);
  const [showModal, setShowModal] = useState(false);
  const [products, setProducts] = useState<Product[]>([]);
  const [cart, setCart] = useState<{ productId: number; quantity: number }[]>([]);
  const [saving, setSaving] = useState(false);
  const [activeTab, setActiveTab] = useState<'all' | 'Created' | 'Completed' | 'Cancelled'>('all');

  const fetchOrders = async () => {
    setLoading(true);
    try {
      const res = await apiClient.get('/Orders');
      const data = res.data?.data?.items || res.data?.data || [];
      setOrders(Array.isArray(data) ? data : []);
    } catch (e) {
      console.error(e);
    } finally {
      setLoading(false);
    }
  };

  const fetchProducts = async () => {
    try {
      const res = await apiClient.get('/Products');
      const items = res.data?.data?.items || res.data?.data || [];
      setProducts(Array.isArray(items) ? items : []);
    } catch (e) {
      console.error(e);
    }
  };

  useEffect(() => { fetchOrders(); }, []);

  const openModal = () => {
    fetchProducts();
    setCart([]);
    setShowModal(true);
  };

  const addToCart = (productId: number) => {
    if (cart.find(c => c.productId === productId)) return;
    setCart([...cart, { productId, quantity: 1 }]);
  };

  const updateQty = (productId: number, qty: number) => {
    setCart(cart.map(c => c.productId === productId ? { ...c, quantity: Math.max(1, qty) } : c));
  };

  const removeFromCart = (productId: number) => {
    setCart(cart.filter(c => c.productId !== productId));
  };

  const handleCreateOrder = async () => {
    if (cart.length === 0) return;
    setSaving(true);
    try {
      await apiClient.post('/Orders', { items: cart });
      setShowModal(false);
      fetchOrders();
    } catch (err: unknown) {
      const axiosErr = err as { response?: { data?: { detail?: string } | string } };
      const detail = typeof axiosErr?.response?.data === 'object' ? axiosErr?.response?.data?.detail : axiosErr?.response?.data;
      alert(detail || 'Ошибка при создании заказа');
    } finally {
      setSaving(false);
    }
  };

  const cancelOrder = async (id: number) => {
    if (!window.confirm('Отменить заказ #' + id + '?')) return;
    try {
      await apiClient.post(`/Orders/${id}/cancel`);
      fetchOrders();
    } catch (err: unknown) {
      const axiosErr = err as { response?: { data?: { detail?: string } } };
      alert(axiosErr?.response?.data?.detail || 'Ошибка при отмене');
    }
  };

  const getStatusStyle = (status: string) => {
    const s = status.toLowerCase();
    if (s === 'cancelled') return { bg: 'rgba(239, 68, 68, 0.1)', color: 'var(--danger-color)', label: 'Отменён' };
    if (s === 'completed') return { bg: 'rgba(16, 185, 129, 0.1)', color: 'var(--success-color)', label: 'Выполнен' };
    return { bg: 'rgba(59, 130, 246, 0.1)', color: 'var(--accent-color)', label: 'Создан' };
  };

  const cartTotal = cart.reduce((sum, c) => {
    const p = products.find(pr => pr.id === c.productId);
    return sum + (p ? p.price * c.quantity : 0);
  }, 0);

  return (
    <div className="main-content" style={{ position: 'relative' }}>
      <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
        <h1 className="page-title">Заказы</h1>
        <button className="btn-primary" onClick={openModal}>
          <ShoppingCart size={18} /> Новый заказ
        </button>
      </div>

      <div className="glass-panel" style={{ padding: '24px' }}>
        <div style={{ display: 'flex', gap: '8px', marginBottom: '24px', borderBottom: '1px solid var(--glass-border)', paddingBottom: '16px' }}>
          {[
            { id: 'all', label: 'Все заказы' },
            { id: 'Created', label: 'Активные' },
            { id: 'Completed', label: 'Завершенные' },
            { id: 'Cancelled', label: 'Отмененные' }
          ].map(tab => (
            <button
              key={tab.id}
              onClick={() => setActiveTab(tab.id as typeof activeTab)}
              style={{
                background: activeTab === tab.id ? 'rgba(59, 130, 246, 0.15)' : 'transparent',
                color: activeTab === tab.id ? 'var(--accent-color)' : 'var(--text-secondary)',
                border: 'none',
                padding: '8px 16px',
                borderRadius: '8px',
                fontWeight: activeTab === tab.id ? 600 : 500,
                cursor: 'pointer',
                transition: 'all 0.2s',
              }}
            >
              {tab.label}
            </button>
          ))}
        </div>

        {loading ? (
          <div style={{ display: 'flex', justifyContent: 'center', padding: '64px' }}>
            <Loader2 size={32} style={{ animation: 'spin 1s linear infinite', color: 'var(--text-secondary)' }} />
          </div>
        ) : orders.filter(o => activeTab === 'all' || o.status === activeTab).length === 0 ? (
          <p style={{ textAlign: 'center', padding: '40px', color: 'var(--text-secondary)' }}>Заказов пока нет. Нажмите "Новый заказ" чтобы создать первый! 🛒</p>
        ) : (
          <div style={{ display: 'flex', flexDirection: 'column', gap: '16px' }}>
            {orders
              .filter(o => activeTab === 'all' || o.status === activeTab)
              .map(o => {
              const st = getStatusStyle(o.status);
              return (
                <div key={o.id} style={{ display: 'flex', flexDirection: 'column', padding: '20px', background: 'rgba(255,255,255,0.02)', borderRadius: '12px', border: '1px solid var(--glass-border)', transition: 'transform 0.2s' }}
                  onMouseEnter={e => e.currentTarget.style.transform = 'translateX(4px)'}
                  onMouseLeave={e => e.currentTarget.style.transform = 'translateX(0)'}>
                  
                  <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'flex-start', marginBottom: '16px' }}>
                    <div style={{ display: 'flex', flexDirection: 'column', gap: '4px' }}>
                      <div style={{ display: 'flex', alignItems: 'center', gap: '12px' }}>
                        <span style={{ fontWeight: 700, color: 'var(--accent-color)', fontSize: '1.2rem' }}>#{o.id}</span>
                        <span style={{ padding: '4px 10px', borderRadius: '12px', fontSize: '0.75rem', fontWeight: 600, background: st.bg, color: st.color, textTransform: 'uppercase' }}>{st.label}</span>
                      </div>
                      <span style={{ color: 'var(--text-secondary)', fontSize: '0.85rem' }}>{new Date(o.orderDate).toLocaleDateString('ru-RU')} {new Date(o.orderDate).toLocaleTimeString('ru-RU', { hour: '2-digit', minute: '2-digit' })}</span>
                    </div>

                    <div style={{ display: 'flex', gap: '16px', alignItems: 'center' }}>
                      <div style={{ display: 'flex', flexDirection: 'column', alignItems: 'flex-end' }}>
                        <span style={{ fontSize: '0.75rem', color: 'var(--text-secondary)', textTransform: 'uppercase' }}>Сумма</span>
                        <span style={{ fontWeight: 700, fontSize: '1.25rem' }}>${o.totalAmount?.toFixed(2)}</span>
                      </div>
                      
                      {o.status?.toLowerCase() === 'created' && (
                        <button onClick={() => cancelOrder(o.id)} style={{ background: 'rgba(239, 68, 68, 0.1)', border: '1px solid rgba(239, 68, 68, 0.3)', color: 'var(--danger-color)', padding: '8px 16px', borderRadius: '8px', cursor: 'pointer', fontSize: '0.85rem', fontWeight: 600, display: 'flex', alignItems: 'center', gap: '6px', transition: 'all 0.2s' }}
                        onMouseEnter={e => e.currentTarget.style.background = 'rgba(239, 68, 68, 0.2)'}
                        onMouseLeave={e => e.currentTarget.style.background = 'rgba(239, 68, 68, 0.1)'}
                        >
                          <XCircle size={16} /> Отменить заказ
                        </button>
                      )}
                    </div>
                  </div>

                  <div style={{ background: 'rgba(0,0,0,0.2)', padding: '12px 16px', borderRadius: '8px', fontSize: '0.85rem' }}>
                    <div style={{ color: 'var(--text-secondary)', marginBottom: '8px', fontWeight: 600 }}>Cостав заказа ({o.items?.length || 0} позиций):</div>
                    <div style={{ display: 'grid', gap: '8px' }}>
                      {o.items?.map((item, idx) => (
                        <div key={idx} style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', paddingBottom: '4px', borderBottom: idx !== o.items.length - 1 ? '1px dashed rgba(255,255,255,0.1)' : 'none' }}>
                          <span style={{ color: 'var(--text-primary)' }}>{item.productName || `Товар #${item.productId}`} <span style={{ color: 'var(--text-secondary)' }}>x{item.quantity}</span></span>
                          <span style={{ fontWeight: 500 }}>${(item.price * item.quantity).toFixed(2)}</span>
                        </div>
                      ))}
                    </div>
                  </div>
                </div>
              );
            })}
          </div>
        )}
      </div>

      {/* Create Order Modal */}
      {showModal && (
        <div style={{ position: 'fixed', top: 0, left: 0, width: '100%', height: '100%', background: 'rgba(0,0,0,0.5)', backdropFilter: 'blur(8px)', zIndex: 1000, display: 'flex', justifyContent: 'center', alignItems: 'center' }}>
          <div className="glass-panel" style={{ width: '100%', maxWidth: '650px', maxHeight: '85vh', padding: '32px', position: 'relative', display: 'flex', flexDirection: 'column' }}>
            <button onClick={() => setShowModal(false)} style={{ position: 'absolute', top: '16px', right: '16px', background: 'transparent', border: 'none', color: 'var(--text-secondary)', cursor: 'pointer' }}>
              <X size={24} />
            </button>
            <h2 style={{ marginBottom: '20px' }}>🛒 Новый заказ</h2>

            <div style={{ flex: 1, overflowY: 'auto', marginBottom: '16px' }}>
              <p style={{ color: 'var(--text-secondary)', fontSize: '0.9rem', marginBottom: '12px' }}>Выберите товары:</p>
              <div style={{ display: 'flex', flexDirection: 'column', gap: '8px' }}>
                {products.filter(p => p.stockQuantity > 0).map(p => {
                  const inCart = cart.find(c => c.productId === p.id);
                  return (
                    <div key={p.id} style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', padding: '12px', background: inCart ? 'rgba(59,130,246,0.1)' : 'rgba(255,255,255,0.02)', border: `1px solid ${inCart ? 'rgba(59,130,246,0.3)' : 'var(--glass-border)'}`, borderRadius: '8px' }}>
                      <div>
                        <span style={{ fontWeight: 500 }}>{p.name}</span>
                        <span style={{ color: 'var(--text-secondary)', marginLeft: '12px', fontSize: '0.85rem' }}>${p.price.toFixed(2)} • {p.stockQuantity} шт.</span>
                      </div>
                      {inCart ? (
                        <div style={{ display: 'flex', gap: '8px', alignItems: 'center' }}>
                          <input type="number" min={1} max={p.stockQuantity} value={inCart.quantity} onChange={e => updateQty(p.id, parseInt(e.target.value) || 1)} className="input-field" style={{ width: '70px', padding: '6px 10px', textAlign: 'center' }} />
                          <button onClick={() => removeFromCart(p.id)} style={{ background: 'transparent', border: 'none', color: 'var(--danger-color)', cursor: 'pointer' }}><X size={18} /></button>
                        </div>
                      ) : (
                        <button onClick={() => addToCart(p.id)} style={{ background: 'rgba(59,130,246,0.15)', border: '1px solid rgba(59,130,246,0.3)', color: 'var(--accent-color)', padding: '6px 14px', borderRadius: '8px', cursor: 'pointer', fontSize: '0.85rem' }}>
                          <Plus size={14} /> Добавить
                        </button>
                      )}
                    </div>
                  );
                })}
              </div>
            </div>

            {cart.length > 0 && (
              <div style={{ borderTop: '1px solid var(--glass-border)', paddingTop: '16px', display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
                <div>
                  <span style={{ color: 'var(--text-secondary)' }}>Итого: </span>
                  <span style={{ fontSize: '1.5rem', fontWeight: 700 }}>${cartTotal.toFixed(2)}</span>
                  <span style={{ color: 'var(--text-secondary)', marginLeft: '8px' }}>({cart.length} позиций)</span>
                </div>
                <button onClick={handleCreateOrder} disabled={saving} className="btn-primary" style={{ padding: '12px 28px' }}>
                  {saving ? <Loader2 size={18} style={{ animation: 'spin 1s linear infinite' }} /> : 'Оформить заказ'}
                </button>
              </div>
            )}
          </div>
        </div>
      )}

      <style>{`@keyframes spin { 100% { transform: rotate(360deg); } }`}</style>
    </div>
  );
};
