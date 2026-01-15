import { useEffect, useState } from "react";
import { Link, useNavigate } from "react-router-dom";
import http from "../api/http";

export default function Products() {
    const [items, setItems] = useState([]);
    const [search, setSearch] = useState("");
    const [category, setCategory] = useState("");
    const [error, setError] = useState("");
    const navigate = useNavigate();

    // ? roles (para UX)
    const roles = JSON.parse(localStorage.getItem("roles") || "[]");
    const isAdmin = roles.includes("Admin");

    async function load() {
        setError("");
        try {
            const params = {};
            if (search.trim()) params.search = search.trim();
            if (category.trim()) params.category = category.trim();

            const res = await http.get("/api/products", { params });
            setItems(res.data);
        } catch {
            setError("No pude cargar productos. ¿Token vencido, API caída o CORS?");
        }
    }

    useEffect(() => {
        // (opcional) si querés dejar la prueba de auth, dejala.
        // http.get("/api/auth/me")
        //   .then(res => console.log("AUTH OK", res.data))
        //   .catch(err => console.log("AUTH FAIL", err?.response?.status));

        load();
        // eslint-disable-next-line react-hooks/exhaustive-deps
    }, []);

    function logout() {
        localStorage.removeItem("roles");
        localStorage.removeItem("token");
        navigate("/login");
    }

    return (
        <div style={{ padding: 24 }}>
            <h2>Productos</h2>

            <div style={{ display: "flex", gap: 12, marginBottom: 16 }}>
                <button onClick={logout}>Logout</button>

                {/* ? Solo Admin ve Reportes */}
                {isAdmin && <Link to="/reports">Ver reportes</Link>}
            </div>

            <div style={{ display: "flex", gap: 12 }}>
                <input
                    placeholder="Buscar (sku/nombre)"
                    value={search}
                    onChange={(ev) => setSearch(ev.target.value)}
                />
                <input
                    placeholder="Categoría"
                    value={category}
                    onChange={(ev) => setCategory(ev.target.value)}
                />
                <button onClick={load}>Buscar</button>
            </div>

            {error && <p style={{ marginTop: 12 }}>{error}</p>}

            <table style={{ marginTop: 16, width: "100%", borderCollapse: "collapse" }}>
                <thead>
                    <tr>
                        <th align="left">Id</th>
                        <th align="left">SKU</th>
                        <th align="left">Nombre</th>
                        <th align="left">Cat</th>
                        <th align="left">Precio</th>
                        <th align="left">Stock</th>
                    </tr>
                </thead>
                <tbody>
                    {items.map((p) => (
                        <tr key={p.id}>
                            <td>{p.id}</td>
                            <td>{p.sku}</td>
                            <td>{p.nombre}</td>
                            <td>{p.categoria}</td>
                            <td>{p.precio}</td>
                            <td>{p.stock}</td>
                        </tr>
                    ))}
                </tbody>
            </table>
        </div>
    );
}
