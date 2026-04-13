import { apiClient } from './axios';

export const warehouseApi = {
    getAll: () => apiClient.get('/Warehouses').then(r => r.data.data),
    create: (data: { name: string; location: string }) => apiClient.post('/Warehouses', data).then(r => r.data.data),
};

export const statsApi = {
    getGeneralStats: (warehouseId: number | null = null, days: number | null = null) => {
        let qs = '';
        if (warehouseId) qs += `?warehouseId=${warehouseId}`;
        if (days) qs += (qs ? '&' : '?') + `days=${days}`;
        return apiClient.get(`/Reports/general-stats${qs}`).then(r => r.data.data);
    },
    getAIRecommendations: (warehouseId: number | null = null) => apiClient.get(`/Reports/ai-recommendations${warehouseId ? `?warehouseId=${warehouseId}` : ''}`).then(r => r.data.data),
    getOrdersSummary: (from: string, to: string, warehouseId: number | null = null) => apiClient.get(`/Reports/orders-summary?fromUtc=${from}&toUtc=${to}${warehouseId ? `&warehouseId=${warehouseId}` : ''}`).then(r => r.data.data)
};

export const stockHistoryApi = {
    getByProduct: (productId: number) => apiClient.get(`/StockHistories/product/${productId}`).then(r => r.data.data)
};
