import { useEffect, useState } from 'react';
import type { Product } from '../types';
import { getProducts } from '../services/api';
import { ProductCard } from '../components/ProductCard';
import { RefreshCw, AlertTriangle, Package } from 'lucide-react';

export const Home = () => {
    const [products, setProducts] = useState<Product[]>([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);
    const [retrying, setRetrying] = useState(false);

    const fetchProducts = async () => {
        try {
            setLoading(true);
            setError(null);
            const data = await getProducts();

            if (data.length === 0) {
                setError('No products available at the moment.');
            } else {
                setProducts(data);
            }
        } catch (err) {
            setError('Failed to load products. Please check if the Inventory Service is running.');
            console.error('Error fetching products:', err);
        } finally {
            setLoading(false);
            setRetrying(false);
        }
    };

    useEffect(() => {
        fetchProducts();

        // Auto-refresh products every 30 seconds to get updated stock levels
        const interval = setInterval(fetchProducts, 30000);
        return () => clearInterval(interval);
    }, []);

    const handleRetry = () => {
        setRetrying(true);
        fetchProducts();
    };

    // Loading State with Skeleton
    if (loading && !retrying) {
        return (
            <div className="container" style={{ padding: '2rem' }}>
                <div className="loading-container">
                    <div className="loading-spinner"></div>
                    <p style={{ marginTop: '1rem', color: '#6b7280' }}>Loading products...</p>
                </div>
                <div className="product-grid">
                    {[1, 2, 3, 4, 5, 6].map(i => (
                        <div key={i} className="product-card skeleton">
                            <div className="skeleton-image"></div>
                            <div className="skeleton-content">
                                <div className="skeleton-line"></div>
                                <div className="skeleton-line short"></div>
                            </div>
                        </div>
                    ))}
                </div>
            </div>
        );
    }

    // Error State
    if (error && products.length === 0) {
        return (
            <div className="container" style={{ padding: '2rem' }}>
                <div className="error-container">
                    <AlertTriangle size={48} color="#ef4444" />
                    <h2 style={{ marginTop: '1rem', color: '#1f2937' }}>Oops! Something went wrong</h2>
                    <p style={{ color: '#6b7280', marginTop: '0.5rem' }}>{error}</p>
                    <button
                        onClick={handleRetry}
                        disabled={retrying}
                        className="retry-btn"
                        style={{
                            marginTop: '1.5rem',
                            padding: '0.75rem 1.5rem',
                            backgroundColor: '#3b82f6',
                            color: 'white',
                            border: 'none',
                            borderRadius: '8px',
                            cursor: retrying ? 'not-allowed' : 'pointer',
                            display: 'flex',
                            alignItems: 'center',
                            gap: '0.5rem',
                            fontSize: '1rem',
                            fontWeight: 500,
                            opacity: retrying ? 0.6 : 1
                        }}
                    >
                        <RefreshCw size={20} className={retrying ? 'spinning' : ''} />
                        {retrying ? 'Retrying...' : 'Try Again'}
                    </button>
                </div>
            </div>
        );
    }

    // Empty State
    if (products.length === 0) {
        return (
            <div className="container" style={{ padding: '2rem' }}>
                <div className="empty-state">
                    <Package size={64} color="#9ca3af" />
                    <h2 style={{ marginTop: '1rem', color: '#1f2937' }}>No Products Available</h2>
                    <p style={{ color: '#6b7280', marginTop: '0.5rem' }}>
                        Check back later for new products!
                    </p>
                </div>
            </div>
        );
    }

    // Success State
    return (
        <div className="container">
            <div style={{
                display: 'flex',
                justifyContent: 'space-between',
                alignItems: 'center',
                marginBottom: '2rem',
                padding: '0 1rem'
            }}>
                <div>
                    <h1 style={{ margin: 0, fontSize: '2rem', color: '#1f2937' }}>Our Products</h1>
                    <p style={{ margin: '0.5rem 0 0 0', color: '#6b7280' }}>
                        {products.length} products available
                    </p>
                </div>
                <button
                    onClick={handleRetry}
                    disabled={retrying}
                    className="icon-btn"
                    title="Refresh products"
                    style={{
                        padding: '0.5rem',
                        backgroundColor: 'transparent',
                        border: '1px solid #e5e7eb',
                        borderRadius: '8px',
                        cursor: retrying ? 'not-allowed' : 'pointer',
                        opacity: retrying ? 0.6 : 1
                    }}
                >
                    <RefreshCw size={20} className={retrying ? 'spinning' : ''} color="#6b7280" />
                </button>
            </div>

            {error && (
                <div className="warning-banner" style={{
                    backgroundColor: '#fef3c7',
                    border: '1px solid #fbbf24',
                    borderRadius: '8px',
                    padding: '1rem',
                    marginBottom: '1rem',
                    display: 'flex',
                    alignItems: 'center',
                    gap: '0.75rem'
                }}>
                    <AlertTriangle size={20} color="#f59e0b" />
                    <span style={{ color: '#92400e' }}>{error}</span>
                </div>
            )}

            <div className="product-grid">
                {products.map(product => (
                    <ProductCard key={product.id} product={product} />
                ))}
            </div>
        </div>
    );
};
