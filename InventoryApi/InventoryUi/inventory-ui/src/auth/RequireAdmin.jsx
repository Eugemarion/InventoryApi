import { Navigate } from "react-router-dom";

export default function RequireAdmin({ children }) {
    const roles = JSON.parse(localStorage.getItem("roles") || "[]");
    const isAdmin = roles.includes("Admin");
    return isAdmin ? children : <Navigate to="/products" replace />;
}
