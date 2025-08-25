import React, { useState, useEffect } from 'react';
import {
  Grid,
  Card,
  CardContent,
  Typography,
  Box,
  CircularProgress,
  Alert
} from '@mui/material';
import {
  Category as CategoryIcon,
  LocalShipping as SupplierIcon,
  Inventory as ProductIcon,
  ShoppingCart as OrderIcon,
  People as UserIcon
} from '@mui/icons-material';
import apiService from '../services/api';
import { Category, Supplier, Product, Order, User } from '../types';

interface DashboardStats {
  categories: number;
  suppliers: number;
  products: number;
  orders: number;
  users: number;
  lowStockProducts: number;
}

const Dashboard: React.FC = () => {
  const [stats, setStats] = useState<DashboardStats | null>(null);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState('');

  useEffect(() => {
    const fetchStats = async () => {
      try {
        const [categories, suppliers, products, orders, users] = await Promise.all([
          apiService.getCategories(),
          apiService.getSuppliers(),
          apiService.getProducts(),
          apiService.getOrders(),
          apiService.getUsers()
        ]);

        const lowStockProducts = products.filter(p => p.stock < 10).length;

        setStats({
          categories: categories.length,
          suppliers: suppliers.length,
          products: products.length,
          orders: orders.length,
          users: users.length,
          lowStockProducts
        });
      } catch (err) {
        setError('Error al cargar las estadísticas');
        console.error('Error fetching stats:', err);
      } finally {
        setIsLoading(false);
      }
    };

    fetchStats();
  }, []);

  if (isLoading) {
    return (
      <Box display="flex" justifyContent="center" alignItems="center" minHeight="400px">
        <CircularProgress />
      </Box>
    );
  }

  if (error) {
    return <Alert severity="error">{error}</Alert>;
  }

  if (!stats) {
    return <Alert severity="warning">No se pudieron cargar las estadísticas</Alert>;
  }

  const statCards = [
    {
      title: 'Categorías',
      value: stats.categories,
      icon: <CategoryIcon sx={{ fontSize: 40, color: 'primary.main' }} />,
      color: '#1976d2'
    },
    {
      title: 'Proveedores',
      value: stats.suppliers,
      icon: <SupplierIcon sx={{ fontSize: 40, color: 'success.main' }} />,
      color: '#2e7d32'
    },
    {
      title: 'Productos',
      value: stats.products,
      icon: <ProductIcon sx={{ fontSize: 40, color: 'warning.main' }} />,
      color: '#ed6c02'
    },
    {
      title: 'Órdenes',
      value: stats.orders,
      icon: <OrderIcon sx={{ fontSize: 40, color: 'info.main' }} />,
      color: '#0288d1'
    },
    {
      title: 'Usuarios',
      value: stats.users,
      icon: <UserIcon sx={{ fontSize: 40, color: 'secondary.main' }} />,
      color: '#9c27b0'
    }
  ];

  return (
    <Box>
      <Typography variant="h4" gutterBottom>
        Dashboard
      </Typography>
      <Typography variant="body1" color="textSecondary" paragraph>
        Resumen del sistema de inventario
      </Typography>

      <Grid container spacing={3} sx={{ mb: 4 }}>
        {statCards.map((card) => (
          <Grid item xs={12} sm={6} md={4} lg={2} key={card.title}>
            <Card sx={{ height: '100%' }}>
              <CardContent sx={{ textAlign: 'center' }}>
                <Box sx={{ mb: 2 }}>
                  {card.icon}
                </Box>
                <Typography variant="h4" component="div" sx={{ fontWeight: 'bold', color: card.color }}>
                  {card.value}
                </Typography>
                <Typography variant="body2" color="textSecondary">
                  {card.title}
                </Typography>
              </CardContent>
            </Card>
          </Grid>
        ))}
      </Grid>

      <Grid container spacing={3}>
        <Grid item xs={12} md={6}>
          <Card>
            <CardContent>
              <Typography variant="h6" gutterBottom>
                Productos con Stock Bajo
              </Typography>
              <Typography variant="h3" color="warning.main" sx={{ fontWeight: 'bold' }}>
                {stats.lowStockProducts}
              </Typography>
              <Typography variant="body2" color="textSecondary">
                Productos con menos de 10 unidades en stock
              </Typography>
            </CardContent>
          </Card>
        </Grid>
        
        <Grid item xs={12} md={6}>
          <Card>
            <CardContent>
              <Typography variant="h6" gutterBottom>
                Estado del Sistema
              </Typography>
              <Typography variant="body1" color="success.main" sx={{ fontWeight: 'bold' }}>
                ✅ Funcionando Correctamente
              </Typography>
              <Typography variant="body2" color="textSecondary">
                Todas las funcionalidades están operativas
              </Typography>
            </CardContent>
          </Card>
        </Grid>
      </Grid>
    </Box>
  );
};

export default Dashboard;
