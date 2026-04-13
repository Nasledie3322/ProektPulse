import React, { useEffect, useState } from 'react';
import {
  Chart as ChartJS,
  CategoryScale,
  LinearScale,
  PointElement,
  LineElement,
  Title,
  Tooltip,
  Legend,
  BarElement,
  Filler
} from 'chart.js';
import { Line, Bar } from 'react-chartjs-2';
import { TrendingUp, Users, DollarSign, Package, AlertCircle } from 'lucide-react';
import { statsApi } from '../api/apiServices';
import { useWarehouse } from '../context/WarehouseContext';

ChartJS.register(CategoryScale, LinearScale, PointElement, LineElement, BarElement, Title, Tooltip, Legend, Filler);

interface GeneralStats {
  totalRevenue: number;
  totalOrdersCount: number;
  totalSoldProducts: number;
  topProducts: TopProduct[];
}

interface TopProduct {
  productName?: string;
  ProductName?: string;
  totalSold?: number;
  TotalSold?: number;
}

interface OrderSummaryItem {
  day?: string;
  Day?: string;
  totalAmount?: number;
  TotalAmount?: number;
}

interface AIRecommendation {
  productId?: number;
  ProductId?: number;
  productName?: string;
  ProductName?: string;
  currentStock?: number;
  CurrentStock?: number;
  avgDailySales?: number;
  AvgDailySales?: number;
  daysUntilDepletion?: number;
  DaysUntilDepletion?: number;
  recommendedRestockAmount?: number;
  RecommendedRestockAmount?: number;
}

