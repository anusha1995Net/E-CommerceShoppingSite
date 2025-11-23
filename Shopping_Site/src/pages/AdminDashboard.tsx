import { useEffect, useState } from 'react';
import type { Product } from '../types';
import { getProducts } from '../services/api';

export const AdminDashboard = () => {
    const [products, setProducts] = useState<Product[]>([]);
    const [loading, setLoading] = useState(true);

    useEffect(() => {
        const fetchProducts = async () => {
            const data = await getProducts();
            setProducts(data);
            setLoading(false);
        };
        fetchProducts();
    }, []);

    if (loading) return <div className="container" style={{ padding: '2rem' }}>Loading...</div>;

    const totalValue = products.reduce((sum, p) => sum + (p.price * p.stock), 0);
    const lowStockCount = products.filter(p => p.stock < 20).length;

    return (
        <div className="container admin-dashboard">
            <h1>Inventory Analysis</h1>

            <div className="stats-grid">
                <div className="stat-card">
                    <div className="stat-label">Total Products</div>
                    <div className="stat-value">{products.length}</div>
                </div>
                <div className="stat-card">
                    <div className="stat-label">Total Inventory Value</div>
                    <div className="stat-value">${totalValue.toFixed(2)}</div>
                </div>
                <div className="stat-card">
                    <div className="stat-label">Low Stock Items</div>
                    <div className="stat-value" style={{ color: lowStockCount > 0 ? '#ef4444' : 'inherit' }}>
                        {lowStockCount}
                    </div>
                </div>
            </div>

            <table className="inventory-table">
                <thead>
                    <tr>
                        <th>Product</th>
                        <th>Category</th>
                        <th>Price</th>
                        <th>Stock</th>
                        <th>Status</th>
                    </tr>
                </thead>
                <tbody>
                    {products.map(product => (
                        <tr key={product.id}>
                            <td>{product.title}</td>
                            <td>{product.category}</td>
                            <td>${product.price.toFixed(2)}</td>
                            <td>{product.stock}</td>
                            <td>
                                <span className={`stock-badge ${product.stock < 20 ? 'stock-low' : 'stock-good'}`}>
                                    {product.stock < 20 ? 'Low Stock' : 'In Stock'}
                                </span>
                            </td>
                        </tr>
                    ))}
                </tbody>
            </table>
        </div>
    );
};
