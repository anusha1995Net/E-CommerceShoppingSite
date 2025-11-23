import type { Product } from '../types';

// Microservices URLs
const INVENTORY_SERVICE_URL = 'http://localhost:5002/api';
const ORDER_SERVICE_URL = 'http://localhost:5001/api';
const NOTIFICATION_SERVICE_URL = 'http://localhost:5003/api';

// Retry configuration
const MAX_RETRIES = 3;
const RETRY_DELAY = 1000; // 1 second

// Helper function to retry failed requests
const fetchWithRetry = async (url: string, options?: RequestInit, retries = MAX_RETRIES): Promise<Response> => {
    try {
        const response = await fetch(url, options);
        if (!response.ok && retries > 0 && response.status >= 500) {
            // Retry on server errors
            console.warn(`Request failed, retrying... (${MAX_RETRIES - retries + 1}/${MAX_RETRIES})`);
            await new Promise(resolve => setTimeout(resolve, RETRY_DELAY));
            return fetchWithRetry(url, options, retries - 1);
        }
        return response;
    } catch (error) {
        if (retries > 0) {
            console.warn(`Request failed, retrying... (${MAX_RETRIES - retries + 1}/${MAX_RETRIES})`);
            await new Promise(resolve => setTimeout(resolve, RETRY_DELAY));
            return fetchWithRetry(url, options, retries - 1);
        }
        throw error;
    }
};

// ============ INVENTORY SERVICE ============

export const getProducts = async (): Promise<Product[]> => {
    try {
        const response = await fetchWithRetry(`${INVENTORY_SERVICE_URL}/inventory`);
        if (!response.ok) throw new Error('Failed to fetch products');
        const data = await response.json();
        return data;
    } catch (error) {
        console.error("Inventory Service Error:", error);
        return [];
    }
};

export const getProduct = async (id: number): Promise<Product | null> => {
    try {
        const response = await fetchWithRetry(`${INVENTORY_SERVICE_URL}/inventory/${id}`);
        if (!response.ok) {
            if (response.status === 404) {
                console.error("Product not found");
                return null;
            }
            throw new Error('Failed to fetch product');
        }
        const data = await response.json();
        return data;
    } catch (error) {
        console.error("Inventory Service Error:", error);
        return null;
    }
};

export const checkStockAvailability = async (items: { productId: number; quantity: number }[]): Promise<any> => {
    try {
        const response = await fetchWithRetry(`${INVENTORY_SERVICE_URL}/inventory/check-availability`, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ items })
        });
        if (!response.ok) throw new Error('Failed to check stock availability');
        return await response.json();
    } catch (error) {
        console.error("Stock Check Error:", error);
        return null;
    }
};

// ============ ORDER SERVICE ============

export const createOrder = async (cartItems: any[]): Promise<{ success: boolean; message: string; orderId?: number }> => {
    try {
        const orderData = {
            items: cartItems.map(item => ({
                productId: item.id,
                productName: item.title,
                quantity: item.quantity,
                price: item.price
            }))
        };

        const response = await fetchWithRetry(`${ORDER_SERVICE_URL}/orders`, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(orderData)
        });

        if (!response.ok) {
            const errorData = await response.json().catch(() => ({}));
            throw new Error(errorData.message || 'Failed to create order');
        }

        const result = await response.json();
        return {
            success: true,
            message: 'Order placed successfully! Processing your order...',
            orderId: result.id
        };
    } catch (error) {
        console.error("Order Service Error:", error);
        return {
            success: false,
            message: error instanceof Error ? error.message : 'Failed to process order. Please try again.'
        };
    }
};

export const getOrder = async (orderId: number): Promise<any> => {
    try {
        const response = await fetchWithRetry(`${ORDER_SERVICE_URL}/orders/${orderId}`);
        if (!response.ok) throw new Error('Failed to fetch order');
        return await response.json();
    } catch (error) {
        console.error("Order Service Error:", error);
        return null;
    }
};

export const getAllOrders = async (): Promise<any[]> => {
    try {
        const response = await fetchWithRetry(`${ORDER_SERVICE_URL}/orders`);
        if (!response.ok) throw new Error('Failed to fetch orders');
        return await response.json();
    } catch (error) {
        console.error("Order Service Error:", error);
        return [];
    }
};

// ============ NOTIFICATION SERVICE ============

export const getOrderNotifications = async (orderId: number): Promise<any[]> => {
    try {
        const response = await fetchWithRetry(`${NOTIFICATION_SERVICE_URL}/notifications/order/${orderId}`);
        if (!response.ok) throw new Error('Failed to fetch notifications');
        return await response.json();
    } catch (error) {
        console.error("Notification Service Error:", error);
        return [];
    }
};

export const getAllNotifications = async (): Promise<any[]> => {
    try {
        const response = await fetchWithRetry(`${NOTIFICATION_SERVICE_URL}/notifications`);
        if (!response.ok) throw new Error('Failed to fetch notifications');
        return await response.json();
    } catch (error) {
        console.error("Notification Service Error:", error);
        return [];
    }
};

export const getNotificationStats = async (): Promise<any> => {
    try {
        const response = await fetchWithRetry(`${NOTIFICATION_SERVICE_URL}/notifications/stats`);
        if (!response.ok) throw new Error('Failed to fetch notification stats');
        return await response.json();
    } catch (error) {
        console.error("Notification Service Error:", error);
        return null;
    }
};

// Backward compatibility
export const processCheckout = createOrder;