export const Dashboard: React.FC = () => {
  const { selectedWarehouseId } = useWarehouse();
  const [stats, setStats] = useState<GeneralStats | null>(null);
  const [ordersSummary, setOrdersSummary] = useState<OrderSummaryItem[]>([]);
  const [aiRecs, setAiRecs] = useState<AIRecommendation[]>([]);
  const [periodDays, setPeriodDays] = useState<number>(30);

  useEffect(() => {
    statsApi.getGeneralStats(selectedWarehouseId, periodDays).then(setStats).catch(console.error);
    statsApi.getAIRecommendations(selectedWarehouseId).then(setAiRecs).catch(console.error);
    
    const to = new Date().toISOString();
    const from = new Date(Date.now() - 30 * 24 * 60 * 60 * 1000).toISOString();
    statsApi.getOrdersSummary(from, to, selectedWarehouseId).then(setOrdersSummary).catch(console.error);
  }, [selectedWarehouseId, periodDays]);

  const lineData = {
    labels: ordersSummary.map(o => new Date(o.day ?? o.Day ?? '').toLocaleDateString()),
    datasets: [
      {
        label: 'Выручка ($)',
        data: ordersSummary.map(o => o.totalAmount ?? o.TotalAmount ?? 0),
        borderColor: '#3b82f6',
        backgroundColor: 'rgba(59, 130, 246, 0.2)',
        tension: 0.4,
        fill: true,
      },
    ],
  };

  const topProducts = stats?.topProducts ?? [];
  const barData = {
    labels: topProducts.map((p: TopProduct) => p.productName ?? p.ProductName ?? '').slice(0, 5),
    datasets: [
      {
        label: 'Продажи по товарам',
        data: topProducts.map((p: TopProduct) => p.totalSold ?? p.TotalSold ?? 0).slice(0, 5),
        backgroundColor: ['rgba(59, 130, 246, 0.6)', 'rgba(16, 185, 129, 0.6)', 'rgba(245, 158, 11, 0.6)', 'rgba(239, 68, 68, 0.6)', 'rgba(139, 92, 246, 0.6)'],
      },
    ],
  };

  const chartOptions = {
    responsive: true,
    plugins: {
      legend: { labels: { color: '#e2e8f0' } },
    },
    scales: {
      x: { ticks: { color: '#94a3b8' }, grid: { color: 'rgba(255,255,255,0.05)' } },
      y: { ticks: { color: '#94a3b8' }, grid: { color: 'rgba(255,255,255,0.05)' } },
    },
  };

  const avgDailyRevenue = ordersSummary.length > 0 ? ordersSummary.reduce((sum, o) => sum + (Number(o.totalAmount || o.TotalAmount || 0)), 0) / 30 : 0;
  const forecastRevenue = avgDailyRevenue * 30;

  const cards = [
    { title: 'Общая выручка', val: `$${(stats?.totalRevenue ?? 0).toFixed(2)}`, icon: <DollarSign size={24} color="#10b981" /> },
    { title: 'Всего заказов', val: stats?.totalOrdersCount ?? 0, icon: <Package size={24} color="#3b82f6" /> },
    { title: 'Продано товаров', val: stats?.totalSoldProducts ?? 0, icon: <TrendingUp size={24} color="#f59e0b" /> },
    { title: 'Прогноз (след. 30 дней)', val: `~$${forecastRevenue.toFixed(2)}`, icon: <Users size={24} color="#8b5cf6" /> }
  ];

  return (
    <div className="main-content">
      <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: '24px' }}>
        <h1 className="page-title" style={{ marginBottom: 0 }}>Сводка (Дашборд)</h1>
        
        <div style={{ display: 'flex', gap: '12px', alignItems: 'center' }}>
          <select 
            value={periodDays} 
            onChange={(e) => setPeriodDays(Number(e.target.value))}
            className="input-field"
            style={{ width: '150px', margin: 0, padding: '8px 12px' }}
          >
            <option value={7}>За 7 дней</option>
            <option value={30}>За 30 дней</option>
            <option value={365}>За год</option>
          </select>
          <div style={{ background: 'var(--glass-bg)', padding: '8px 16px', borderRadius: '20px', fontSize: '0.85rem', color: 'var(--success-color)' }}>
            Обновлено только что
          </div>
        </div>
      </div>

      <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(200px, 1fr))', gap: '20px', marginBottom: '24px' }}>
        {cards.map((c, i) => (
          <div key={i} className="glass-panel" style={{ padding: '24px', display: 'flex', flexDirection: 'column', gap: '12px' }}>
            <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'flex-start' }}>
              <span style={{ color: 'var(--text-secondary)', fontSize: '0.9rem' }}>{c.title}</span>
              <div style={{ background: 'rgba(255,255,255,0.05)', padding: '8px', borderRadius: '12px' }}>{c.icon}</div>
            </div>
            <span style={{ fontSize: '1.75rem', fontWeight: 700, overflow: 'hidden', textOverflow: 'ellipsis', whiteSpace: 'nowrap' }} title={String(c.val)}>{c.val}</span>
          </div>
        ))}
      </div>

      <div style={{ display: 'grid', gridTemplateColumns: 'minmax(0, 2fr) minmax(0, 1fr)', gap: '20px', marginBottom: '24px' }}>
        <div className="glass-panel" style={{ padding: '24px' }}>
          <h3 style={{ marginBottom: '16px', color: 'var(--text-secondary)' }}>Динамика Выручки за 30 дней ($)</h3>
          {ordersSummary.length > 0 ? <div style={{ height: '300px' }}><Line data={lineData} options={{...chartOptions, maintainAspectRatio: false}} /></div> : <div style={{height:'300px', display:'flex', alignItems:'center', justifyContent:'center', color: 'var(--text-secondary)'}}>Нет данных о продажах за последние 30 дней</div>}
        </div>
        <div className="glass-panel" style={{ padding: '24px' }}>
          <h3 style={{ marginBottom: '16px', color: 'var(--text-secondary)' }}>Топ 5 товаров</h3>
          {topProducts.length > 0 ? <div style={{ height: '300px' }}><Bar data={barData} options={{...chartOptions, maintainAspectRatio: false}} /></div> : <div style={{height:'300px', display:'flex', alignItems:'center', justifyContent:'center', color: 'var(--text-secondary)'}}>Нет продаж</div>}
        </div>
      </div>

       <div className="glass-panel" style={{ padding: '24px' }}>
          <h3 style={{ marginBottom: '16px', color: 'var(--warning-color)', display: 'flex', gap: '8px', alignItems:'center' }}>
            <AlertCircle size={20} color="#f59e0b" /> AI Рекомендации по закупкам
          </h3>
          <p style={{ color: 'var(--text-secondary)', marginBottom: '16px', fontSize: '0.9rem' }}>
            На основе анализа продаж за последние 30 дней, система прогнозирует истощение запасов и рекомендует количество для закупки.
          </p>
          {aiRecs.length > 0 ? (
            <div style={{ overflowX: 'auto' }}>
            <table style={{ width: '100%', textAlign: 'left', borderCollapse: 'collapse', minWidth: '700px' }}>
              <thead>
                <tr style={{ borderBottom: '1px solid var(--glass-border)', color: 'var(--text-secondary)' }}>
                  <th style={{ padding: '12px' }}>ID</th>
                  <th style={{ padding: '12px' }}>Название товара</th>
                  <th style={{ padding: '12px' }}>Остаток</th>
                  <th style={{ padding: '12px' }}>Продажи (в день)</th>
                  <th style={{ padding: '12px' }}>Дней до истощения</th>
                  <th style={{ padding: '12px' }}>Закупить (на 30 дней)</th>
                </tr>
              </thead>
              <tbody>
                {aiRecs.map((p, i) => (
                  <tr key={i} style={{ borderBottom: '1px solid rgba(255,255,255,0.02)' }}>
                    <td style={{ padding: '12px' }}>{p.productId || p.ProductId}</td>
                    <td style={{ padding: '12px', fontWeight: 500 }}>{p.productName || p.ProductName}</td>
                    <td style={{ padding: '12px', color: 'var(--text-secondary)' }}>{p.currentStock || p.CurrentStock} шт.</td>
                    <td style={{ padding: '12px', color: 'var(--text-secondary)' }}>{Number(p.avgDailySales || p.AvgDailySales).toFixed(1)} шт.</td>
                    <td style={{ padding: '12px', color: (p.daysUntilDepletion || p.DaysUntilDepletion || 0) <= 7 ? 'var(--danger-color)' : 'var(--warning-color)', fontWeight: 500 }}>
                      {p.daysUntilDepletion || p.DaysUntilDepletion} дней
                    </td>
                    <td style={{ padding: '12px', color: 'var(--success-color)', fontWeight: 700 }}>
                      +{p.recommendedRestockAmount || p.RecommendedRestockAmount} шт.
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
            </div>
          ) : (
             <div style={{ padding: '20px', textAlign: 'center', color: 'var(--text-secondary)' }}>
                Нет рекомендаций для закупки (все товары в достатке или нет продаж).
             </div>
          )}
       </div>
    </div>
  );
};
