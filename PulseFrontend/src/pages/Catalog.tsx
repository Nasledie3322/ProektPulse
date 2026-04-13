import React, { useEffect, useState, useCallback } from 'react';
import { apiClient } from '../api/axios';
import { Plus, Search, Edit2, Trash2, Loader2, RefreshCw, X } from 'lucide-react';
import { useAuth } from '../context/AuthContext';
import { useWarehouse } from '../context/WarehouseContext';
import { StockHistoryModal } from '../components/StockHistoryModal';

interface Product {
  id: number;
  name: string;
  description: string;
  price: number;
  stockQuantity: number;
  warehouseId?: number;
  imageUrl?: string;
  activeDiscountPercentage?: number;
  activeDiscountEndDate?: string;
}

const DiscountBadge = ({ percentage, endDate }: { percentage: number, endDate: string }) => {
  const [timeLeft, setTimeLeft] = useState<{ d: number, h: number, m: number, s: number } | null>(null);

  useEffect(() => {
    const end = new Date(endDate).getTime();
    const timer = setInterval(() => {
      const now = new Date().getTime();
      const distance = end - now;
      
      if (distance < 0) {
        setTimeLeft(null);
        clearInterval(timer);
        return;
      }
      
      setTimeLeft({
        d: Math.floor(distance / (1000 * 60 * 60 * 24)),
        h: Math.floor((distance % (1000 * 60 * 60 * 24)) / (1000 * 60 * 60)),
        m: Math.floor((distance % (1000 * 60 * 60)) / (1000 * 60)),
        s: Math.floor((distance % (1000 * 60)) / 1000)
      });
    }, 1000);
    return () => clearInterval(timer);
  }, [endDate]);

  return (
    <div style={{ display: 'flex', flexDirection: 'column', alignItems: 'flex-end' }}>
       <div style={{ background: 'var(--danger-color)', color: 'white', padding: '4px 8px', borderRadius: '4px', fontSize: '0.75rem', fontWeight: 600, display: 'inline-block', marginBottom: '4px' }}>
         -{percentage}%
       </div>
       {timeLeft && (
         <div style={{ fontSize: '0.7rem', color: 'var(--text-secondary)' }}>
           До конца: {timeLeft.d}д {String(timeLeft.h).padStart(2,'0')}:{String(timeLeft.m).padStart(2,'0')}:{String(timeLeft.s).padStart(2,'0')}
         </div>
       )}
    </div>
  );
};

