import React, { useEffect, useState } from 'react';
import { stockHistoryApi } from '../api/apiServices';
import { X, Loader2, ArrowRight } from 'lucide-react';

interface StockHistory {
  id: number;
  change: number;
  reason: string;
  previousStock: number;
  newStock: number;
  createdAt: string;
}

interface Props {
  productId: number;
  productName: string;
  onClose: () => void;
}

export const StockHistoryModal: React.FC<Props> = ({ productId, productName, onClose }) => {
  const [history, setHistory] = useState<StockHistory[]>([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    stockHistoryApi.getByProduct(productId)
      .then(data => setHistory(data))
      .catch(err => console.error("Failed to fetch stock history", err))
      .finally(() => setLoading(false));
  }, [productId]);

  return (
    <div style={{ 
      position: 'fixed', top: 0, left: 0, width: '100%', height: '100%', 
      background: 'rgba(0,0,0,0.5)', backdropFilter: 'blur(8px)', zIndex: 1100, 
      display: 'flex', justifyContent: 'center', alignItems: 'center', padding: '16px'
    }}>
      <div className="glass-panel" style={{ width: '100%', maxWidth: '600px', padding: '24px', position: 'relative', maxHeight: '80vh', display: 'flex', flexDirection: 'column' }}>
        <button onClick={onClose} style={{ position: 'absolute', top: '16px', right: '16px', background: 'transparent', border: 'none', color: 'var(--text-secondary)', cursor: 'pointer' }}>
          <X size={24} />
        </button>
        <h2 style={{ marginBottom: '8px', fontSize: '1.25rem' }}>История остатков</h2>
        <p style={{ color: 'var(--text-secondary)', marginBottom: '24px' }}>Товар: {productName}</p>

        <div style={{ overflowY: 'auto', flex: 1, paddingRight: '8px' }}>
          {loading ? (
            <div style={{ display: 'flex', justifyContent: 'center', padding: '32px' }}>
              <Loader2 className="spinner" size={24} style={{ animation: 'spin 1s linear infinite' }} />
            </div>
          ) : history.length === 0 ? (
            <div style={{ textAlign: 'center', color: 'var(--text-secondary)', padding: '32px' }}>
              Нет записей в истории
            </div>
          ) : (
            <div style={{ display: 'flex', flexDirection: 'column', gap: '12px' }}>
              {history.map(item => (
                <div key={item.id} style={{ 
                  display: 'flex', justifyContent: 'space-between', alignItems: 'center', 
                  background: 'rgba(255,255,255,0.03)', padding: '12px 16px', borderRadius: '8px',
                  borderLeft: `4px solid ${item.change > 0 ? 'var(--success-color)' : 'var(--danger-color)'}`
                }}>
                  <div>
                    <div style={{ fontSize: '0.9rem', fontWeight: 600, marginBottom: '4px' }}>
                      {item.reason === 'Order' ? 'Заказ' : item.reason === 'Cancel' ? 'Отмена заказа' : 'Ручное изменение'}
                    </div>
                    <div style={{ fontSize: '0.8rem', color: 'var(--text-secondary)' }}>
                      {new Date(item.createdAt).toLocaleString()}
                    </div>
                  </div>
                  
                  <div style={{ display: 'flex', alignItems: 'center', gap: '12px', fontSize: '0.9rem', fontWeight: 500 }}>
                    <span style={{ color: 'var(--text-secondary)' }}>Было: {item.previousStock}</span>
                    <ArrowRight size={14} color="var(--text-secondary)" />
                    <span style={{ color: item.change > 0 ? 'var(--success-color)' : 'var(--danger-color)', fontWeight: 700 }}>
                      {item.change > 0 ? `+${item.change}` : item.change}
                    </span>
                    <ArrowRight size={14} color="var(--text-secondary)" />
                    <span>Осталось: {item.newStock}</span>
                  </div>
                </div>
              ))}
            </div>
          )}
        </div>
      </div>
    </div>
  );
};
