import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { useCart } from '../context/CartContext';
import { createOrder, checkStockAvailability } from '../services/api';
import { Trash2, Minus, Plus, AlertCircle, CheckCircle, Loader } from 'lucide-react';

export const Cart = () => {
    const navigate = useNavigate();
    const { cart, removeFromCart, updateQuantity, cartTotal, clearCart } = useCart();
    const [isCheckingOut, setIsCheckingOut] = useState(false);
    const [error, setError] = useState<string | null>(null);
    const [success, setSuccess] = useState(false);
    const [orderId, setOrderId] = useState<number | null>(null);

    const handleCheckout = async () => {
        setIsCheckingOut(true);
        setError(null);

        try {
            // First, check stock availability
            const stockCheck = await checkStockAvailability(
                cart.map(item => ({
                    productId: item.id,
                    quantity: item.quantity
                }))
            );

            if (stockCheck && stockCheck.items) {
                const unavailableItems = stockCheck.items.filter((item: any) => !item.isAvailable);

                if (unavailableItems.length > 0) {
                    const itemNames = unavailableItems.map((item: any) => item.productName).join(', ');
                    setError(`Some items are out of stock or have insufficient quantity: ${itemNames}`);
                    setIsCheckingOut(false);
                    return;
                }
            }

            // Create the order
            const result = await createOrder(cart);

            if (result.success) {
                setSuccess(true);
                setOrderId(result.orderId || null);
                clearCart();

                // Redirect to order tracking after 2 seconds
                setTimeout(() => {
                    navigate('/orders');
                }, 2000);
            } else {
                setError(result.message || 'Failed to create order. Please try again.');
            }
        } catch (err) {
            setError('An unexpected error occurred. Please try again.');
            console.error('Checkout error:', err);
        } finally {
            setIsCheckingOut(false);
        }
    };

    // Success Modal
    if (success) {
        return (
            <div className="container cart-page">
                <div className="success-modal">
                    <CheckCircle size={64} color="#10b981" />
                    <h2 style={{ marginTop: '1rem', color: '#1f2937' }}>Order Placed Successfully!</h2>
                    <p style={{ color: '#6b7280', marginTop: '0.5rem' }}>
                        {orderId ? `Order #${orderId} has been created and is being processed.` : 'Your order is being processed.'}
                    </p>
                    <p style={{ color: '#6b7280', fontSize: '0.9rem', marginTop: '1rem' }}>
                        Redirecting to order tracking...
                    </p>
                    <div className="loading-spinner" style={{ marginTop: '1rem' }}></div>
                </div>
            </div>
        );
    }

    if (cart.length === 0) {
        return (
            <div className="container cart-page">
                <div className="empty-cart">
                    <h2>Your cart is empty</h2>
                    <p style={{ color: '#6b7280', marginTop: '0.5rem' }}>
                        Add some products to get started!
                    </p>
                    <button
                        onClick={() => navigate('/')}
                        style={{
                            marginTop: '1.5rem',
                            padding: '0.75rem 1.5rem',
                            backgroundColor: '#3b82f6',
                            color: 'white',
                            border: 'none',
                            borderRadius: '8px',
                            cursor: 'pointer',
                            fontSize: '1rem',
                            fontWeight: 500
                        }}
                    >
                        Continue Shopping
                    </button>
                </div>
            </div>
        );
    }

    return (
        <div className="container cart-page">
            <div className="cart-container">
                <div className="cart-items">
                    <h2>Shopping Cart</h2>
                    <p style={{ color: '#6b7280', marginBottom: '1rem' }}>
                        {cart.length} {cart.length === 1 ? 'item' : 'items'} in your cart
                    </p>

                    {error && (
                        <div className="error-banner" style={{
                            backgroundColor: '#fee2e2',
                            border: '1px solid #ef4444',
                            borderRadius: '8px',
                            padding: '1rem',
                            marginBottom: '1rem',
                            display: 'flex',
                            alignItems: 'flex-start',
                            gap: '0.75rem'
                        }}>
                            <AlertCircle size={20} color="#ef4444" style={{ flexShrink: 0, marginTop: '2px' }} />
                            <div>
                                <strong style={{ color: '#991b1b', display: 'block' }}>Error</strong>
                                <span style={{ color: '#991b1b' }}>{error}</span>
                            </div>
                        </div>
                    )}

                    {cart.map(item => (
                        <div key={item.id} className="cart-item">
                            <img src={item.image} alt={item.title} className="cart-item-image" />
                            <div className="cart-item-details">
                                <h3 className="cart-item-title">{item.title}</h3>
                                <p className="cart-item-price">${item.price.toFixed(2)}</p>
                                <p style={{ fontSize: '0.85rem', color: '#6b7280', marginTop: '0.25rem' }}>
                                    {item.stock !== undefined && (
                                        item.stock < item.quantity ? (
                                            <span style={{ color: '#ef4444' }}>
                                                ⚠️ Only {item.stock} available
                                            </span>
                                        ) : item.stock <= 10 ? (
                                            <span style={{ color: '#f59e0b' }}>
                                                {item.stock} in stock
                                            </span>
                                        ) : (
                                            <span style={{ color: '#10b981' }}>
                                                In stock
                                            </span>
                                        )
                                    )}
                                </p>
                                <div className="cart-controls">
                                    <button
                                        onClick={() => updateQuantity(item.id, item.quantity - 1)}
                                        className="quantity-btn"
                                        disabled={isCheckingOut}
                                    >
                                        <Minus size={16} />
                                    </button>
                                    <span>{item.quantity}</span>
                                    <button
                                        onClick={() => updateQuantity(item.id, item.quantity + 1)}
                                        className="quantity-btn"
                                        disabled={isCheckingOut || (item.stock !== undefined && item.quantity >= item.stock)}
                                    >
                                        <Plus size={16} />
                                    </button>
                                    <button
                                        onClick={() => removeFromCart(item.id)}
                                        style={{ marginLeft: 'auto', color: '#ef4444' }}
                                        disabled={isCheckingOut}
                                    >
                                        <Trash2 size={20} />
                                    </button>
                                </div>
                            </div>
                        </div>
                    ))}
                </div>
                <div className="cart-summary">
                    <h2>Order Summary</h2>
                    <div className="summary-row">
                        <span>Subtotal ({cart.reduce((sum, item) => sum + item.quantity, 0)} items)</span>
                        <span>${cartTotal.toFixed(2)}</span>
                    </div>
                    <div className="summary-row">
                        <span>Shipping</span>
                        <span style={{ color: '#10b981', fontWeight: 500 }}>Free</span>
                    </div>
                    <div className="summary-row">
                        <span>Tax</span>
                        <span>${(cartTotal * 0.1).toFixed(2)}</span>
                    </div>
                    <div className="summary-row summary-total">
                        <span>Total</span>
                        <span>${(cartTotal * 1.1).toFixed(2)}</span>
                    </div>
                    <button
                        onClick={handleCheckout}
                        disabled={isCheckingOut}
                        className="checkout-btn"
                        style={{
                            display: 'flex',
                            alignItems: 'center',
                            justifyContent: 'center',
                            gap: '0.5rem'
                        }}
                    >
                        {isCheckingOut && <Loader size={20} className="spinning" />}
                        {isCheckingOut ? 'Processing...' : 'Proceed to Checkout'}
                    </button>
                    <p style={{
                        fontSize: '0.85rem',
                        color: '#6b7280',
                        marginTop: '1rem',
                        textAlign: 'center'
                    }}>
                        Your order will be processed immediately
                    </p>
                </div>
            </div>
        </div>
    );
};
