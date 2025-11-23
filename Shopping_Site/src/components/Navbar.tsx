
import { Link } from 'react-router-dom';
import { ShoppingCart, Package, BarChart, Truck } from 'lucide-react';
import { useCart } from '../context/CartContext';

export const Navbar = () => {
    const { cartCount } = useCart();

    return (
        <nav className="navbar">
            <div className="container navbar-content">
                <Link to="/" className="logo">
                    <Package size={24} />
                    <span>LuxeShop</span>
                </Link>
                <div className="nav-links">
                    <Link to="/" className="nav-link">Shop</Link>
                    <Link to="/orders" className="nav-link">
                        <Truck size={20} />
                        <span>Orders</span>
                    </Link>
                    <Link to="/admin" className="nav-link">
                        <BarChart size={20} />
                        <span>Admin</span>
                    </Link>
                    <Link to="/cart" className="cart-btn">
                        <ShoppingCart size={24} />
                        {cartCount > 0 && <span className="cart-badge">{cartCount}</span>}
                    </Link>
                </div>
            </div>
        </nav>
    );
};

