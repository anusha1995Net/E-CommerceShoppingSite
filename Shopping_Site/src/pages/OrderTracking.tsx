import { useState, useEffect } from 'react';
import { getAllOrders, getOrderNotifications } from '../services/api';
import './OrderTracking.css';

interface Order {
    id: number;
    orderDate: string;
    totalAmount: number;
    status: string;
    items: OrderItem[];
}

interface OrderItem {
    productId: number;
    productName: string;
    quantity: number;
    price: number;
}

interface Notification {
    id: number;
    orderId: number;
    type: string;
    message: string;
    createdAt: string;
}

export default function OrderTracking() {
    const [orders, setOrders] = useState<Order[]>([]);
    const [selectedOrder, setSelectedOrder] = useState<Order | null>(null);
    const [notifications, setNotifications] = useState<Notification[]>([]);
    const [loading, setLoading] = useState(true);
    const [loadingNotifications, setLoadingNotifications] = useState(false);

    useEffect(() => {
        loadOrders();
        // Poll for new orders every 5 seconds
        const interval = setInterval(loadOrders, 5000);
        return () => clearInterval(interval);
    }, []);

    const loadOrders = async () => {
        const data = await getAllOrders();
        setOrders(data);
        setLoading(false);
    };

    const loadNotifications = async (orderId: number) => {
        setLoadingNotifications(true);
        const data = await getOrderNotifications(orderId);
        setNotifications(data);
        setLoadingNotifications(false);
    };

    const handleOrderClick = (order: Order) => {
        setSelectedOrder(order);
        loadNotifications(order.id);
    };

    const getStatusColor = (status: string) => {
        switch (status.toLowerCase()) {
            case 'confirmed': return '#10b981';
            case 'pending': return '#f59e0b';
            case 'outofstock': return '#ef4444';
            case 'failed': return '#ef4444';
            default: return '#6b7280';
        }
    };

    const getStatusIcon = (status: string) => {
        switch (status.toLowerCase()) {
            case 'confirmed': return '✅';
            case 'pending': return '⏳';
            case 'outofstock': return '❌';
            case 'failed': return '❌';
            default: return '📦';
        }
    };

    if (loading) {
        return (
            <div className="order-tracking-container">
                <div className="loading">Loading orders...</div>
            </div>
        );
    }

    return (
        <div className="order-tracking-container">
            <h1>📦 Order Tracking</h1>
            <p className="subtitle">Track your orders in real-time</p>

            {orders.length === 0 ? (
                <div className="no-orders">
                    <p>No orders yet. Start shopping!</p>
                </div>
            ) : (
                <div className="orders-layout">
                    <div className="orders-list">
                        <h2>Your Orders</h2>
                        {orders.map(order => (
                            <div
                                key={order.id}
                                className={`order-card ${selectedOrder?.id === order.id ? 'selected' : ''}`}
                                onClick={() => handleOrderClick(order)}
                            >
                                <div className="order-header">
                                    <span className="order-id">Order #{order.id}</span>
                                    <span
                                        className="order-status"
                                        style={{ backgroundColor: getStatusColor(order.status) }}
                                    >
                                        {getStatusIcon(order.status)} {order.status}
                                    </span>
                                </div>
                                <div className="order-details">
                                    <p className="order-date">
                                        {new Date(order.orderDate).toLocaleString()}
                                    </p>
                                    <p className="order-total">
                                        Total: ${order.totalAmount.toFixed(2)}
                                    </p>
                                    <p className="order-items">
                                        {order.items.length} item(s)
                                    </p>
                                </div>
                            </div>
                        ))}
                    </div>

                    <div className="order-details-panel">
                        {selectedOrder ? (
                            <>
                                <h2>Order #{selectedOrder.id} Details</h2>
                                <div className="order-info">
                                    <div className="info-row">
                                        <span className="label">Status:</span>
                                        <span
                                            className="value status-badge"
                                            style={{ backgroundColor: getStatusColor(selectedOrder.status) }}
                                        >
                                            {getStatusIcon(selectedOrder.status)} {selectedOrder.status}
                                        </span>
                                    </div>
                                    <div className="info-row">
                                        <span className="label">Date:</span>
                                        <span className="value">
                                            {new Date(selectedOrder.orderDate).toLocaleString()}
                                        </span>
                                    </div>
                                    <div className="info-row">
                                        <span className="label">Total:</span>
                                        <span className="value">${selectedOrder.totalAmount.toFixed(2)}</span>
                                    </div>
                                </div>

                                <h3>Items</h3>
                                <div className="order-items-list">
                                    {selectedOrder.items.map((item, index) => (
                                        <div key={index} className="order-item">
                                            <span className="item-name">{item.productName}</span>
                                            <span className="item-quantity">Qty: {item.quantity}</span>
                                            <span className="item-price">${(item.price * item.quantity).toFixed(2)}</span>
                                        </div>
                                    ))}
                                </div>

                                <h3>Notifications</h3>
                                {loadingNotifications ? (
                                    <div className="loading">Loading notifications...</div>
                                ) : notifications.length === 0 ? (
                                    <p className="no-notifications">No notifications yet</p>
                                ) : (
                                    <div className="notifications-list">
                                        {notifications.map(notification => (
                                            <div key={notification.id} className="notification">
                                                <div className="notification-header">
                                                    <span className="notification-type">{notification.type}</span>
                                                    <span className="notification-time">
                                                        {new Date(notification.createdAt).toLocaleString()}
                                                    </span>
                                                </div>
                                                <p className="notification-message">{notification.message}</p>
                                            </div>
                                        ))}
                                    </div>
                                )}
                            </>
                        ) : (
                            <div className="no-selection">
                                <p>Select an order to view details</p>
                            </div>
                        )}
                    </div>
                </div>
            )}
        </div>
    );
}