export const Catalog: React.FC = () => {
  const { selectedWarehouseId } = useWarehouse();
  const { user } = useAuth();
  const isAdmin = user?.roles?.some((r: string) => ['Admin', 'Manager'].includes(r));
  const [products, setProducts] = useState<Product[]>([]);
  const [loading, setLoading] = useState(true);
  
  // Modal state
  const [isModalOpen, setIsModalOpen] = useState(false);
  const [historyProductId, setHistoryProductId] = useState<{id: number, name: string} | null>(null);
  const [editingId, setEditingId] = useState<number | null>(null);
  const [formData, setFormData] = useState({
    name: '', description: '', price: '', stockQuantity: '', imageUrl: ''
  });
  const [saving, setSaving] = useState(false);

  const fetchProducts = useCallback(async (clearFirst = false, signal?: AbortSignal) => {
    if (clearFirst) {
      setProducts([]);
    }
    setLoading(true);

    try {
      const qs = selectedWarehouseId ? `?warehouseId=${selectedWarehouseId}` : '';
      const res = await apiClient.get(`/Products${qs}`, { signal });
      if (res.data?.data?.items) {
        setProducts(res.data.data.items);
      } else if (Array.isArray(res.data?.data)) {
        setProducts(res.data.data);
      } else if (Array.isArray(res.data)) {
        setProducts(res.data);
      }
    } catch (e: any) {
      if (e.name !== 'CanceledError' && e.message !== 'canceled') {
        console.error('Failed to fetch products', e);
        setProducts([]);
      }
    } finally {
      if (!signal || !signal.aborted) {
        setLoading(false);
      }
    }
  }, [selectedWarehouseId]);

  useEffect(() => {
    const controller = new AbortController();
    fetchProducts(true, controller.signal);
    return () => controller.abort();
  }, [fetchProducts]);

  const openCreateModal = () => {
    setEditingId(null);
    setFormData({ name: '', description: '', price: '', stockQuantity: '', imageUrl: '' });
    setIsModalOpen(true);
  };

  const openEditModal = (p: Product, e: React.MouseEvent) => {
    e.stopPropagation();
    setEditingId(p.id);
    setFormData({ name: p.name, description: p.description, price: String(p.price), stockQuantity: String(p.stockQuantity), imageUrl: p.imageUrl || '' });
    setIsModalOpen(true);
  };

  const deleteProduct = async (id: number, e: React.MouseEvent) => {
    e.stopPropagation();
    if (!window.confirm('Вы уверены, что хотите удалить этот товар?')) return;
    try {
      await apiClient.delete(`/Products/${id}`);
      fetchProducts();
    } catch (err) {
      console.error(err);
      alert('Ошибка при удалении товара');
    }
  };

  const handleSave = async (e: React.FormEvent) => {
    e.preventDefault();
    const price = parseFloat(String(formData.price));
    const stockQuantity = parseInt(String(formData.stockQuantity), 10);
    if (isNaN(price) || isNaN(stockQuantity)) {
      alert('Пожалуйста, введите корректные числовые значения');
      return;
    }
    setSaving(true);
    try {
      const payload = { ...formData, price, stockQuantity };
      if (editingId) {
        await apiClient.put(`/Products/${editingId}`, { id: editingId, ...payload, warehouseId: selectedWarehouseId });
      } else {
        await apiClient.post('/Products', { ...payload, warehouseId: selectedWarehouseId });
      }
      setIsModalOpen(false);
      fetchProducts();
    } catch (err) {
      console.error(err);
      alert('Ошибка при сохранении товара (Возможно у данного аккаунта нет прав)');
    } finally {
      setSaving(false);
    }
  };

  return (
    <div className="main-content" style={{ position: 'relative' }}>
      <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
        <h1 className="page-title">Каталог товаров</h1>
        {isAdmin && (
          <button className="btn-primary" onClick={openCreateModal}>
            <Plus size={18} />
            Добавить товар
          </button>
        )}
      </div>

      <div className="glass-panel" style={{ padding: '24px' }}>
        <div style={{ display: 'flex', gap: '16px', marginBottom: '24px' }}>
          <div style={{ position: 'relative', flex: 1, maxWidth: '400px' }}>
             <Search size={18} style={{ position: 'absolute', left: '16px', top: '15px', color: 'var(--text-secondary)' }} />
             <input type="text" className="input-field" placeholder="Поиск по названию или SKU..." style={{ paddingLeft: '44px' }} />
          </div>
          <button className="btn-secondary" onClick={() => fetchProducts(true)}>
            <RefreshCw size={18} /> Обновить
          </button>
        </div>

        {loading && products.length === 0 ? (
          <div style={{ display: 'flex', justifyContent: 'center', padding: '64px', color: 'var(--text-secondary)' }}>
            <Loader2 className="spinner" size={32} style={{ animation: 'spin 1s linear infinite' }} />
          </div>
        ) : products.length === 0 ? (
          <div style={{ textAlign: 'center', padding: '64px', color: 'var(--text-secondary)' }}>
            <p>Товары не найдены. Нажмите "Добавить товар" чтобы создать первый.</p>
          </div>
        ) : (
          <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fill, minmax(300px, 1fr))', gap: '20px', opacity: loading ? 0.5 : 1, transition: 'opacity 0.2s', pointerEvents: loading ? 'none' : 'auto' }}>
            {products.map(p => (
              <div key={p.id} className="glass-panel" style={{ padding: '20px', transition: 'transform 0.2s', background: 'rgba(255,255,255,0.02)' }} 
                   onMouseEnter={e => e.currentTarget.style.transform = 'translateY(-4px)'} 
                   onMouseLeave={e => e.currentTarget.style.transform = 'translateY(0)'}>
                
                <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'flex-start', marginBottom: '12px' }}>
                  <div style={{ background: 'rgba(59, 130, 246, 0.2)', color: 'var(--accent-color)', padding: '4px 8px', borderRadius: '4px', fontSize: '0.75rem', fontWeight: 600, cursor: 'pointer' }}
                       onClick={(e) => { e.stopPropagation(); setHistoryProductId({id: p.id, name: p.name}); }}>
                    История остатков 👀
                  </div>
                  <div style={{ display: 'flex', gap: '8px' }}>
                    {isAdmin && <Edit2 size={16} color="var(--accent-color)" style={{ cursor: 'pointer' }} onClick={(e) => openEditModal(p, e)} />}
                    {isAdmin && <Trash2 size={16} color="var(--danger-color)" style={{ cursor: 'pointer' }} onClick={(e) => deleteProduct(p.id, e)} />}
                  </div>
                </div>

                {p.imageUrl ? (
                    <div style={{ width: '100%', height: '160px', borderRadius: '8px', overflow: 'hidden', marginBottom: '16px' }}>
                       <img src={p.imageUrl} alt={p.name} 
                            style={{ width: '100%', height: '100%', objectFit: 'cover' }}
                            onError={(e) => {
                                e.currentTarget.style.display = 'none';
                                e.currentTarget.parentElement!.innerHTML = '<div style="width:100%;height:100%;display:flex;align-items:center;justify-content:center;background:rgba(255,255,255,0.05);border:1px dashed var(--glass-border);color:var(--text-secondary)">Фото не найдено</div>';
                            }}
                       />
                    </div>
                ) : (
                    <div style={{ width: '100%', height: '160px', borderRadius: '8px', background: 'rgba(255,255,255,0.05)', display: 'flex', alignItems: 'center', justifyContent: 'center', marginBottom: '16px', border: '1px dashed var(--glass-border)' }}>
                       <span style={{ color: 'var(--text-secondary)' }}>Нет фото</span>
                    </div>
                )}

                <h3 style={{ fontSize: '1.25rem', marginBottom: '8px' }}>{p.name}</h3>
                <p style={{ color: 'var(--text-secondary)', fontSize: '0.9rem', marginBottom: '16px', display: '-webkit-box', WebkitLineClamp: 2, WebkitBoxOrient: 'vertical', overflow: 'hidden' }}>
                  {p.description}
                </p>

                <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', borderTop: '1px solid var(--glass-border)', paddingTop: '16px' }}>
                  {p.activeDiscountPercentage && p.activeDiscountEndDate ? (
                    <div style={{ display: 'flex', gap: '8px', alignItems: 'center' }}>
                        <div>
                          <span style={{ fontSize: '1rem', fontWeight: 500, textDecoration: 'line-through', color: 'var(--text-secondary)', display: 'block' }}>${p.price.toFixed(2)}</span>
                          <span style={{ fontSize: '1.5rem', fontWeight: 700, color: 'var(--success-color)' }}>
                              ${(p.price - (p.price * (p.activeDiscountPercentage / 100))).toFixed(2)}
                          </span>
                        </div>
                        <DiscountBadge percentage={p.activeDiscountPercentage} endDate={p.activeDiscountEndDate} />
                    </div>
                  ) : (
                    <span style={{ fontSize: '1.5rem', fontWeight: 700 }}>${p.price.toFixed(2)}</span>
                  )}
                  <span style={{ 
                    fontSize: '0.85rem', fontWeight: 500, padding: '4px 10px', borderRadius: '12px',
                    background: p.stockQuantity > 10 ? 'rgba(16, 185, 129, 0.1)' : 'rgba(239, 68, 68, 0.1)',
                    color: p.stockQuantity > 10 ? 'var(--success-color)' : 'var(--danger-color)'
                  }}>
                    Остаток: {p.stockQuantity}
                  </span>
                </div>
              </div>
            ))}
          </div>
        )}
      </div>

      {/* Glass Modal Overlay */}
      {isModalOpen && (
        <div style={{ 
          position: 'fixed', top: 0, left: 0, width: '100%', height: '100%', 
          background: 'rgba(0,0,0,0.5)', backdropFilter: 'blur(8px)', zIndex: 1000, 
          display: 'flex', justifyContent: 'center', alignItems: 'center' 
        }}>
          <div className="glass-panel" style={{ width: '100%', maxWidth: '500px', padding: '32px', position: 'relative' }}>
             <button onClick={() => setIsModalOpen(false)} style={{ position: 'absolute', top: '16px', right: '16px', background: 'transparent', border: 'none', color: 'var(--text-secondary)', cursor: 'pointer' }}>
               <X size={24} />
             </button>
             <h2 style={{ marginBottom: '24px', fontSize: '1.5rem' }}>{editingId ? 'Редактировать товар' : 'Добавить товар'}</h2>
             
             <form onSubmit={handleSave} style={{ display: 'flex', flexDirection: 'column', gap: '16px' }}>
                <input required type="text" className="input-field" placeholder="Название товара" value={formData.name} onChange={e => setFormData({...formData, name: e.target.value})} />
                <textarea required className="input-field" placeholder="Описание" rows={3} value={formData.description} onChange={e => setFormData({...formData, description: e.target.value})} />
                
                <div style={{ display: 'flex', gap: '16px' }}>
                   <div style={{ flex: 1 }}>
                     <label style={{ fontSize: '0.85rem', color: 'var(--text-secondary)', marginBottom: '8px', display: 'block' }}>Цена ($)</label>
                     <input required type="number" step="0.01" min="0" className="input-field" value={formData.price} onChange={e => setFormData({...formData, price: e.target.value})} />
                   </div>
                   <div style={{ flex: 1 }}>
                     <label style={{ fontSize: '0.85rem', color: 'var(--text-secondary)', marginBottom: '8px', display: 'block' }}>Остаток (шт)</label>
                     <input required type="number" min="0" className="input-field" value={formData.stockQuantity} onChange={e => setFormData({...formData, stockQuantity: e.target.value})} />
                   </div>
                </div>

                <div>
                   <label style={{ fontSize: '0.85rem', color: 'var(--text-secondary)', marginBottom: '8px', display: 'block' }}>URL изображения (фото)</label>
                   <input type="url" className="input-field" placeholder="https://..." value={formData.imageUrl} onChange={e => setFormData({...formData, imageUrl: e.target.value})} />
                </div>

                <button type="submit" disabled={saving} className="btn-primary" style={{ marginTop: '16px', display: 'flex', justifyContent: 'center' }}>
                  {saving ? <Loader2 size={20} className="spinner" style={{ animation: 'spin 1s linear infinite' }} /> : 'Сохранить'}
                </button>
             </form>
          </div>
        </div>
      )}
      
      {historyProductId && (
          <StockHistoryModal 
            productId={historyProductId.id} 
            productName={historyProductId.name}
            onClose={() => setHistoryProductId(null)} 
          />
      )}

      <style>{`
        @keyframes spin { 100% { transform: rotate(360deg); } }
      `}</style>
    </div>
  );
};

export default Catalog;
