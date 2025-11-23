
import type { Product } from '../types';
import { useCart } from '../context/CartContext';
import { Plus, Minus, AlertCircle, CheckCircle } from 'lucide-react';

export const ProductCard = ({ product }: { product: Product }) => {
    const { addToCart, cart, updateQuantity } = useCart();
    const cartItem = cart.find(item => item.id === product.id);

    // Stock level indicators
    const isOutOfStock = product.stock === 0;
    const isLowStock = product.stock > 0 && product.stock <= 10;

    const getStockColor = () => {
        if (isOutOfStock) return '#ef4444';
        if (isLowStock) return '#f59e0b';
        return '#10b981';
    };

    const getStockText = () => {
        if (isOutOfStock) return 'Out of Stock';
        if (isLowStock) return `Only ${product.stock} left`;
        return `${product.stock} in stock`;
    };

    const canAddToCart = !isOutOfStock && (!cartItem || cartItem.quantity < product.stock);

    return (
        <div className={`product-card ${isOutOfStock ? 'out-of-stock' : ''}`}>
            <div className="product-image-container">
                <img src={product.image} alt={product.title} className="product-image" />
                {isOutOfStock && (
                    <div className="out-of-stock-overlay">
                        <span>Out of Stock</span>
                    </div>
                )}
            </div>
            <div className="product-info">
                <h3 className="product-title" title={product.title}>{product.title}</h3>
                <p className="product-category">{product.category}</p>

                {/* Stock Level Indicator */}
                <div className="stock-indicator" style={{
                    display: 'flex',
                    alignItems: 'center',
                    gap: '0.5rem',
                    margin: '0.5rem 0',
                    fontSize: '0.85rem',
                    color: getStockColor()
                }}>
                    {isOutOfStock ? (
                        <AlertCircle size={16} />
                    ) : (
                        <CheckCircle size={16} />
                    )}
                    <span style={{ fontWeight: 500 }}>{getStockText()}</span>
                </div>

                <div className="product-footer">
                    <span className="product-price">${product.price.toFixed(2)}</span>
                    {cartItem ? (
                        <div className="product-card-controls">
                            <button
                                onClick={() => updateQuantity(product.id, cartItem.quantity - 1)}
                                className="quantity-btn"
                                title="Decrease quantity"
                            >
                                <Minus size={16} />
                            </button>
                            <span style={{ fontWeight: 600, minWidth: '1.5rem', textAlign: 'center' }}>{cartItem.quantity}</span>
                            <button
                                onClick={() => updateQuantity(product.id, cartItem.quantity + 1)}
                                className="quantity-btn"
                                title="Increase quantity"
                                disabled={cartItem.quantity >= product.stock}
                            >
                                <Plus size={16} />
                            </button>
                        </div>
                    ) : (
                        <button
                            onClick={() => addToCart(product)}
                            className="add-to-cart-btn"
                            disabled={!canAddToCart}
                            title={isOutOfStock ? 'Out of stock' : 'Add to cart'}
                        >
                            <Plus size={20} />
                            {isOutOfStock ? 'Unavailable' : 'Add'}
                        </button>
                    )}
                </div>
            </div>
        </div>
    );
};
