import { useEffect, useState } from "react";
import { Link } from "react-router-dom";
import http from "../api/http";

export default function Reports() {
    const [low, setLow] = useState([]);
    const [byCat, setByCat] = useState([]);
    const [total, setTotal] = useState(null);
    const [threshold, setThreshold] = useState(5);
    const [error, setError] = useState("");

    async function load() {
        setError("");
        try {
            const r1 = await http.get("/api/products/reports/low-stock", {
                params: { threshold },
            });
            const r2 = await http.get("/api/products/reports/total-by-category");
            const r3 = await http.get("/api/products/reports/total-value");

            setLow(r1.data);
            setByCat(r2.data);

            // TotalValue en tu API devuelve un número directo
            const totalValue = typeof r3.data === "number" ? r3.data : (r3.data?.total ?? r3.data?.totalValue ?? r3.data?.TotalValue);
            setTotal(totalValue ?? null);
        } catch (err) {
            const status = err?.response?.status;
            const msg =
                status === 401
                    ? "Sesión inválida o vencida. Volvé a loguearte."
                    : status === 403
                        ? "No tenés permisos para ver reportes (se requiere Admin)."
                        : status === 404
                            ? "No se encontró el endpoint de reportes (404)."
                            : !status
                                ? "Error de red: API caída / HTTPS / CORS"
                                : `No pude cargar reportes (HTTP ${status}).`;

            setError(msg);
        }
    }

    useEffect(() => {
        load();
        // eslint-disable-next-line react-hooks/exhaustive-deps
    }, []);

    return (
        <div style={{ padding: 24 }}>
            <h2>Reportes</h2>
            <Link to="/products">? Volver</Link>

            {error && <p style={{ marginTop: 12 }}>{error}</p>}

            <div style={{ marginTop: 16 }}>
                <h3>Stock bajo</h3>

                <div style={{ display: "flex", gap: 12, alignItems: "center" }}>
                    <input
                        type="number"
                        min={0}
                        value={threshold}
                        onChange={(ev) => setThreshold(Number(ev.target.value))}
                        style={{ width: 90 }}
                    />
                    <button onClick={load}>Actualizar</button>
                </div>

                <p style={{ marginTop: 8 }}>
                    Mostrando {low.length} productos con stock ? {threshold}
                </p>

                <ul>
                    {low.map((x) => (
                        <li key={x.id}>
                            [{x.id}] {x.nombre} — Stock: {x.stock}
                        </li>
                    ))}
                </ul>
            </div>

            <div style={{ marginTop: 16 }}>
                <h3>Stock por categoría</h3>
                <ul>
                    {byCat.map((x) => (
                        <li key={x.categoria}>
                            {x.categoria}: {x.totalStock}
                        </li>
                    ))}
                </ul>
            </div>

            <div style={{ marginTop: 16 }}>
                <h3>Valor total inventario</h3>
                <p>
                    {typeof total === "number"
                        ? total.toLocaleString("es-AR", { style: "currency", currency: "ARS" })
                        : "-"}
                </p>
            </div>
        </div>
    );
}
