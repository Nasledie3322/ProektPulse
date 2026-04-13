import React, { createContext, useContext, useState, useEffect, useCallback } from 'react';
import { warehouseApi } from '../api/apiServices';
import { useAuth } from './AuthContext';

export interface Warehouse {
  id: number;
  name: string;
  location: string;
}

interface WarehouseContextType {
  warehouses: Warehouse[];
  selectedWarehouseId: number | null;
  setSelectedWarehouseId: (id: number | null) => void;
  isLoading: boolean;
  refreshWarehouses: () => Promise<void>;
}

const WarehouseContext = createContext<WarehouseContextType | undefined>(undefined);

export const WarehouseProvider: React.FC<{ children: React.ReactNode }> = ({ children }) => {
  const [warehouses, setWarehouses] = useState<Warehouse[]>([]);
  const [selectedWarehouseId, setSelectedWarehouseId] = useState<number | null>(null);
  const [isLoading, setIsLoading] = useState(true);
  const { isAuthenticated } = useAuth();

  const refreshWarehouses = useCallback(async () => {
      try {
          const data = await warehouseApi.getAll();
          setWarehouses(data);
          if (data.length > 0) {
              const saved = localStorage.getItem('pulse_selected_warehouse');
              if (saved && data.find((w: Warehouse) => w.id === Number(saved))) {
                  setSelectedWarehouseId(Number(saved));
              } else {
                  setSelectedWarehouseId(data[0].id);
                  localStorage.setItem('pulse_selected_warehouse', data[0].id.toString());
              }
          }
      } catch {
          console.error("Failed to load warehouses");
      }
  }, []);

  useEffect(() => {
    if (isAuthenticated) {
      let mounted = true;
      // eslint-disable-next-line react-hooks/set-state-in-effect
      refreshWarehouses().finally(() => {
        if (mounted) setIsLoading(false);
      });
      return () => { mounted = false; };
    } else {
      setIsLoading(false);
    }
  }, [isAuthenticated, refreshWarehouses]);

  const handleSetSelected = (id: number | null) => {
      setSelectedWarehouseId(id);
      if (id) localStorage.setItem('pulse_selected_warehouse', id.toString());
      else localStorage.removeItem('pulse_selected_warehouse');
  }

  return (
    <WarehouseContext.Provider value={{ warehouses, selectedWarehouseId, setSelectedWarehouseId: handleSetSelected, isLoading, refreshWarehouses }}>
      {children}
    </WarehouseContext.Provider>
  );
};

// eslint-disable-next-line react-refresh/only-export-components
export const useWarehouse = () => {
  const context = useContext(WarehouseContext);
  if (context === undefined) {
    throw new Error('useWarehouse must be used within a WarehouseProvider');
  }
  return context;
};
