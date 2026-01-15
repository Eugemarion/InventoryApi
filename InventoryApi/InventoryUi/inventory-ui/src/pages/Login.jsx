import { useState } from "react";
import { useNavigate } from "react-router-dom";
import http from "../api/http";

export default function Login() {
    const [email, setEmail] = useState("admin@mail.com");
    const [password, setPassword] = useState("Admin123!");
    const [error, setError] = useState("");
    const navigate = useNavigate();

    async function onSubmit(e) {
        e.preventDefault();
        setError("");

        try {
            // 1?? Login ? token
            const res = await http.post("/api/auth/login", { email, password });
            localStorage.setItem("token", res.data.token);

            // 2?? Traer datos del usuario (roles)
            const me = await http.get("/api/auth/me");
            localStorage.setItem("roles", JSON.stringify(me.data.roles));

            // 3?? Entrar a la app
            navigate("/products");
        } catch (err) {
            if (!err.response) {
                setError("Error de red: API no disponible / HTTPS / CORS");
                return;
            }

            if (err.response.status === 401) {
                setError("Credenciales inválidas.");
                return;
            }

            setError(err.response.data?.message ?? "Error inesperado al iniciar sesión.");
        }
    }

    return (
        <div style={{ padding: 24, maxWidth: 420 }}>
            <h2>Inventory UI — Login</h2>

            <form onSubmit={onSubmit}>
                <div>
                    <label>Email</label><br />
                    <input value={email} onChange={(ev) => setEmail(ev.target.value)} />
                </div>

                <div style={{ marginTop: 12 }}>
                    <label>Password</label><br />
                    <input
                        type="password"
                        value={password}
                        onChange={(ev) => setPassword(ev.target.value)}
                    />
                </div>

                <button style={{ marginTop: 16 }} type="submit">Entrar</button>
                {error && <p style={{ marginTop: 12 }}>{error}</p>}
            </form>
        </div>
    );
}
