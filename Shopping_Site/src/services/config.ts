// API Configuration
// Update this file to change API endpoints

export const API_CONFIG = {
    // Base URL for the API
    baseUrl: import.meta.env.VITE_API_URL || 'http://localhost:5000/api',

    // Timeout for API requests (in milliseconds)
    timeout: 30000,

    // Enable/disable request logging
    enableLogging: import.meta.env.DEV,
};

// API Endpoints
export const API_ENDPOINTS = {
    products: {
        getAll: '/products',
        getById: (id: number) => `/products/${id}`,
    },
    orders: {
        checkout: '/orders/checkout',
    },
};
