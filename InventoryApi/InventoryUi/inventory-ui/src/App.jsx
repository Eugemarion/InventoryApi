import { Routes, Route, Navigate } from "react-router-dom";
import Login from "./pages/Login.jsx";
import Products from "./pages/Products.jsx";
import Reports from "./pages/Reports.jsx";
import RequireAdmin from "./auth/RequireAdmin.jsx";

function RequireAuth({ children }) {
    const token = localStorage.getItem("token");
    return token ? children : <Navigate to="/login" replace />;
}

function RequireGuest({ children }) {
    const token = localStorage.getItem("token");
    return token ? <Navigate to="/products" replace /> : children;
}

export default function App() {
    return (
        <Routes>
            {/* default */}
            <Route path="/" element={<Navigate to="/products" replace />} />

            {/* public (solo si NO hay token) */}
            <Route
                path="/login"
                element={
                    <RequireGuest>
                        <Login />
                    </RequireGuest>
                }
            />

            {/* private */}
            <Route
                path="/products"
                element={
                    <RequireAuth>
                        <Products />
                    </RequireAuth>
                }
            />

            {/* private + admin */}
            <Route
                path="/reports"
                element={
                    <RequireAuth>
                        <RequireAdmin>
                            <Reports />
                        </RequireAdmin>
                    </RequireAuth>
                }
            />

            {/* fallback */}
            <Route path="*" element={<Navigate to="/login" replace />} />
        </Routes>
    );
}
